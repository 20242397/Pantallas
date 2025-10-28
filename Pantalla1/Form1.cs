using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pantalla1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string fontFamily = "Segoe UI";
            if (rbCourier.Checked) fontFamily = "Courier New";
            else if (rbHelvetica.Checked) fontFamily = "Arial";
            else if (rbSansSerif.Checked) fontFamily = "Segoe UI";
            else if (rbTimes.Checked) fontFamily = "Times New Roman";

            float fontSize = rbSmall.Checked ? 8f :
                             rbMedium.Checked ? 12f : 16f;

            FontStyle style = FontStyle.Regular;
            if (chkBold.Checked) style |= FontStyle.Bold;
            if (chkItalic.Checked) style |= FontStyle.Italic;
            if (chkUnderline.Checked) style |= FontStyle.Underline;

            Color color = Color.Black;
            if (rbBlue.Checked) color = Color.Blue;
            else if (rbGreen.Checked) color = Color.Green;
            else if (rbRed.Checked) color = Color.Red;

            lblPreview.Font = new Font(fontFamily, fontSize, style);
            lblPreview.ForeColor = color;
            lblPreview.Text = "Preview Text";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
