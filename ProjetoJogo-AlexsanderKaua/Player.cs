namespace ProjetoJogo_AlexsanderKaua
{
    //Classe Player (comentado por Alexsander)
    public class Player : GameObject
    {
        public List<Bullet> Balas = new List<Bullet>(); //Lista de balas disparadas pelo jogador

        public int Velocidade { get; set; } = 30; //Propriedade para a velocidade de movimento do jogador (com a entrada do jogador)
        public int Vida { get; set; } = 5; //Propriedade para a vida do jogador (inicialmente 5)

        public int Pontos { get; set; } = 0; //Propriedade para a pontuação do jogador (inicialmente 0)

        public int DisparoCooldown { get; set; } = 10; //Tempo de recarga do disparo em ticks de Timer (50 ticks = 1,6 segundos, considerando 30 FPS)
        public bool PodeAtirar => DisparoCooldownAtual <= 0; //Propriedade que verifica se o jogador pode atirar (se o cooldown atual é menor ou igual a 0)
        public int DisparoCooldownAtual { get; set; } = 0; //Tempo de recarga atual do disparo em milissegundos

        //Tamanho em pixels do jogador. Essencialmente o tamanho da imagem do jogador.
        public const int _pixel_Width = 150;
        public const int _pixel_Height = 200;


        //Construtor da classe Player, que herda da classe GameObject. Define a posição inicial, tamanho, caminho da imagem e outras propriedades do jogador.
        public Player() : base(100, 100, "assets-raw/sprites/", ["player.png"], ["player.png"], true, _pixel_Width, _pixel_Height) //Passamos todos esses parâmetros para o construtor da classe base GameObject.
        {
            CurrentFrame = "player.png";
        }

        /*Método de Movimento (Teclas WASD fazem o personagem mover na tela)
         Se o jogador passar da borda, ele aparecerá na borda oposta (pense por exemplo, no jogo Pac-Man.)
        pixel_Width (a escala do personagem) é necessário aqui para posicionar corretamente o personagem na tela em proporção à borda do programa após a reposição.
         */
        public void Mover(Keys tecla, int larguraTela, int alturaTela)
        {
            /*   *Movimentação Vertical*   */
            //Movimentação para cima
            if (tecla == Keys.W || tecla == Keys.Up)
            {
                //Top = Top - Velocidade;
                SpriteY -= Velocidade;
                //Verifica se saiu pela parte de cima da tela
                if (SpriteY + pixelHeight < 0 + _pixel_Height)
                {
                    SpriteY = alturaTela - pixelHeight; //Posição aparece embaixo da tela
                }
            }
            //Movimentação para baixo
            else if (tecla == Keys.S || tecla == Keys.Down)
            {
                SpriteY += Velocidade;
                //Verifica se saiu pela parte de baixo da tela
                if (SpriteY + pixelHeight > alturaTela)
                {
                    SpriteY = SpriteY - alturaTela + pixelHeight; //Posição aparece no topo da tela
                }
            }
            /*   *Movimentação Horizontal*   */
            //Removido o código de movimentação horizontal para evitar o jogador de se mover para a esquerda ou direita da tela.
            //Movimentação para a esquerda
            /*
             * else if (tecla == Keys.A || tecla == Keys.Left)
            {
                SpriteX -= Velocidade;
                //Verifica se saiu pela parte da esquerda da tela 
                if (SpriteX + pixelWidth <= 0 + _pixel_Width)
                {
                    SpriteX = larguraTela - pixelWidth; //Posição aparece na direita da tela
                }
            }
            //Movimentação para a direita
            * else if (tecla == Keys.D || tecla == Keys.Right)
            {
                SpriteX += Velocidade;
                //Verifica se saiu pela parte da direita da tela
                if (SpriteX + pixelWidth > larguraTela)
                {
                    SpriteX -= larguraTela - _pixel_Width; //Posição aparece na esquerda da tela 
                }
            }
            */
        }

        /// <summary>
        /// Método de atirar. Retorna uma bala criada na posição do jogador ajustada para o topo central do jogador.
        /// </summary>
        /// <returns>Objeto da classe Bullet.</returns>
        public Bullet Atirar()
        {

            // Cria uma nova bala na posição do jogador ajustada
            Bullet bala = new Bullet(
            SpriteX + (Width / 2),
            SpriteY + 15
            );
            Balas.Add(bala);
            return bala;
        }
    }
}
