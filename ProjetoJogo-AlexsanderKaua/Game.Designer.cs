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
            lifeBar = new PictureBox();
            lbOnda = new Label();
            lbPontos = new Label();
            topMenuBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lifeBar).BeginInit();
            SuspendLayout();
            // 
            // topMenuBar
            // 
            topMenuBar.BackColor = Color.CornflowerBlue;
            topMenuBar.BorderStyle = BorderStyle.Fixed3D;
            topMenuBar.Controls.Add(lifeBar);
            topMenuBar.Controls.Add(lbOnda);
            topMenuBar.Controls.Add(lbPontos);
            topMenuBar.Location = new Point(1, 0);
            topMenuBar.Margin = new Padding(2);
            topMenuBar.Name = "topMenuBar";
            topMenuBar.Size = new Size(1330, 38);
            topMenuBar.TabIndex = 0;
            // 
            // lifeBar
            // 
            lifeBar.BackgroundImageLayout = ImageLayout.Stretch;
            lifeBar.Location = new Point(1111, -4);
            lifeBar.Name = "lifeBar";
            lifeBar.Size = new Size(177, 40);
            lifeBar.SizeMode = PictureBoxSizeMode.StretchImage;
            lifeBar.TabIndex = 3;
            lifeBar.TabStop = false;
            // 
            // lbOnda
            // 
            lbOnda.AutoSize = true;
            lbOnda.Font = new Font("Cascadia Mono", 12F);
            lbOnda.ForeColor = SystemColors.ButtonHighlight;
            lbOnda.Location = new Point(252, 11);
            lbOnda.Margin = new Padding(2, 0, 2, 0);
            lbOnda.Name = "lbOnda";
            lbOnda.Size = new Size(64, 21);
            lbOnda.TabIndex = 1;
            lbOnda.Text = "Onda: ";
            // 
            // lbPontos
            // 
            lbPontos.AutoSize = true;
            lbPontos.Font = new Font("Cascadia Mono", 12F);
            lbPontos.ForeColor = SystemColors.ButtonHighlight;
            lbPontos.Location = new Point(6, 11);
            lbPontos.Margin = new Padding(2, 0, 2, 0);
            lbPontos.Name = "lbPontos";
            lbPontos.Size = new Size(82, 21);
            lbPontos.TabIndex = 0;
            lbPontos.Text = "Pontos: ";
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1329, 614);
            Controls.Add(topMenuBar);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "Game";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JOGO";
            Load += Game_Load;
            KeyDown += Game_KeyDown;
            topMenuBar.ResumeLayout(false);
            topMenuBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lifeBar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private Panel topMenuBar;
        private Label lbOnda;
        private Label lbPontos;
        private Label lbVida;
        private PictureBox lifeBar;
    }
}