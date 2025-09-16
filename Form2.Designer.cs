namespace Telas
{
    partial class Form2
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
            chkCorrer = new CheckBox();
            chkNadar = new CheckBox();
            chkPedalar = new CheckBox();
            button1 = new Button();
            lblEscolha = new Label();
            lblResultaddo = new Label();
            label1 = new Label();
            lblLogon = new Label();
            panel1 = new Panel();
            btnSobre = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // chkCorrer
            // 
            chkCorrer.AutoSize = true;
            chkCorrer.Location = new Point(77, 171);
            chkCorrer.Name = "chkCorrer";
            chkCorrer.Size = new Size(59, 19);
            chkCorrer.TabIndex = 0;
            chkCorrer.Text = "Correr";
            chkCorrer.UseVisualStyleBackColor = true;
            // 
            // chkNadar
            // 
            chkNadar.AutoSize = true;
            chkNadar.Location = new Point(77, 226);
            chkNadar.Name = "chkNadar";
            chkNadar.Size = new Size(58, 19);
            chkNadar.TabIndex = 0;
            chkNadar.Text = "Nadar";
            chkNadar.UseVisualStyleBackColor = true;
            // 
            // chkPedalar
            // 
            chkPedalar.AutoSize = true;
            chkPedalar.Location = new Point(77, 281);
            chkPedalar.Name = "chkPedalar";
            chkPedalar.Size = new Size(65, 19);
            chkPedalar.TabIndex = 0;
            chkPedalar.Text = "Pedalar";
            chkPedalar.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(178, 226);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblEscolha
            // 
            lblEscolha.AutoSize = true;
            lblEscolha.Location = new Point(77, 332);
            lblEscolha.Name = "lblEscolha";
            lblEscolha.Size = new Size(50, 15);
            lblEscolha.TabIndex = 2;
            lblEscolha.Text = "Escolha:";
            // 
            // lblResultaddo
            // 
            lblResultaddo.AutoSize = true;
            lblResultaddo.Location = new Point(145, 332);
            lblResultaddo.Name = "lblResultaddo";
            lblResultaddo.Size = new Size(38, 15);
            lblResultaddo.TabIndex = 2;
            lblResultaddo.Text = "label1";
            lblResultaddo.Click += lblResultaddo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 22);
            label1.Name = "label1";
            label1.Size = new Size(79, 37);
            label1.TabIndex = 3;
            label1.Text = "DELL";
            // 
            // lblLogon
            // 
            lblLogon.AutoSize = true;
            lblLogon.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogon.Location = new Point(12, 73);
            lblLogon.Name = "lblLogon";
            lblLogon.Size = new Size(45, 17);
            lblLogon.TabIndex = 2;
            lblLogon.Text = "label1";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(btnSobre);
            panel1.Controls.Add(lblLogon);
            panel1.Location = new Point(0, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(739, 100);
            panel1.TabIndex = 4;
            // 
            // btnSobre
            // 
            btnSobre.BackColor = Color.IndianRed;
            btnSobre.Location = new Point(651, 71);
            btnSobre.Name = "btnSobre";
            btnSobre.Size = new Size(75, 23);
            btnSobre.TabIndex = 5;
            btnSobre.Text = "Sobre";
            btnSobre.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 537);
            Controls.Add(label1);
            Controls.Add(lblResultaddo);
            Controls.Add(lblEscolha);
            Controls.Add(button1);
            Controls.Add(chkPedalar);
            Controls.Add(chkNadar);
            Controls.Add(chkCorrer);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCorrer;
        private CheckBox chkNadar;
        private CheckBox chkPedalar;
        private Button button1;
        private Label lblEscolha;
        private Label lblResultaddo;
        private Label label1;
        private Label lblLogon;
        private Panel panel1;
        private Button btnSobre;
    }
}