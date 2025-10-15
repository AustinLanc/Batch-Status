namespace BatchStatus
{
    partial class KettleEdit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            moveToKettleLabel = new Label();
            batchNumberLabel = new Label();
            batchNumberText = new TextBox();
            kettleList = new ComboBox();
            cancelButton = new Button();
            confirmButton = new Button();
            splitCheckbox = new CheckBox();
            SuspendLayout();
            // 
            // moveToKettleLabel
            // 
            moveToKettleLabel.AutoSize = true;
            moveToKettleLabel.Location = new Point(25, 30);
            moveToKettleLabel.Name = "moveToKettleLabel";
            moveToKettleLabel.Size = new Size(84, 15);
            moveToKettleLabel.TabIndex = 0;
            moveToKettleLabel.Text = "Move to Kettle";
            // 
            // batchNumberLabel
            // 
            batchNumberLabel.AutoSize = true;
            batchNumberLabel.Location = new Point(24, 63);
            batchNumberLabel.Name = "batchNumberLabel";
            batchNumberLabel.Size = new Size(84, 15);
            batchNumberLabel.TabIndex = 1;
            batchNumberLabel.Text = "Batch Number";
            // 
            // batchNumberText
            // 
            batchNumberText.Location = new Point(114, 60);
            batchNumberText.Name = "batchNumberText";
            batchNumberText.Size = new Size(122, 23);
            batchNumberText.TabIndex = 2;
            // 
            // kettleList
            // 
            kettleList.FormattingEnabled = true;
            kettleList.Items.AddRange(new object[] { "Autoclave", "K13", "K14", "K1", "K2", "K3", "K4", "K5", "K6", "K7", "K9", "K10", "K11", "Storage Tank" });
            kettleList.Location = new Point(115, 27);
            kettleList.Name = "kettleList";
            kettleList.Size = new Size(121, 23);
            kettleList.TabIndex = 3;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(24, 136);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(96, 23);
            cancelButton.TabIndex = 4;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // confirmButton
            // 
            confirmButton.Location = new Point(140, 136);
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(96, 23);
            confirmButton.TabIndex = 5;
            confirmButton.Text = "Confirm";
            confirmButton.UseVisualStyleBackColor = true;
            confirmButton.Click += confirmButton_Click;
            // 
            // splitCheckbox
            // 
            splitCheckbox.AutoSize = true;
            splitCheckbox.Location = new Point(115, 100);
            splitCheckbox.Name = "splitCheckbox";
            splitCheckbox.Size = new Size(79, 19);
            splitCheckbox.TabIndex = 6;
            splitCheckbox.Text = "First Split?";
            splitCheckbox.UseVisualStyleBackColor = true;
            // 
            // KettleEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(262, 176);
            Controls.Add(splitCheckbox);
            Controls.Add(confirmButton);
            Controls.Add(cancelButton);
            Controls.Add(kettleList);
            Controls.Add(batchNumberText);
            Controls.Add(batchNumberLabel);
            Controls.Add(moveToKettleLabel);
            Name = "KettleEdit";
            Text = "Kettle Edit";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label moveToKettleLabel;
        private Label batchNumberLabel;
        private TextBox batchNumberText;
        private ComboBox kettleList;
        private Button cancelButton;
        private Button confirmButton;
        private CheckBox splitCheckbox;
    }
}