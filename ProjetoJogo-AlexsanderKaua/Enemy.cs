namespace ProjetoJogo_AlexsanderKaua
{
    public class Enemy : GameObject
    {
        public int Velocidade { get; set; } = 8;
        public int Vida { get; set; } = 3;

        //Tamanho da hitbox
        public const int hitBoxWidth = 30;
        public const int hitBoxHeight = 30;

        //Tamanho da imagem (separado da hitbox)
        public const int setPixelWidth = 64;
        public const int setPixelHeight = 112;

        public Enemy(int x, int y, string currentFrame = "enemy.png", int pixelWidth = 0, int pixelHeight = 0) : base(currentFrame,hitBoxWidth,hitBoxHeight,"assets-raw/sprites/",false,setPixelWidth,setPixelHeight)
        {
            //Mudar a posição do Enemy com os parâmetros de posição
            Left = x;
            Top = y;
        }



        public virtual void Mover()
        {
            Left -= Velocidade;
        }

        public void ReceberDano(int dano = 1)
        {
            Vida -= dano;
        }
        public bool EstaMorto()
        {
            return Vida <= 0;
        }
        public bool SaiuDaTela()
        {
            return Left + Width < 0;
        }
    }
}
