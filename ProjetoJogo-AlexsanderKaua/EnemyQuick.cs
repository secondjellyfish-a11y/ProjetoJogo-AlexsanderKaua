namespace ProjetoJogo_AlexsanderKaua
{

    public class EnemyQuick : Enemy
    {
        private Random _random = new Random();
        private int direcaoVertical = 1;
        private int direcaoHorizontal = 2;

        public EnemyQuick(int x, int y) : base(x, y, "enemy-spider.png")
        {
            Velocidade = 16;
            Vida = 4;
            //Tamanho do controle
            Size = new Size(70, 72);
            //Tamanho da imagem (em pixels)
            pixelWidth = 70;
            pixelHeight = 72;

            //Gerar direção aleatória inicial
            if (_random.Next(0, 2) == 0) direcaoVertical = -1; else direcaoVertical = 1;
        }

        public override void Mover()
        {
            base.Mover();

            Top += direcaoVertical * 3;
            if (Top <= 0 || Top + Height >= Parent.ClientSize.Height)
            {
                direcaoVertical *= -1;
            }
        }
    }
}
