using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BatchStatus
{
    public partial class KettleEdit : Form
    {
        private readonly string originalKettleId;
        private readonly string originalBatch;

        string connectionString = "Server=10.10.64.115;Database=kettle_status;Uid=Martin;Pwd=Martin123;";

        public KettleEdit(string kettleId, string batchNumber)
        {
            InitializeComponent();

            originalKettleId = kettleId;
            originalBatch = batchNumber;

            kettleList.Text = kettleId;
            batchNumberText.Text = batchNumber;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void confirmButton_Click(object sender, EventArgs e)
        {
            string newKettleId = kettleList.Text.Trim();
            string newBatch = batchNumberText.Text.Trim();

            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            if (newKettleId == originalKettleId || string.IsNullOrEmpty(newKettleId))
            {
                // Update batch in the same kettle
                string updateSql = "UPDATE kettle_status SET batch_number = @batch, status = 0 WHERE kettle_id = @kettleId";
                await using (var cmd = new MySqlCommand(updateSql, conn))
                {
                    cmd.Parameters.AddWithValue("@batch", newBatch);
                    cmd.Parameters.AddWithValue("@kettleId", originalKettleId);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            else
            {
                // Move batch to new kettle
                // 1. Check if new kettle already has a batch
                string checkSql = "SELECT batch_number FROM kettle_status WHERE kettle_id = @newKettleId";
                string existingBatch = (await new MySqlCommand(checkSql, conn)
                {
                    Parameters = { new MySqlParameter("@newKettleId", newKettleId) }
                }.ExecuteScalarAsync())?.ToString();

                if (!string.IsNullOrEmpty(existingBatch))
                {
                    var confirm = MessageBox.Show(
                        $"Target kettle already has batch {existingBatch}. Override?",
                        "Confirm Override",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes) return;
                }

                // 2. Check if split, clear original kettle if needed.
                if (!splitCheckbox.Checked)
                {
                    string clearSql = "UPDATE kettle_status SET batch_number = '', status = 0 WHERE kettle_id = @oldKettleId";
                    await using (var clearCmd = new MySqlCommand(clearSql, conn))
                    {
                        clearCmd.Parameters.AddWithValue("@oldKettleId", originalKettleId);
                        await clearCmd.ExecuteNonQueryAsync();
                    }
                }

                // 3. Assign batch to new kettle (insert if missing)
                string upsertSql = @"
                    INSERT INTO kettle_status (kettle_id, batch_number, status)
                    VALUES (@newKettleId, @batch, 0)
                    ON DUPLICATE KEY UPDATE batch_number = @batch, status = 0";
                await using (var updateCmd = new MySqlCommand(upsertSql, conn))
                {
                    updateCmd.Parameters.AddWithValue("@newKettleId", newKettleId);
                    updateCmd.Parameters.AddWithValue("@batch", newBatch);
                    await updateCmd.ExecuteNonQueryAsync();
                }
            }

            MessageBox.Show("Kettle Updated");
            this.Close();
        }
    }
}
