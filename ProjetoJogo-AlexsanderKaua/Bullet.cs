namespace ProjetoJogo_AlexsanderKaua
{
    public class Bullet : GameObject
    {
        public int Velocidade { get; set; } = 10;

        public const int hitboxWidth = 40;
        public const int hitboxHeight = 40;

        //Tamanho da imagem (separado da hitbox)
        public const int setPixelWidth = 100;
        public const int setPixelHeight = 100;

        public Bullet(int x, int y) : base(hitboxWidth, hitboxHeight, "assets-raw/sprites/", ["bananaPurple_0.png"], null, true, setPixelWidth, setPixelHeight)
        {
            SpriteX = x;
            SpriteY = y;
            CurrentFrame = "bananaPurple_0.png";

            //*Configurar a animação da bala
            this.AnimationFrames = BulletResources.AnimationFrames; //Mudar os frames de animação da bala para os endereços de frames em string carregados nos recursos

            AddObjectEvent(BulletResources.BulletResourceTimer, Timer_Tick, BulletResources.TimerInterval); //Adiciona o evento de animação da bala
        }

        //Sobrescrever o método TurnFrameForward para que a bala procure nos recursos, ao envés de carregar a imagem diretamente. Isso salva FPS.
        //Método de animação do objeto do jogo, que muda o frame atual para o próximo frame em AnimationFrames (frames usados no momento para animação)
        protected override void TurnFrameForward()
        {
            //Método de animação do objeto do jogo, que muda o frame atual para o próximo frame em AnimationFrames
            for (int i = 0; i <= AnimationFrames.Length - 1; i++)
            {
                if (AnimationFrames.Length > 0)
                {
                    //Se o frame atual for o último frame em AnimationFrames, mudar para o primeiro frame em AnimationFrames, senão mudar para o próximo frame em AnimationFrames
                    if (i == AnimationFrames.Length - 1)
                    {
                        //Editar a imagem diretamente do dicionário de imagens carregadas, ao invés de carregar a imagem do arquivo novamente. Isso economiza FPS.
                        this.Image = BulletResources.AnimationImages[AnimationFrames[0]];
                        _currentFrame = AnimationFrames[0]; //Atualizar a propriedade CurrentFrame para o próximo frame
                        break;
                    }
                    else
                    {
                        //Se o frame atual for um frame em AnimationFrames, e não for o último,
                        if (CurrentFrame == AnimationFrames[i])
                        {
                            //Avançar uma casa nos frames de animação
                            this.Image = BulletResources.AnimationImages[AnimationFrames[i + 1]];
                            _currentFrame = AnimationFrames[i + 1]; //Atualizar a propriedade CurrentFrame para o próximo frame
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Método genérico que roda a cada tick do Timer da bala, para atualizar a animação da bala.
        /// </summary>
        private void Timer_Tick()
        {
            //Faz a bala avançar para frente e muda o frame da animação
            TurnFrameForward();
        }

        /// <summary>
        /// Método genérico que move a bala para frente, aumentando a posição horizontal (Left) da bala.
        /// </summary>
        public void Mover()
        {
            //Move sempre para a direita, aumentando a posição horizontal (Left) da bala
            SpriteX += Velocidade;
        }
        /// <summary>
        /// Método genérico que verifica se a bala saiu da tela, retornando um booleano.
        /// </summary>
        /// <param name="larguraTela">Largura da tela</param>
        /// <returns></returns>
        public bool SaiuDaTela(int larguraTela)
        {
            //Retorna um booleano indicando se a bala saiu da tela (true) ou não (false)
            return SpriteX + pixelWidth > larguraTela;
        }

        /// <summary>
        /// Classe estática para carregar os recursos de imagem da bala. Serve para animação.
        /// </summary>
        static class BulletResources
        {
            public static readonly System.Windows.Forms.Timer BulletResourceTimer = new System.Windows.Forms.Timer(); //Timer para animação da bala
            public static readonly int TimerInterval = 64;

            public static readonly string[] AnimationFrames = new string[]
            {
                "bananaPurple_0.png", "bananaPurple_1.png", "bananaPurple_2.png", "bananaPurple_3.png", "bananaPurple_4.png", "bananaPurple_5.png", "bananaPurple_6.png", "bananaPurple_7.png"
            };
            public static readonly Dictionary<string, Image> AnimationImages = new Dictionary<string, Image>();

            static BulletResources()
            {
                //Carregar os recursos de imagem da bala
                AnimationImages = GameObjectUtils.StringArrayToImageResource(AnimationFrames, "assets-raw/sprites/");

                //**DEBUG**
                System.Diagnostics.Debug.WriteLine(String.Format("[{0}]: BulletResources carregou {1} imagens de animação da bala. As entradas são: [{2}]", System.DateTime.Now, AnimationImages.Count, string.Join(", ", AnimationImages.Select(kvp => $"{kvp.Key}:{kvp.Value}"))));

                SetupTimer();
            }

            static void SetupTimer()
            {
                BulletResourceTimer.Interval = TimerInterval; // Repita a ação a cada 'n' milissegundos, nesse caso 32, que equivale à mais ou menos 30 FPS
                BulletResourceTimer.Start(); // Faça o Timer iniciar
            }
        }
    }
}
