namespace AppUploadVideo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            listViewUpload = new ListView();
            listViewLocal = new ListView();
            panel1 = new Panel();
            btnUpload = new Button();
            btnSearch = new Button();
            label1 = new Label();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1104, 563);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(listViewUpload, 1, 0);
            tableLayoutPanel2.Controls.Add(listViewLocal, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 48);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(1098, 512);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // listViewUpload
            // 
            listViewUpload.Dock = DockStyle.Fill;
            listViewUpload.Location = new Point(559, 10);
            listViewUpload.Margin = new Padding(10);
            listViewUpload.Name = "listViewUpload";
            listViewUpload.Size = new Size(529, 492);
            listViewUpload.TabIndex = 1;
            listViewUpload.UseCompatibleStateImageBehavior = false;
            listViewUpload.MouseClick += listViewUpload_MouseClick;
            // 
            // listViewLocal
            // 
            listViewLocal.Dock = DockStyle.Fill;
            listViewLocal.Location = new Point(10, 10);
            listViewLocal.Margin = new Padding(10);
            listViewLocal.Name = "listViewLocal";
            listViewLocal.Size = new Size(529, 492);
            listViewLocal.TabIndex = 0;
            listViewLocal.UseCompatibleStateImageBehavior = false;
            listViewLocal.ItemCheck += listViewLocal_ItemCheck;
            listViewLocal.MouseClick += listViewLocal_MouseClick;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnUpload);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(5, 5);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(2);
            panel1.Size = new Size(1094, 35);
            panel1.TabIndex = 1;
            // 
            // btnUpload
            // 
            btnUpload.Dock = DockStyle.Right;
            btnUpload.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpload.Location = new Point(1015, 2);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(75, 29);
            btnUpload.TabIndex = 3;
            btnUpload.Text = "อัพโหลด";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnSearch
            // 
            btnSearch.Dock = DockStyle.Left;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(179, 2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(87, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "เลือกไฟล์";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(2, 2);
            label1.Name = "label1";
            label1.Size = new Size(177, 29);
            label1.TabIndex = 0;
            label1.Text = "WB Upload Clip";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1104, 563);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private ListView listViewUpload;
        private ListView listViewLocal;
        private Panel panel1;
        private Label label1;
        private Button btnSearch;
        private Button btnUpload;
    }
}
