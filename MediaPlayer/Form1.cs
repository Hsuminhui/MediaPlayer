using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaPlayer
{
    public partial class frmMediaPlayer : Form
    {
        public frmMediaPlayer()
        {
            InitializeComponent();
            lbl.Text = "請點擊瀏覽，載入影片!";
        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "WMV files (*,wmv)|*.wmv|MP4 files(*.mp4)|*.mp4|AVI files(*.avi)|*.avi|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                wmpVideo.URL = ofd.FileName;
                wmpVideo.Ctlcontrols.stop();
                lbl.Text = "影片已載入! 請點擊播放按鈕";
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            wmpVideo.stretchToFit = true;
            wmpVideo.Ctlcontrols.play();
            lbl.Text = "影片播放中";
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.pause();
            lbl.Text = "影片暫停中";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.stop();
            lbl.Text = "影片停止";
        }
    }
}
