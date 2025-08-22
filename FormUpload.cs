using AppUploadVideo.Service;
using System.ComponentModel;
using System.Windows.Controls;

namespace AppUploadVideo
{
    public partial class FormUpload : Form
    {
        //private readonly BSM _bsm;
        public bool IsUpload { get; set; } = false;
        public string pathFolder { get; set; }
        public string utldate { get; set; }
        public string utlshift { get; set; }

        private Upload upftp = new Upload();
        public FormUpload()
        {
            InitializeComponent();
            //_bsm = bsm;
            upftp.FtpUrl = "ftp://pc3495";
            upftp.FtpPassword = "@Utac1234";
            upftp.FtpUsername = "wbclip";

            comboBoxShift.DisplayMember = "Key";
            comboBoxShift.ValueMember = "Value";

            comboBoxShift.Items.Add(new KeyValuePair<string, string>("กะเช้า", "D"));
            comboBoxShift.Items.Add(new KeyValuePair<string, string>("กะดึก", "N"));

            
        }

        private void FormUpload_Load(object sender, EventArgs e)
        {

            dateWork.Format = DateTimePickerFormat.Custom;
            dateWork.CustomFormat = "yyyy-MM-dd";

            //this.label1.Text = reader["UTL_START_DATE"].ToString();
        }

        private void btnCreateStream_Click(object sender, EventArgs e)
        {
            upftp.folder_date = utldate;
            upftp.CreateFtpFolder();
            this.Close();
        }

        private void buttonFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            folderBrowserDialog.ShowHiddenFiles = true;

            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                pathFolder = folderBrowserDialog.SelectedPath;
                this.labelFolder.Text = pathFolder;
            }
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            utldate  = dateWork.Value.ToString("yyyy-MM-dd");
            
        }

        private void comboBoxShift_SelectedIndexChanged(object sender, EventArgs e)
        {

            var selected = (KeyValuePair<string, string>)comboBoxShift.SelectedItem;
            utlshift = selected.Value;
        }

        private void backgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //pictureBoxProgress.Text = $"Uploaded {e.ProgressPercentage} %";
            byte[] LoadingIcon = Properties.Resources.Loading; 
            MemoryStream LoadingIconMs = new MemoryStream(LoadingIcon);

            //labelLoad.Image = ;

        }
    }
}
