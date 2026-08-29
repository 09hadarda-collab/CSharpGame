namespace TheFinalProjectHadarDaniel
{
    partial class GameOverForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblWellDone = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblWellDone
            // 
            this.lblWellDone.AutoSize = true;
            this.lblWellDone.BackColor = System.Drawing.Color.Transparent;
            this.lblWellDone.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWellDone.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblWellDone.Location = new System.Drawing.Point(510, 270);
            this.lblWellDone.Name = "lblWellDone";
            this.lblWellDone.Size = new System.Drawing.Size(202, 40);
            this.lblWellDone.TabIndex = 0;
            this.lblWellDone.Text = "lblWellDone";
            this.lblWellDone.Click += new System.EventHandler(this.lblWellDone_Click);
            // 
            // GameOverForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::TheFinalProjectHadarDaniel.Properties.Resources.GameOverWellDone;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblWellDone);
            this.Name = "GameOverForm";
            this.Text = "GameOverForm";
            this.Load += new System.EventHandler(this.GameOverForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWellDone;
    }
}