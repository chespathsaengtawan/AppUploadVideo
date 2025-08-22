using System.IO;
using System.Net;

namespace AppUploadVideo.Service
{
    public class Upload
    {
        private string _localPath;
        public string LocalPath
        {
            get { return _localPath; }
            set { _localPath = value; }
        }
        private string _ftpUrl;
        public string FtpUrl
        {
            get { return _ftpUrl; }
            set { _ftpUrl = value; }
        }
        private  string _ftpUsername;
        public string FtpUsername
        {
            //get { return _ftpUsername; }
            set { _ftpUsername = value; }
        }
        private  string _ftpPassword;
        public string FtpPassword
        {
            //get { return _ftpUsername; }
            set { _ftpPassword = value; }
        }
        private  string _shiftCode;
        public string ShiftCode
        {
            get { return _shiftCode; }
            set { _shiftCode = value; }
        }

        public string folder_date { get; set; }
        public Upload()
        {
            //string localPath, string ftpUrl, string ftpUsername, string ftpPassword, string shiftCode
            //_localPath = localPath;
            //_ftpUrl = ftpUrl;
            //_ftpUsername = ftpUsername;
            //_ftpPassword = ftpPassword;
           // _shiftCode = shiftCode.ToUpper() == "N" ? "N" : "D"; // Default เป็น D
        }
        public void UploadAllMp4Files(string filePath,int seq)
        {
            //var mp4Files = Directory.GetFiles(_localPath, "*.mp4");

            //foreach (var filePath in mp4Files)
            //{
                string originalName = Path.GetFileNameWithoutExtension(filePath); // เช่น 20250315163116_0037
                string extension = Path.GetExtension(filePath);
                string newFileName = ConvertFilename(originalName, _shiftCode, seq) + extension;

                string fullFtpPath = $"{_ftpUrl}/{folder_date}/{newFileName}";

                var request = (FtpWebRequest)WebRequest.Create(fullFtpPath);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(_ftpUsername, _ftpPassword);
                request.UsePassive = true;
                request.UseBinary = true;
                request.KeepAlive = false;

                using var fileStream = File.OpenRead(filePath);
                using var ftpStream = request.GetRequestStream();
                fileStream.CopyTo(ftpStream);

                Console.WriteLine($"Uploaded: {newFileName}");
            //}
        }


        public void CreateFtpFolder()
        {
            try
            {
                // ตัวอย่าง: ftpUrl = "ftp://example.com/newfolder"
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create($"{_ftpUrl}/{folder_date}");
                request.Method = WebRequestMethods.Ftp.MakeDirectory;

                request.Credentials = new NetworkCredential(_ftpUsername, _ftpPassword);
                request.UsePassive = true;
                request.UseBinary = true;
                request.KeepAlive = false;

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    Console.WriteLine("Folder created: " + response.StatusDescription);
                }
            }
            catch (WebException ex)
            {
                FtpWebResponse response = (FtpWebResponse)ex.Response;
                Console.WriteLine("Error: " + response.StatusDescription);
            }
        }


        private string ConvertFilename(string originalName, string shiftCode, int seq)
        {
            var parts = originalName.Split('_');
            if (parts.Length != 2) return originalName;

            string timestamp = parts[0]; // 20250315163116
            //string runNumberStr = parts[1]; // 0037
            string runNumberStr = string.Format("{0}", seq.ToString().PadLeft(2, '0'));

            if (!DateTime.TryParseExact(timestamp, "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out DateTime dt))
                return originalName;

            return $"{dt:MMddyyyy}{shiftCode}-{int.Parse(runNumberStr)}";
        }
    }
}
