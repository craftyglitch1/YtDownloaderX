using System.Diagnostics;

namespace YtDownloaderX
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Process ytdlp = new Process();

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Icon = Properties.Resources.goon;
            ytdlp.StartInfo.FileName = "yt-dlp.exe";
            ytdlp.StartInfo.UseShellExecute = false;
            ytdlp.StartInfo.CreateNoWindow = true;
            ytdlp.StartInfo.RedirectStandardOutput = true;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            try
            {
                //Process.Start(ytdlp.StartInfo);
                ytdlp.Start();
                ytdlp.Kill();
                MessageBox.Show("yt-dlp started successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting yt-dlp: make sure you have it installed.");
            }
        }

        public string getTitle(string url)
        {
            string title = "";
            ytdlp.StartInfo.Arguments = $"--skip-download --get-title {url}";
            lblOutput.Text = "Getting video title...";
            Application.DoEvents();
            ytdlp.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    title = e.Data;
                }
            };
            ytdlp.Start();
            ytdlp.BeginOutputReadLine();
            ytdlp.WaitForExit();
            ytdlp.CancelOutputRead();
            ytdlp.WaitForExit();
            lblOutput.Text = string.Empty;
            MessageBox.Show($"Identified video as \"{title}\"");
            ytdlp.Kill();
            return title;
        }

        private void btnMp3_Click(object sender, EventArgs e)
        {
            bool isUrl = txtUrl.Text.StartsWith("https://youtube.com/watch?v=") || txtUrl.Text.StartsWith("https://www.youtube.com/watch?v=");
            if (txtUrl.Text != string.Empty)
            {
                if (isUrl)
                {
                    string videoId = txtUrl.Text.Split('=')[1];
                    if (videoId != "")
                    {
                        string title = getTitle(txtUrl.Text);
                        if (chooseSaveLocation.ShowDialog() == DialogResult.OK)
                        {
                            ytdlp.StartInfo.Arguments = $"-f bestaudio --extract-audio --audio-format mp3 -o \"{chooseSaveLocation.SelectedPath}\\{title}.mp3\" {txtUrl.Text}";
                            ytdlp.OutputDataReceived += (sender, e) =>
                            {
                                if (!string.IsNullOrEmpty(e.Data))
                                {
                                    lblOutput.Text = e.Data;
                                }
                            };
                            ytdlp.Start();
                            ytdlp.BeginOutputReadLine();
                            ytdlp.WaitForExit();
                            ytdlp.CancelOutputRead();
                            MessageBox.Show($"Downloaded to {chooseSaveLocation.SelectedPath}");
                            ytdlp.Kill();
                            lblOutput.Text = "Done!";
                        }
                    }
                    else
                        MessageBox.Show("No video was found");
                }
                else
                    MessageBox.Show("Inputted text is not a URL!");
            }
            else
                MessageBox.Show("Please enter some text.");
        }

        private void btnMp4_Click(object sender, EventArgs e)
        {
            bool isUrl = txtUrl.Text.StartsWith("https://youtube.com/watch?v=") || txtUrl.Text.StartsWith("https://www.youtube.com/watch?v=");
            if (txtUrl.Text != string.Empty)
            {
                if (isUrl)
                {
                    string videoId = txtUrl.Text.Split('=')[1];
                    if (videoId != "")
                    {
                        string title = getTitle(txtUrl.Text);
                        if (chooseSaveLocation.ShowDialog() == DialogResult.OK)
                        {
                            ytdlp.StartInfo.Arguments = $"-f \"bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]\" -o \"{chooseSaveLocation.SelectedPath}\\{title}.mp4\" {txtUrl.Text}";
                            ytdlp.OutputDataReceived += (sender, e) =>
                            {
                                if (!string.IsNullOrEmpty(e.Data))
                                {
                                    lblOutput.Text = e.Data;
                                }
                            };
                            ytdlp.Start();
                            ytdlp.BeginOutputReadLine();
                            ytdlp.WaitForExit();
                            ytdlp.CancelOutputRead();
                            MessageBox.Show($"Downloaded to {chooseSaveLocation.SelectedPath}");
                            ytdlp.Kill();
                            lblOutput.Text = "Done!";
                        }
                    }
                    else
                        MessageBox.Show("No video was found");
                }
                else
                    MessageBox.Show("Inputted text is not a URL!");
            }
            else
                MessageBox.Show("Please enter some text.");
        }
    }
}
