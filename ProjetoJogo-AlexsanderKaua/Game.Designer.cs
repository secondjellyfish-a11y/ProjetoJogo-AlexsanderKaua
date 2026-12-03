namespace ProjetoJogo_AlexsanderKaua
{
    partial class Game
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
            topMenuBar = new Panel();
            lbOnda = new Label();
            lbPontos = new Label();
            lbVida = new Label();
            topMenuBar.SuspendLayout();
            SuspendLayout();
            // 
            // topMenuBar
            // 
            topMenuBar.BackColor = Color.Thistle;
            topMenuBar.BorderStyle = BorderStyle.Fixed3D;
            topMenuBar.Controls.Add(lbVida);
            topMenuBar.Controls.Add(lbOnda);
            topMenuBar.Controls.Add(lbPontos);
            topMenuBar.Location = new Point(1, 0);
            topMenuBar.Name = "topMenuBar";
            topMenuBar.Size = new Size(1898, 61);
            topMenuBar.TabIndex = 0;
            // 
            // lbOnda
            // 
            lbOnda.AutoSize = true;
            lbOnda.Font = new Font("Cascadia Mono", 12F);
            lbOnda.ForeColor = SystemColors.ButtonHighlight;
            lbOnda.Location = new Point(360, 18);
            lbOnda.Name = "lbOnda";
            lbOnda.Size = new Size(98, 32);
            lbOnda.TabIndex = 1;
            lbOnda.Text = "Onda: ";
            // 
            // lbPontos
            // 
            lbPontos.AutoSize = true;
            lbPontos.Font = new Font("Cascadia Mono", 12F);
            lbPontos.ForeColor = SystemColors.ButtonHighlight;
            lbPontos.Location = new Point(9, 18);
            lbPontos.Name = "lbPontos";
            lbPontos.Size = new Size(126, 32);
            lbPontos.TabIndex = 0;
            lbPontos.Text = "Pontos: ";
            // 
            // lbVida
            // 
            lbVida.AutoSize = true;
            lbVida.Font = new Font("Cascadia Mono", 12F);
            lbVida.ForeColor = SystemColors.ButtonHighlight;
            lbVida.Location = new Point(1098, 18);
            lbVida.Name = "lbVida";
            lbVida.Size = new Size(98, 32);
            lbVida.TabIndex = 2;
            lbVida.Text = "Vida: ";
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1898, 1024);
            Controls.Add(topMenuBar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Game";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JOGO";
            Load += Game_Load;
            KeyDown += Game_KeyDown;
            topMenuBar.ResumeLayout(false);
            topMenuBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private Panel topMenuBar;
        private Label lbOnda;
        private Label lbPontos;
        private Label lbVida;
    }
}