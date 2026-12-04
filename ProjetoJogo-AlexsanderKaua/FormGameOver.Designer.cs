namespace ProjetoJogo_AlexsanderKaua
{
    partial class FormGameOver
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
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            panel1 = new Panel();
            lbWaves = new Label();
            lbEnemiesKilled = new Label();
            lbPersonalBest = new Label();
            lbPontos = new Label();
            btGoBack = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.LightGray;
            label1.Font = new Font("Consolas", 30F, FontStyle.Bold);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(-1, 42);
            label1.Name = "label1";
            label1.Size = new Size(802, 55);
            label1.TabIndex = 0;
            label1.Text = "Fim de Jogo!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.Snow;
            button1.Font = new Font("Segoe UI", 16F);
            button1.ForeColor = SystemColors.ActiveCaption;
            button1.Location = new Point(44, 170);
            button1.Name = "button1";
            button1.Size = new Size(158, 104);
            button1.TabIndex = 1;
            button1.Text = "Reiniciar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += reiniciarJogo;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.Location = new Point(278, 112);
            label2.Name = "label2";
            label2.Size = new Size(124, 30);
            label2.TabIndex = 2;
            label2.Text = "Pontuação: ";
            // 
            // panel1
            // 
            panel1.Controls.Add(lbWaves);
            panel1.Controls.Add(lbEnemiesKilled);
            panel1.Controls.Add(lbPersonalBest);
            panel1.Controls.Add(lbPontos);
            panel1.Location = new Point(278, 145);
            panel1.Name = "panel1";
            panel1.Size = new Size(480, 293);
            panel1.TabIndex = 3;
            // 
            // lbWaves
            // 
            lbWaves.AutoSize = true;
            lbWaves.BackColor = Color.Indigo;
            lbWaves.Font = new Font("Consolas", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbWaves.ForeColor = Color.LavenderBlush;
            lbWaves.Location = new Point(3, 235);
            lbWaves.Name = "lbWaves";
            lbWaves.Size = new Size(0, 28);
            lbWaves.TabIndex = 6;
            // 
            // lbEnemiesKilled
            // 
            lbEnemiesKilled.AutoSize = true;
            lbEnemiesKilled.BackColor = Color.Indigo;
            lbEnemiesKilled.Font = new Font("Consolas", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbEnemiesKilled.ForeColor = Color.LavenderBlush;
            lbEnemiesKilled.Location = new Point(3, 155);
            lbEnemiesKilled.Name = "lbEnemiesKilled";
            lbEnemiesKilled.Size = new Size(0, 28);
            lbEnemiesKilled.TabIndex = 5;
            // 
            // lbPersonalBest
            // 
            lbPersonalBest.AutoSize = true;
            lbPersonalBest.BackColor = Color.SteelBlue;
            lbPersonalBest.Font = new Font("Consolas", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbPersonalBest.ForeColor = Color.LavenderBlush;
            lbPersonalBest.Location = new Point(3, 92);
            lbPersonalBest.Name = "lbPersonalBest";
            lbPersonalBest.Size = new Size(0, 28);
            lbPersonalBest.TabIndex = 4;
            // 
            // lbPontos
            // 
            lbPontos.AutoSize = true;
            lbPontos.BackColor = Color.Indigo;
            lbPontos.Font = new Font("Consolas", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbPontos.ForeColor = Color.LavenderBlush;
            lbPontos.Location = new Point(3, 25);
            lbPontos.Name = "lbPontos";
            lbPontos.Size = new Size(0, 28);
            lbPontos.TabIndex = 3;
            // 
            // btGoBack
            // 
            btGoBack.BackgroundImageLayout = ImageLayout.Stretch;
            btGoBack.Location = new Point(-1, -1);
            btGoBack.Name = "btGoBack";
            btGoBack.Size = new Size(40, 40);
            btGoBack.TabIndex = 4;
            btGoBack.UseVisualStyleBackColor = true;
            btGoBack.Click += goToTitle;
            btGoBack.MouseEnter += mouseEnterBtGoBack;
            btGoBack.MouseLeave += mouseLeaveBtGoBack;
            // 
            // FormGameOver
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btGoBack);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "FormGameOver";
            Text = "FormGameOver";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label label2;
        private Panel panel1;
        private Label lbPontos;
        private Label lbPersonalBest;
        private Label lbEnemiesKilled;
        private Label lbWaves;
        private Button btGoBack;
    }
}