namespace ProjetoJogo_AlexsanderKaua
{
    public class Bullet : GameObject
    {
        public int Velocidade { get; set; } = 10;

        public const int hitboxWidth = 10;
        public const int hitboxHeight = 10;

        //Tamanho da imagem (separado da hitbox)
        public const int setPixelWidth = 100;
        public const int setPixelHeight = 100;

        public Bullet(int x, int y) : base(hitboxWidth, hitboxHeight, "assets-raw/sprites/", ["bananaPurple_0.png"], ["bananaPurple_0.png"], true,setPixelWidth,setPixelHeight) 
        {
            Left = x;
            Top = y;
            CurrentFrame = "bananaPurple_0.png";
        }
        public Bullet(float x, float y) : base(hitboxWidth, hitboxHeight, "assets-raw/sprites/", ["bananaPurple_0.png"], ["bananaPurple_0.png"], true, setPixelWidth, setPixelHeight) {
            Left = (int)x;
            Top = (int)y;
          
            CurrentFrame = "bananaPurple_0.png";
        } 

        public void Mover()
        {
            //Move sempre para a direita, aumentando a posição horizontal (Left) da bala
            Left += Velocidade;
        }
        public bool SaiuDaTela(int larguraTela)
        {
            //Retorna um booleano indicando se a bala saiu da tela (true) ou não (false)
            return Left + Width > larguraTela;
        }


    }
}
