using System;
using System.Windows.Forms;

namespace Pantalla1
{
        partial class Form2 : Form
        {
            private System.ComponentModel.IContainer components = null;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                    components.Dispose();
                base.Dispose(disposing);
            }

            #region Windows Form Designer generated code
            private void InitializeComponent()
            {
                // ====== HEADER ======
                this.pnlHeader = new Panel();
                this.lblHeader = new Label();

                // ====== APPLICATION ======
                this.grpApplication = new GroupBox();
                this.lblProgram = new Label();
                this.lblTitle = new Label();
                this.lblParams = new Label();
                this.lblDir = new Label();
                this.txtProgram = new TextBox();
                this.txtTitle = new TextBox();
                this.txtParams = new TextBox();
                this.txtDir = new TextBox();

                // ====== MEMORY ======
                this.grpMemory = new GroupBox();
                this.lblReal = new Label();
                this.lblEMS = new Label();
                this.lblXMS = new Label();
                this.lblVideo = new Label();

                this.lblRequired = new Label();
                this.lblDesired = new Label();
                this.lblLimitA = new Label();
                this.lblLimitB = new Label();
                this.lblType = new Label();

                this.txtRealReq = new TextBox();
                this.txtRealDes = new TextBox();
                this.txtEMSReq = new TextBox();
                this.txtEMSLim = new TextBox();
                this.txtXMSReq = new TextBox();
                this.txtXMSLim = new TextBox();

                this.kbRealReq = new Label();
                this.kbRealDes = new Label();
                this.kbEMSReq = new Label();
                this.kbEMSLim = new Label();
                this.kbXMSReq = new Label();
                this.kbXMSLim = new Label();

                this.rbText = new RadioButton();
                this.rbLow = new RadioButton();
                this.rbHigh = new RadioButton();

                // ====== INFERIOR ======
                this.grpDisplay = new GroupBox();
                this.rbFull = new RadioButton();
                this.rbWindowed = new RadioButton();

                this.grpExecution = new GroupBox();
                this.rbBackground = new RadioButton();
                this.rbExclusive = new RadioButton();

                this.grpWindow = new GroupBox();
                this.chkClose = new CheckBox();

                // ====== FORM ======
                this.SuspendLayout();
                this.ClientSize = new System.Drawing.Size(720, 520);
                this.BackColor = System.Drawing.Color.WhiteSmoke;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.StartPosition = FormStartPosition.CenterScreen;
                this.Font = new System.Drawing.Font("Segoe UI", 9F);
                this.Text = "PIF Editor";

                // ====== HEADER ======
                this.pnlHeader.BackColor = System.Drawing.Color.Black;
                this.pnlHeader.SetBounds(0, 0, 720, 42);
                this.lblHeader.Text = "PIF EDITOR";
                this.lblHeader.AutoSize = false;
                this.lblHeader.ForeColor = System.Drawing.Color.White;
                this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                this.lblHeader.Dock = DockStyle.Fill;
                this.pnlHeader.Controls.Add(this.lblHeader);

                // ====== APPLICATION ======
                this.grpApplication.Text = "APPLICATION";
                this.grpApplication.SetBounds(20, 52, 670, 145);
                this.lblProgram.Text = "Program Filename:";
                this.lblTitle.Text = "Window Title:";
                this.lblParams.Text = "Optional Parameters:";
                this.lblDir.Text = "Start-up Directory:";

                this.lblProgram.AutoSize = this.lblTitle.AutoSize = this.lblParams.AutoSize = this.lblDir.AutoSize = true;
                this.lblProgram.Location = new System.Drawing.Point(20, 32);
                this.lblTitle.Location = new System.Drawing.Point(20, 62);
                this.lblParams.Location = new System.Drawing.Point(20, 92);
                this.lblDir.Location = new System.Drawing.Point(20, 122);

                this.txtProgram.SetBounds(160, 28, 480, 23);
                this.txtTitle.SetBounds(160, 58, 480, 23);
                this.txtParams.SetBounds(160, 88, 480, 23);
                this.txtDir.SetBounds(160, 118, 480, 23);

                this.grpApplication.Controls.AddRange(new Control[] {
                lblProgram, lblTitle, lblParams, lblDir,
                txtProgram, txtTitle, txtParams, txtDir
                });

            // ====== MEMORY ======
            this.grpMemory.Text = "MEMORY";
            this.grpMemory.SetBounds(20, 201, 670, 175);
            this.grpMemory.Font = new System.Drawing.Font("Segoe UI", 9F);

            // --- Etiquetas de fila ---
            this.lblReal.Text = "REAL >";
            this.lblEMS.Text = "EMS >";
            this.lblXMS.Text = "XMS >";
            this.lblVideo.Text = "VIDEO >";
            this.lblReal.AutoSize = this.lblEMS.AutoSize = this.lblXMS.AutoSize = this.lblVideo.AutoSize = true;
            this.lblReal.Location = new System.Drawing.Point(35, 38);
            this.lblEMS.Location = new System.Drawing.Point(35, 70);
            this.lblXMS.Location = new System.Drawing.Point(35, 102);
            this.lblVideo.Location = new System.Drawing.Point(35, 138);

            
            this.lblDesired.Text = "Desired:";
            this.lblLimitA.Text = "Limit:";
            this.lblLimitB.Text = "Limit:";
            this.lblRequired.AutoSize = this.lblDesired.AutoSize = this.lblLimitA.AutoSize = this.lblLimitB.AutoSize = true;
            
            this.lblDesired.Location = new System.Drawing.Point(405, 38);
            this.lblLimitA.Location = new System.Drawing.Point(405, 70);
            this.lblLimitB.Location = new System.Drawing.Point(405, 102);

            // === REAL Row ===
            this.lblRealReq = new Label();
            this.lblRealReq.Text = "Required:";
            
            this.lblRealReq.AutoSize = true;
            this.lblRealReq.Location = new System.Drawing.Point(135, 38);

            this.txtRealReq.SetBounds(210, 35, 80, 23);
            this.txtRealDes.SetBounds(470, 35, 95, 23);
            this.kbRealReq.Text = this.kbRealDes.Text = "KB";
            this.kbRealReq.AutoSize = this.kbRealDes.AutoSize = true;
            this.kbRealReq.Location = new System.Drawing.Point(290, 38);
            


            this.txtRealDes.SetBounds(470, 35, 75, 23);
            this.kbRealDes.Text = "KB";
            this.kbRealDes.AutoSize = true;
            this.kbRealDes.Location = new System.Drawing.Point(545, 38);

            // === EMS Row ===
            this.lblEMSReq = new Label();
            this.lblEMSReq.Text = "Required:";
            this.lblEMSReq.AutoSize = true;
            this.lblEMSReq.Location = new System.Drawing.Point(135, 70);

            this.txtEMSReq.SetBounds(210, 67, 95, 23);
            this.txtEMSLim.SetBounds(470, 67, 95, 23);
            this.kbEMSReq.Text = this.kbEMSLim.Text = "KB";
            this.kbEMSReq.AutoSize = this.kbEMSLim.AutoSize = true;
            this.kbEMSReq.Location = new System.Drawing.Point(305, 70);
            this.kbEMSLim.Location = new System.Drawing.Point(565, 70);

            // === XMS Row ===
            this.lblXMSReq = new Label();
            this.lblXMSReq.Text = "Required:";
            this.lblXMSReq.AutoSize = true;
            this.lblXMSReq.Location = new System.Drawing.Point(135, 102);

            this.txtXMSReq.SetBounds(210, 99, 95, 23);
            this.txtXMSLim.SetBounds(470, 99, 95, 23);
            this.kbXMSReq.Text = this.kbXMSLim.Text = "KB";
            this.kbXMSReq.AutoSize = this.kbXMSLim.AutoSize = true;
            this.kbXMSReq.Location = new System.Drawing.Point(305, 102);
            this.kbXMSLim.Location = new System.Drawing.Point(565, 102);

            // === VIDEO Row ===
            this.lblType.Text = "Type:";
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(135, 138);

            // --- Nuevo subgrupo para los radio buttons ---
            this.grpVideoType = new GroupBox();
            this.grpVideoType.SetBounds(210, 120, 415, 45);
            this.grpVideoType.FlatStyle = FlatStyle.Standard;
            this.grpVideoType.TabStop = false; 

            this.rbText.Text = "Text";
            this.rbLow.Text = "Low Graphics";
            this.rbHigh.Text = "High Graphics";
            this.rbHigh.Checked = true;

            this.rbText.Location = new System.Drawing.Point(20, 15);
            this.rbLow.Location = new System.Drawing.Point(140, 15);
            this.rbHigh.Location = new System.Drawing.Point(310, 15);

            // Añadimos los radio buttons al subgrupo
            this.grpVideoType.Controls.AddRange(new Control[] { rbText, rbLow, rbHigh });

            // --- Agregar a MEMORY ---
            this.grpMemory.Controls.AddRange(new Control[] {
    lblReal, lblEMS, lblXMS, lblVideo,
    lblRequired, lblDesired, lblLimitA, lblLimitB, lblType,
    lblRealReq, lblEMSReq, lblXMSReq,
    txtRealReq, txtRealDes, txtEMSReq, txtEMSLim, txtXMSReq, txtXMSLim,
    kbRealReq, kbRealDes, kbEMSReq, kbEMSLim, kbXMSReq, kbXMSLim,
    grpVideoType // ✅ en vez de los radioButtons sueltos
});







            // ====== INFERIOR ======
            this.grpDisplay.Text = "Display Usage";
                this.grpDisplay.SetBounds(20, 382, 200, 90);
                this.rbFull.Text = "Full Screen";
                this.rbWindowed.Text = "Windowed";
                this.rbWindowed.Checked = true;
                this.rbFull.Location = new System.Drawing.Point(15, 25);
                this.rbWindowed.Location = new System.Drawing.Point(15, 50);
                this.grpDisplay.Controls.AddRange(new Control[] { rbFull, rbWindowed });

                this.grpExecution.Text = "Execution";
                this.grpExecution.SetBounds(250, 382, 200, 90);
                this.rbBackground.Text = "Background";
                this.rbExclusive.Text = "Exclusive";
                this.rbBackground.Checked = true;
                this.rbBackground.Location = new System.Drawing.Point(15, 25);
                this.rbExclusive.Location = new System.Drawing.Point(15, 50);
                this.grpExecution.Controls.AddRange(new Control[] { rbBackground, rbExclusive });

                this.grpWindow.Text = "Window";
                this.grpWindow.SetBounds(480, 382, 200, 90);
                this.chkClose.Text = "Close on Exit";
                this.chkClose.Location = new System.Drawing.Point(15, 40);
                this.grpWindow.Controls.Add(this.chkClose);

                // ====== ADD ROOT CONTROLS ======
                this.Controls.AddRange(new Control[] {
                pnlHeader, grpApplication, grpMemory, grpDisplay, grpExecution, grpWindow
                });

                this.ResumeLayout(false);
            }
            #endregion

            // ====== FIELDS ======
            private Panel pnlHeader;
            private Label lblHeader;

            private GroupBox grpApplication;
            private Label lblProgram, lblTitle, lblParams, lblDir;
            private TextBox txtProgram, txtTitle, txtParams, txtDir;

            private GroupBox grpMemory;
            private Label lblReal, lblEMS, lblXMS, lblVideo;
            private Label lblRequired, lblDesired, lblLimitA, lblLimitB, lblType;
            private TextBox txtRealReq, txtRealDes, txtEMSReq, txtEMSLim, txtXMSReq, txtXMSLim;
            private Label kbRealReq, kbRealDes, kbEMSReq, kbEMSLim, kbXMSReq, kbXMSLim;
            private RadioButton rbText, rbLow, rbHigh;

            private GroupBox grpDisplay;
            private RadioButton rbFull, rbWindowed;

            private GroupBox grpExecution;
            private RadioButton rbBackground, rbExclusive;

            private GroupBox grpWindow;
            private CheckBox chkClose;

        // Etiquetas "Required" adicionales para EMS y XMS
        private Label lblEMSReq;
        private Label lblXMSReq;
        private Label lblRealReq;
        private Label lblRealDes;
        private GroupBox grpVideoType;
    }

}