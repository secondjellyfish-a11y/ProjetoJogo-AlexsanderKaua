namespace ProjetoJogo_AlexsanderKaua
{
    //(comentado por Alexsander)

    /// <summary>
    /// Classe Enemy, que representa um inimigo no jogo. Herda de GameObject e possui propriedades e métodos específicos para o comportamento do inimigo.
    /// </summary>
    public class Enemy : GameObject
    {
        /// <summary>
        /// Velocidade de movimento do inimigo. Determina a rapidez com que o inimigo se move para a esquerda na tela.
        /// </summary>
        public int Velocidade { get; set; } = 8;
        /// <summary>
        /// Vida do inimigo. Representa a quantidade de dano que o inimigo pode receber antes de ser considerado morto. Inicialmente definido como 3.
        /// </summary>
        public int Vida { get; set; } = 3;


        // Tamanho da hitbox do inimigo. Determina a área de colisão do inimigo na tela.
        public const int hitBoxWidth = 60;
        public const int hitBoxHeight = 100;


        // Tamanho da imagem do inimigo (separado da hitbox).
        protected const int setPixelWidth = 64;
        protected const int setPixelHeight = 112;

        //Construtor base
        public Enemy(int x, int y) : base("enemy.png", hitBoxWidth, hitBoxHeight, "assets-raw/sprites/", false, setPixelWidth, setPixelHeight)
        {
            //Mudar a posição do Enemy com os parâmetros de posição
            SpriteX = x;
            SpriteY = y;

            DebugIgnoreDrawLog = false;
        }
        //Construtor com mudança de frame inicial e tamanho de pixel personalizado
        public Enemy(int x, int y, string startingFrame, int pixelWidth = setPixelWidth, int pixelHeight = setPixelHeight) : base(startingFrame, hitBoxWidth, hitBoxHeight, "assets-raw/sprites/", false, pixelWidth, pixelHeight)
        {
            //Mudar a posição do Enemy com os parâmetros de posição
            SpriteX = x;
            SpriteY = y;

            DebugIgnoreDrawLog = false;
        }

        /// <summary>
        /// Método genérico que roda a cada tick do Timer do inimigo, para atualizar a animação do inimigo. É virtual para permitir que classes derivadas sobrescrevam esse comportamento.
        /// </summary>
        public virtual void Mover()
        {
            SpriteX -= Velocidade;
        }
        /// <summary>
        /// Método que aplica dano ao inimigo, reduzindo sua vida. Se a vida do inimigo chegar a zero ou menos, ele é considerado morto.
        /// </summary>
        /// <param name="dano">Opcional. Será o dano tomado pelo inimigo. Padrão é 1.</param>
        public void ReceberDano(int dano = 1)
        {
            Vida -= dano;
        }
        /// <summary>
        /// Verifica se o inimigo está morto, ou seja, se sua vida é menor ou igual a zero.
        /// </summary>
        /// <returns>true se o inimigo está morto ou false se não.</returns>
        public bool EstaMorto()
        {
            return Vida <= 0;
        }
        /// <summary>
        /// Verifica se o inimigo saiu da tela pelo lado esquerdo.
        /// </summary>
        /// <returns>true se o inimigo saiu da tela ou false se não.</returns>
        public bool SaiuDaTela()
        {
            return SpriteX + Width < 0;
        }
    }
}
