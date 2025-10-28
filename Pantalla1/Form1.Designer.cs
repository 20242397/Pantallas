namespace Pantalla1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpFamily = new System.Windows.Forms.GroupBox();
            this.rbCourier = new System.Windows.Forms.RadioButton();
            this.rbHelvetica = new System.Windows.Forms.RadioButton();
            this.rbSansSerif = new System.Windows.Forms.RadioButton();
            this.rbTimes = new System.Windows.Forms.RadioButton();

            this.grpPitch = new System.Windows.Forms.GroupBox();
            this.rb10 = new System.Windows.Forms.RadioButton();
            this.rb12 = new System.Windows.Forms.RadioButton();
            this.rb15 = new System.Windows.Forms.RadioButton();
            this.rbProp = new System.Windows.Forms.RadioButton();

            this.grpBorder = new System.Windows.Forms.GroupBox();
            this.rbBorder1 = new System.Windows.Forms.RadioButton();
            this.rbBorder2 = new System.Windows.Forms.RadioButton();
            this.rbBorder3 = new System.Windows.Forms.RadioButton();
            this.rbBorder4 = new System.Windows.Forms.RadioButton();

            this.grpSize = new System.Windows.Forms.GroupBox();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbLarge = new System.Windows.Forms.RadioButton();

            this.grpStyle = new System.Windows.Forms.GroupBox();
            this.chkBold = new System.Windows.Forms.CheckBox();
            this.chkItalic = new System.Windows.Forms.CheckBox();
            this.chkUnderline = new System.Windows.Forms.CheckBox();

            this.grpColor = new System.Windows.Forms.GroupBox();
            this.rbBlack = new System.Windows.Forms.RadioButton();
            this.rbBlue = new System.Windows.Forms.RadioButton();
            this.rbGreen = new System.Windows.Forms.RadioButton();
            this.rbRed = new System.Windows.Forms.RadioButton();

            this.btnOK = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.lblPreview = new System.Windows.Forms.Label();

            // ----- FORM -----
            this.SuspendLayout();
            this.Text = "Text Properties";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ClientSize = new System.Drawing.Size(760, 480);

            int marginX = 20, marginY = 20, boxW = 220, boxH = 120, col = 240, row = 140;

            // ----- FAMILY -----
            this.grpFamily.Text = "Family";
            this.grpFamily.SetBounds(marginX, marginY, boxW, boxH);
            this.rbCourier.Text = "Courier";
            this.rbHelvetica.Text = "Helvetica";
            this.rbSansSerif.Text = "Sans Serif";
            this.rbTimes.Text = "Times";
            // apilados verticales
            this.rbCourier.Location = new System.Drawing.Point(12, 22);
            this.rbHelvetica.Location = new System.Drawing.Point(12, 44);
            this.rbSansSerif.Location = new System.Drawing.Point(12, 66);
            this.rbTimes.Location = new System.Drawing.Point(12, 88);
            this.grpFamily.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.rbCourier, this.rbHelvetica, this.rbSansSerif, this.rbTimes
    });

            // ----- PITCH -----
            this.grpPitch.Text = "Pitch";
            this.grpPitch.SetBounds(marginX + col, marginY, boxW, boxH);
            this.rb10.Text = "10 CPI";
            this.rb12.Text = "12 CPI";
            this.rb15.Text = "15 CPI";
            this.rbProp.Text = "Proportional";
            this.rb10.Location = new System.Drawing.Point(12, 22);
            this.rb12.Location = new System.Drawing.Point(12, 44);
            this.rb15.Location = new System.Drawing.Point(12, 66);
            this.rbProp.Location = new System.Drawing.Point(12, 88);
            this.grpPitch.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.rb10, this.rb12, this.rb15, this.rbProp
    });

            // ----- BORDER -----
            this.grpBorder.Text = "Border";
            this.grpBorder.SetBounds(marginX + col * 2, marginY, boxW, boxH);
            this.rbBorder1.Text = "────";
            this.rbBorder2.Text = "───";
            this.rbBorder3.Text = "⋯⋯⋯";
            this.rbBorder4.Text = "████";
            this.rbBorder1.Location = new System.Drawing.Point(12, 22);
            this.rbBorder2.Location = new System.Drawing.Point(12, 44);
            this.rbBorder3.Location = new System.Drawing.Point(12, 66);
            this.rbBorder4.Location = new System.Drawing.Point(12, 88);
            this.grpBorder.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.rbBorder1, this.rbBorder2, this.rbBorder3, this.rbBorder4
    });

            // ----- SIZE -----
            this.grpSize.Text = "Size";
            this.grpSize.SetBounds(marginX, marginY + row, boxW, boxH);
            this.rbSmall.Text = "Small";
            this.rbMedium.Text = "Medium";
            this.rbLarge.Text = "Large";
            this.rbSmall.Location = new System.Drawing.Point(12, 22);
            this.rbMedium.Location = new System.Drawing.Point(12, 44);
            this.rbLarge.Location = new System.Drawing.Point(12, 66);
            this.grpSize.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.rbSmall, this.rbMedium, this.rbLarge
    });

            // ----- STYLE -----
            this.grpStyle.Text = "Style";
            this.grpStyle.SetBounds(marginX + col, marginY + row, boxW, boxH);
            this.chkBold.Text = "Bold";
            this.chkItalic.Text = "Italic";
            this.chkUnderline.Text = "Underline";
            this.chkBold.Location = new System.Drawing.Point(12, 22);
            this.chkItalic.Location = new System.Drawing.Point(12, 44);
            this.chkUnderline.Location = new System.Drawing.Point(12, 66);
            this.grpStyle.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.chkBold, this.chkItalic, this.chkUnderline
    });

            // ----- COLOR -----
            this.grpColor.Text = "Color";
            this.grpColor.SetBounds(marginX + col * 2, marginY + row, boxW, boxH);
            this.rbBlack.Text = "Black";
            this.rbBlue.Text = "Blue";
            this.rbGreen.Text = "Green";
            this.rbRed.Text = "Red";
            this.rbBlack.Location = new System.Drawing.Point(12, 22);
            this.rbBlue.Location = new System.Drawing.Point(12, 44);
            this.rbGreen.Location = new System.Drawing.Point(12, 66);
            this.rbRed.Location = new System.Drawing.Point(12, 88);
            this.grpColor.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.rbBlack, this.rbBlue, this.rbGreen, this.rbRed
    });

            // ----- PREVIEW -----
            this.lblPreview.Text = "Preview Text";
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblPreview.AutoSize = true;
            this.lblPreview.Location = new System.Drawing.Point(320, 310);

            // ----- BUTTONS -----
            this.btnOK.Text = "OK";
            this.btnApply.Text = "Apply";
            this.btnCancel.Text = "Cancel";
            this.btnHelp.Text = "Help";
            this.btnOK.SetBounds(200, 380, 90, 32);
            this.btnApply.SetBounds(300, 380, 90, 32);
            this.btnCancel.SetBounds(400, 380, 90, 32);
            this.btnHelp.SetBounds(500, 380, 90, 32);

            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ----- ADD CONTROLS -----
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
        this.grpFamily, this.grpPitch, this.grpBorder,
        this.grpSize, this.grpStyle, this.grpColor,
        this.lblPreview, this.btnOK, this.btnApply, this.btnCancel, this.btnHelp
    });

            this.ResumeLayout(false);
        }


        private System.Windows.Forms.GroupBox grpFamily;
        private System.Windows.Forms.RadioButton rbCourier, rbHelvetica, rbSansSerif, rbTimes;
        private System.Windows.Forms.GroupBox grpPitch;
        private System.Windows.Forms.RadioButton rb10, rb12, rb15, rbProp;
        private System.Windows.Forms.GroupBox grpBorder;
        private System.Windows.Forms.RadioButton rbBorder1, rbBorder2, rbBorder3, rbBorder4;
        private System.Windows.Forms.GroupBox grpSize;
        private System.Windows.Forms.RadioButton rbSmall, rbMedium, rbLarge;
        private System.Windows.Forms.GroupBox grpStyle;
        private System.Windows.Forms.CheckBox chkBold, chkItalic, chkUnderline;
        private System.Windows.Forms.GroupBox grpColor;
        private System.Windows.Forms.RadioButton rbBlack, rbBlue, rbGreen, rbRed;
        private System.Windows.Forms.Button btnOK, btnApply, btnCancel, btnHelp;
        private System.Windows.Forms.Label lblPreview;
    }
}
