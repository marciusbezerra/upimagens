namespace UpImagens
{
    partial class upUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbArquivo = new System.Windows.Forms.Label();
            this.lbStatus = new System.Windows.Forms.Label();
            this.pb = new System.Windows.Forms.ProgressBar();
            this.lkReenviar = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // lbArquivo
            // 
            this.lbArquivo.Location = new System.Drawing.Point(4, 5);
            this.lbArquivo.Name = "lbArquivo";
            this.lbArquivo.Size = new System.Drawing.Size(131, 13);
            this.lbArquivo.TabIndex = 0;
            this.lbArquivo.Text = "...";
            // 
            // lbStatus
            // 
            this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus.Location = new System.Drawing.Point(141, 5);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(70, 13);
            this.lbStatus.TabIndex = 1;
            this.lbStatus.Text = "...";
            // 
            // pb
            // 
            this.pb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pb.Location = new System.Drawing.Point(217, 2);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(297, 16);
            this.pb.TabIndex = 2;
            // 
            // lkReenviar
            // 
            this.lkReenviar.AutoSize = true;
            this.lkReenviar.Location = new System.Drawing.Point(446, 3);
            this.lkReenviar.Name = "lkReenviar";
            this.lkReenviar.Size = new System.Drawing.Size(59, 13);
            this.lkReenviar.TabIndex = 3;
            this.lkReenviar.TabStop = true;
            this.lkReenviar.Text = "Reenviar...";
            this.lkReenviar.Visible = false;
            this.lkReenviar.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lkReenviar_LinkClicked);
            // 
            // upUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lkReenviar);
            this.Controls.Add(this.pb);
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this.lbArquivo);
            this.Name = "upUC";
            this.Size = new System.Drawing.Size(517, 18);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbArquivo;
        private System.Windows.Forms.Label lbStatus;
        private System.Windows.Forms.ProgressBar pb;
        private System.Windows.Forms.LinkLabel lkReenviar;
    }
}
