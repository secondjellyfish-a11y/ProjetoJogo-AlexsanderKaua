namespace ProjetoJogo_AlexsanderKaua
{

    public class EnemyQuick : Enemy
    {
        private Random _random = new Random();
        private int direcaoVertical = 1;
        private int direcaoHorizontal = 2;


        public EnemyQuick(int x, int y) : base(x, y, "enemy-spider.png", 70, 72)
        {
            Velocidade = 12;
            Vida = 4;

            //Mudar Hitbox já que o inimigo é mais rápido e menor
             HitboxWidth = 60;
       HitboxHeight = 50;

            //Gerar direção aleatória inicial
            if (_random.Next(0, 2) == 0) direcaoVertical = -1; else direcaoVertical = 1;
        }

        public override void Mover()
        {
            base.Mover();

            SpriteY += direcaoVertical * 3;
            if (SpriteY <= 0 || SpriteY + pixelHeight >= Canvas!.ClientSize.Height)
            {
                direcaoVertical *= -1;
            }
        }
    }
}
