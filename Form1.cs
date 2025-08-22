
using Microsoft.WindowsAPICodePack.Shell;
using Microsoft.WindowsAPICodePack.Shell.PropertySystem;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using AppUploadVideo.Properties;
using System.Windows.Media.Imaging;
using System;
using System.Globalization;
using AppUploadVideo.Service;

namespace AppUploadVideo
{
    public partial class Form1 : Form
    {
        ImageList imageList = new ImageList();
        public string pathfolder {  get; set; }
        public string shiftid { get; set; }
        public string folder_date { get; set; }
        public BSM bsm = new BSM();
        public Upload upload = new Upload();

        public Form1()
        {
            InitializeComponent();
            this.Height = Screen.PrimaryScreen.WorkingArea.Height;
            this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;
            imageList.ImageSize = new Size(128, 72);
            upload.FtpUrl = "ftp://pc3495";
            upload.FtpPassword = "@Utac1234";
            upload.FtpUsername = "wbclip";

            //this.listViewLocal.View = View.Details;
            //this.listViewLocal.Columns.Add("File Name", 200);
            //this.listViewLocal.Columns.Add("Size (KB)", 100);
            //this.listViewLocal.Columns.Add("Created", 150);

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (FormUpload upload = new FormUpload())
            {
                upload.StartPosition = FormStartPosition.CenterScreen;
                upload.ShowDialog();
                if (string.IsNullOrEmpty(upload.pathFolder) && string.IsNullOrEmpty(upload.utldate) && string.IsNullOrEmpty(upload.pathFolder))
                {
                    MessageBox.Show("กรอกข้อมูลให้ครบถ้วน", "Message Error", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    pathfolder = upload.pathFolder;
                    folder_date = upload.utldate;
                    shiftid = upload.utlshift;

                    this.listViewLocal.LargeImageList = imageList;
                    this.listViewUpload.LargeImageList = imageList;

                    string[] mp4Files = Directory.GetFiles(upload.pathFolder, "*.mp4");
                    int index = 0;

                    var date_utl = bsm.GetDateShift(upload.utldate, upload.utlshift);
                    date_utl.Read();

                    CultureInfo usCulture = new CultureInfo("en-US");

                    DateTime dt_st = DateTime.Parse(date_utl["START_DATE"].ToString(), usCulture);
                    DateTime dt_end = DateTime.Parse(date_utl["END_DATE"].ToString(), usCulture);
                    //string formatted = dt.ToString();

                    var files = mp4Files.Where(mp4Files => File.GetLastWriteTime(mp4Files) >= dt_st && File.GetLastWriteTime(mp4Files) <= dt_end);

                    foreach (string file in files)
                    {
                        Image thumb = GetVideoThumbnail(file);
                        imageList.Images.Add(thumb);

                        string fileName = Path.GetFileName(file);

                        DateTime modifiedDate = File.GetLastWriteTime(file);

                        ListViewItem item = new ListViewItem(fileName, imageList.Images.Count - 1);
                        item.SubItems.Add(modifiedDate.ToString("yyyy-MM-dd HH:mm:ss"));
                        item.Tag = modifiedDate;
                        this.listViewLocal.Items.Add(item);
                        index++;
                    }
                }
            }
        }


        public Image GetVideoThumbnail(string videoPath)
        {
            try
            {
                Bitmap thumbnail_or_icon = WindowsThumbnailProvider.GetThumbnail(videoPath, 640, 360, ThumbnailOptions.None);

                //ShellFile shellFile = ShellFile.FromFilePath(videoPath);
                //Bitmap thumbnail = shellFile.Thumbnail.ExtraLargeBitmap;
                return thumbnail_or_icon;
            }
            catch
            {
                var DefaultVideoIcon = Properties.Resources.DefaultVideoIcon;
                MemoryStream ms = new MemoryStream(DefaultVideoIcon);
                return Image.FromStream(ms);
                //return (System.Drawing.Image)Properties.Resources.DefaultVideoIcon; // fallback image
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            //Console.WriteLine("Btnclick");
            //upload.LocalPath = pathfolder;
            upload.ShiftCode = shiftid;
            upload.folder_date = folder_date;
     
            listViewUpload.ListViewItemSorter = new ListViewDateTagComparer(true); // true = เรียงจากเก่าไปใหม่
            listViewUpload.Sort();
            int index = 0;
            foreach (ListViewItem item in this.listViewUpload.Items)
            {
                string mainText = item.Text; // ค่าหลัก (คอลัมน์แรก)
                string sub1 = item.SubItems.Count > 1 ? item.SubItems[1].Text : "";
                string sub2 = item.SubItems.Count > 2 ? item.SubItems[2].Text : "";

                Console.WriteLine($"ชื่อไฟล์: {mainText}, วันที่: {sub1}, ข้อมูลอื่น: {sub2}");

                //upload.LocalPath = pathfolder;

                upload.UploadAllMp4Files($"{pathfolder}/{mainText}", index++);

            }

        }

        private void listViewLocal_ItemCheck(object sender, ItemCheckEventArgs e)
        {

        }

        private void listViewLocal_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ListViewItem viewItem = this.listViewLocal.GetItemAt(e.X, e.Y);
                if (viewItem != null)
                {
                    ContextMenuStrip menu = new ContextMenuStrip();
                    ToolStripMenuItem openItem = new ToolStripMenuItem("เลือกไฟล์อัพโหลด");
                    openItem.Click += (s, args) =>
                    {
                        this.listViewLocal.Items.Remove(viewItem);
                        this.listViewUpload.Items.Add(viewItem.Clone() as ListViewItem);
                    };

                    menu.Items.Add(openItem);
                    menu.Show(this.listViewLocal, e.Location);
                }
            }
        }

        private void listViewUpload_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ListViewItem viewItem = this.listViewUpload.GetItemAt(e.X, e.Y);
                if (viewItem != null)
                {
                    ContextMenuStrip menu = new ContextMenuStrip();
                    ToolStripMenuItem openItem = new ToolStripMenuItem("ยกเลิกอัพโหลด");
                    openItem.Click += (s, args) =>
                    {
                        this.listViewUpload.Items.Remove(viewItem);
                        this.listViewLocal.Items.Add(viewItem.Clone() as ListViewItem);
                    };

                    menu.Items.Add(openItem);
                    menu.Show(this.listViewUpload, e.Location);
                }
            }
        }
    }
}
