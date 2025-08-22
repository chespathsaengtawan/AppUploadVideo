namespace AppUploadVideo
{
    partial class FormUpload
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
            label1 = new Label();
            label3 = new Label();
            btnCreateStream = new Button();
            label2 = new Label();
            labelFolder = new Label();
            buttonFolder = new Button();
            dateWork = new DateTimePicker();
            comboBoxShift = new ComboBox();
            labelLoad = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(158, 24);
            label1.TabIndex = 0;
            label1.Text = "วันที่ (WORK DATE) : ";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(360, 27);
            label3.Name = "label3";
            label3.Size = new Size(149, 24);
            label3.TabIndex = 2;
            label3.Text = "กะ (SHIFT) : ";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCreateStream
            // 
            btnCreateStream.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateStream.Location = new Point(170, 123);
            btnCreateStream.Name = "btnCreateStream";
            btnCreateStream.Size = new Size(230, 34);
            btnCreateStream.TabIndex = 4;
            btnCreateStream.Text = "สร้างโฟล์เดอร์ และค้นหาไฟล์";
            btnCreateStream.UseVisualStyleBackColor = true;
            btnCreateStream.Click += btnCreateStream_Click;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 82);
            label2.Name = "label2";
            label2.Size = new Size(149, 24);
            label2.TabIndex = 5;
            label2.Text = "LOCATION  : ";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelFolder
            // 
            labelFolder.BorderStyle = BorderStyle.Fixed3D;
            labelFolder.FlatStyle = FlatStyle.Flat;
            labelFolder.Font = new Font("Segoe UI", 12F);
            labelFolder.Location = new Point(170, 78);
            labelFolder.Name = "labelFolder";
            labelFolder.Size = new Size(439, 34);
            labelFolder.TabIndex = 6;
            // 
            // buttonFolder
            // 
            buttonFolder.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonFolder.Location = new Point(624, 78);
            buttonFolder.Name = "buttonFolder";
            buttonFolder.Size = new Size(72, 34);
            buttonFolder.TabIndex = 7;
            buttonFolder.Text = "ค้นหา";
            buttonFolder.UseVisualStyleBackColor = true;
            buttonFolder.Click += buttonFolder_Click;
            // 
            // dateWork
            // 
            dateWork.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateWork.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateWork.Location = new Point(170, 27);
            dateWork.Name = "dateWork";
            dateWork.Size = new Size(200, 29);
            dateWork.TabIndex = 8;
            dateWork.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // comboBoxShift
            // 
            comboBoxShift.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxShift.FormattingEnabled = true;
            comboBoxShift.Location = new Point(515, 27);
            comboBoxShift.Name = "comboBoxShift";
            comboBoxShift.Size = new Size(121, 29);
            comboBoxShift.TabIndex = 9;
            comboBoxShift.SelectedIndexChanged += comboBoxShift_SelectedIndexChanged;
            // 
            // labelLoad
            // 
            labelLoad.Location = new Point(420, 126);
            labelLoad.Name = "labelLoad";
            labelLoad.Size = new Size(38, 31);
            labelLoad.TabIndex = 10;
            // 
            // FormUpload
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(708, 174);
            Controls.Add(labelLoad);
            Controls.Add(comboBoxShift);
            Controls.Add(dateWork);
            Controls.Add(buttonFolder);
            Controls.Add(labelFolder);
            Controls.Add(label2);
            Controls.Add(btnCreateStream);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "FormUpload";
            Text = "FormUpload";
            Load += FormUpload_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label3;
        private Button btnCreateStream;
        private Label label2;
        private Label labelFolder;
        private Button buttonFolder;
        private DateTimePicker dateWork;
        private ComboBox comboBoxShift;
        private Label labelLoad;
    }
}