namespace RevisaoSaep
{
    partial class F_Principal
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnMovMateriais = new System.Windows.Forms.Button();
            this.btnCadMateriais = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblNome = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlCentral = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.btnMovMateriais);
            this.panel1.Controls.Add(this.btnCadMateriais);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.lblNome);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(185, 538);
            this.panel1.TabIndex = 0;
            // 
            // btnMovMateriais
            // 
            this.btnMovMateriais.Location = new System.Drawing.Point(8, 143);
            this.btnMovMateriais.Name = "btnMovMateriais";
            this.btnMovMateriais.Size = new System.Drawing.Size(169, 37);
            this.btnMovMateriais.TabIndex = 6;
            this.btnMovMateriais.Text = "Controle de movimentações";
            this.btnMovMateriais.UseVisualStyleBackColor = true;
            this.btnMovMateriais.Click += new System.EventHandler(this.btnMovMateriais_Click);
            // 
            // btnCadMateriais
            // 
            this.btnCadMateriais.Location = new System.Drawing.Point(8, 100);
            this.btnCadMateriais.Name = "btnCadMateriais";
            this.btnCadMateriais.Size = new System.Drawing.Size(169, 37);
            this.btnCadMateriais.TabIndex = 5;
            this.btnCadMateriais.Text = "Cadastro de materiais";
            this.btnCadMateriais.UseVisualStyleBackColor = true;
            this.btnCadMateriais.Click += new System.EventHandler(this.btnCadMateriais_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Location = new System.Drawing.Point(33, 395);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(105, 23);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(92, 377);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(38, 15);
            this.lblNome.TabIndex = 3;
            this.lblNome.Text = "nome";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 377);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuario:";
            // 
            // pnlCentral
            // 
            this.pnlCentral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCentral.Location = new System.Drawing.Point(185, 0);
            this.pnlCentral.Name = "pnlCentral";
            this.pnlCentral.Size = new System.Drawing.Size(782, 538);
            this.pnlCentral.TabIndex = 1;
            // 
            // F_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 538);
            this.Controls.Add(this.pnlCentral);
            this.Controls.Add(this.panel1);
            this.Name = "F_Principal";
            this.Text = "F_Principal";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Button btnMovMateriais;
        private Button btnCadMateriais;
        private Button btnLogout;
        private Label lblNome;
        private Label label1;
        private Panel pnlCentral;
    }
}