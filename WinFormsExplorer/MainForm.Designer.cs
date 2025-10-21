using WinFormsExplorer;
using WinFormsExplorer.Properties;

namespace WinFormsExplorer
{
    partial class MainForm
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
            if( disposing && ( components != null ) )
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            explorerControl = new ExplorerUserControl();
            SuspendLayout();
            // 
            // explorerControl
            // 
            explorerControl.CurrentPath = "C:\\Users\\george s. lockwood\\OneDrive\\Desktop\\GSL Apps";
            explorerControl.Dock = DockStyle.Fill;
            explorerControl.Location = new Point(0, 0);
            explorerControl.Margin = new Padding(4, 3, 4, 3);
            explorerControl.Name = "explorerControl";
            explorerControl.Size = new Size(800, 527);
            explorerControl.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 527);
            Controls.Add(explorerControl);
            //Icon = (Icon)resources.GetObject("$this.Icon");
            Icon = WinFormsExplorer.Properties.Resources.explorer;
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        ExplorerUserControl explorerControl;
        #endregion
    }
}
