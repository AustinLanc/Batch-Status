using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace BatchStatus
{
    public partial class Home : Form
    {
        private readonly System.Windows.Forms.Timer _kettleTimer = new();
        private List<StatusLight> lights = new List<StatusLight>();

        public Home()
        {
            InitializeComponent();

            string[] kettleOrder = new string[]
            {
                "Autoclave",
                "K1",
                "K13",
                "K2",
                "K14",
                "K3",
                "K9",
                "K4",
                "K10",
                "K5",
                "K11",
                "K6",
                "Storage Tank",
                "K7"
            };

            InitializeLights(kettleOrder);
            InitializeTextBoxTags();

            _kettleTimer.Interval = 30_000;
            _kettleTimer.Tick += async (s, e) => await RefreshKettleData();
            _kettleTimer.Start();

            _ = RefreshKettleData();
        }
        
        private void InitializeTextBoxTags()
        {
            k1Text.Tag = "K1";
            k2Text.Tag = "K2";
            k3Text.Tag = "K3";
            k4Text.Tag = "K4";
            k5Text.Tag = "K5";
            k6Text.Tag = "K6";
            k7Text.Tag = "K7";
            k9Text.Tag = "K9";
            k10Text.Tag = "K10";
            k11Text.Tag = "K11";
            k13Text.Tag = "K13";
            k14Text.Tag = "K14";
            autoclaveText.Tag = "Autoclave";
            storageText.Tag = "Storage Tank";
        }
        
        private async void InitializeLights(string[] kettleOrder)
        {
            string connectionString = "Server=10.10.64.115;Database=kettle_status;Uid=Martin;Pwd=Martin123;";
            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            string sql = "SELECT kettle_id, status FROM kettle_status";
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            var statusDict = new Dictionary<string, bool>();
            while (await reader.ReadAsync())
            {
                string id = reader.GetString(reader.GetOrdinal("kettle_id"));
                bool status = !reader.IsDBNull(reader.GetOrdinal("status")) && reader.GetInt32(reader.GetOrdinal("status")) == 1;
                statusDict[id] = status;
            }

            int index = 0;
            for (int row = 0; row < 2; row++)
            {
                for (int col = 0; col < 7; col++)
                {
                    if (index >= kettleOrder.Length) break;
                    var light = new StatusLight
                    {
                        Tag = kettleOrder[index],
                        Status = statusDict.ContainsKey(kettleOrder[index]) ? statusDict[kettleOrder[index]] : false
                    };
                    light.BackColor = light.Status ? Color.Green : Color.Red;
                    if (index % 2 == 0)
                    {
                        light.Anchor = AnchorStyles.Left | AnchorStyles.Top;
                    }
                    else
                    {
                        light.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                    }
                        lightPanel.Controls.Add(light, col, row);
                    lights.Add(light);
                    light.StatusChanged += Light_StatusChanged;
                    index++;
                }
            }
        }
        
        private async void Light_StatusChanged(object sender, EventArgs e)
        {
            if (sender is StatusLight light && light.Tag != null)
            {
                string kettleId = light.Tag.ToString();
                string connectionString = "Server=10.10.64.115;Database=kettle_status;Uid=Martin;Pwd=Martin123;";
                await using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                string sql = "UPDATE kettle_status SET status = @status WHERE kettle_id = @kettleId";
                await using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@status", light.Status ? 1 : 0);
                cmd.Parameters.AddWithValue("@kettleId", kettleId);
                await cmd.ExecuteNonQueryAsync();
            }
        }
        
        private void kettleText_Click(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                string kettleId = textBox.Tag.ToString();
                string batch = textBox.Text;
                var KE = new KettleEdit(kettleId, batch);
                KE.FormClosed += async (s, args) => await RefreshKettleData();
                KE.Show();
            }
        }
        
        private async Task RefreshKettleData()
        {
            await RefreshKettleTextBoxes();
            await RefreshLightStatuses();
        }
        
        private async Task RefreshLightStatuses()
        {
            string connectionString = "Server=10.10.64.115;Database=kettle_status;Uid=Martin;Pwd=Martin123;";
            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            string sql = "SELECT kettle_id, status FROM kettle_status";
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            var statusDict = new Dictionary<string, bool>();
            while (await reader.ReadAsync())
            {
                string id = reader.GetString(reader.GetOrdinal("kettle_id"));
                bool status = !reader.IsDBNull(reader.GetOrdinal("status")) && reader.GetInt32(reader.GetOrdinal("status")) == 1;
                statusDict[id] = status;
            }

            foreach (var light in lights)
            {
                string id = light.Tag.ToString();
                if (statusDict.TryGetValue(id, out bool status))
                {
                    light.Status = status;
                    light.BackColor = status ? Color.Green : Color.Red;
                }
            }
        }
        
        private async Task RefreshKettleTextBoxes()
        {
            string connectionString = "Server=10.10.64.115;Database=kettle_status;Uid=Martin;Pwd=Martin123;";
            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            string sql = "SELECT kettle_id, batch_number FROM kettle_status";
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();

            var batchDict = new Dictionary<string, string>();
            while (await reader.ReadAsync())
            {
                string id = reader.GetString(reader.GetOrdinal("kettle_id"));
                string batch = reader.IsDBNull(reader.GetOrdinal("batch_number"))
                    ? ""
                    : reader.GetString(reader.GetOrdinal("batch_number"));
                batchDict[id] = batch;
            }

            UpdateTextBoxesRecursive(this, batchDict);
        }
        private void UpdateTextBoxesRecursive(Control parent, Dictionary<string, string> batchDict)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox tb && tb.Tag != null)
                {
                    string id = tb.Tag.ToString();
                    tb.Text = batchDict.ContainsKey(id) ? batchDict[id] : "";
                }
                if (ctrl.HasChildren)
                    UpdateTextBoxesRecursive(ctrl, batchDict);
            }
        }
    }
}
