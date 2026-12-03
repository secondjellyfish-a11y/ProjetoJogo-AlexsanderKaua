namespace ProjetoJogo_AlexsanderKaua
{
    public partial class Game : Form
    {
        private Player jogador = new Player(); //Instanciar um novo Player em uma propriedade
        private List<Enemy> enemyList = new List<Enemy>();
        private Random random = new Random();
        private int contadorSpawn = 0;
        private int contadorSpawnMax = 50;

        public int GameBoxWidth = 0;
        public int GameBoxHeight = 0;

        private int WaveCounter = 0;
        private int InimigosCriados = 0;

        //Canvas do Form (para desenhar objetos)
        public CanvasPanel Canvas { get; }

        //Mantém o Timer do outro Form
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        public Game()
        {
            InitializeComponent();

            //Fundo de Jogo
            this.BackgroundImage = Image.FromFile(GameObject.GameObjectUtils.FindImageFile("gameBackground.png", "assets-raw/ui/"));

            //Propriedades de Tela
            GameBoxWidth = this.Width;
            GameBoxHeight = this.Height;

            this.DoubleBuffered = true; //Ativa o Double Buffer para o Form, evitando que os elementos "piscem" na tela

            // **Configurar o Canvas de Desenho**
            Canvas = new CanvasPanel(this.BackgroundImage);
            //Adicionar o jogador no Canvas
            Canvas.ObjectList.Add(jogador);
            this.BackgroundImage = null; //Evita o form de pintar a imagem de fundo desnecessariamente

            //Adicionar o Canvas aos Controles do FORM, o Canvas aparece atrás.
            Controls.Add(Canvas);

            gameTimer.Interval = 32; // Repita a ação a cada 'n' milissegundos, nesse caso 32, que equivale à mais ou menos 30 FPS
            gameTimer.Tick += Timer_Tick; //Atribua o método repeatTimer_Tick ao Timer
            gameTimer.Tick += Timer_Tick_RedrawGraphics; //Atribuir o método de redesenhar objetos ao Timer.


            //Iniciar o Timer (começa a contar o tempo e executar os eventos a cada tick)
            gameTimer.Start();

            //Posicionar a zona de morte
            deathZone.Top = 0;
            deathZone.Size = new Size(40, GameBoxHeight);
            deathZone.Visible = false;
            deathZone.BackColor = Color.DarkRed;
           

            this.Controls.Add(deathZone);
            
            foreach(Control c in this.Controls)
            {
                c.BringToFront();
            }
            topMenuBar.BringToFront();

            IniciarJogo();
        }

        private Panel deathZone = new Panel(); //Zona de morte, inimigos que passam fazem o jogador tomar dano

        //Evento Global do Timer
        public void Timer_Tick(object sender, EventArgs e)
        {

            LimparProjeteis(); //Limpa as balas do jogador que saíram da tela


            //Criar novos inimigos
            //Esperar um intervalo de tempo (contadorSpawn) até criar um inimigo
            //Gera um novo inimigo a cada 50 ticks
            contadorSpawn++; //Incrementar a variável do tempo
            if (contadorSpawn >= contadorSpawnMax)
            {
                //Quando passar o tempo, criar o inimigo
                CriarInimigo();
                contadorSpawn = 0;

                if(InimigosCriados > 30)
                {
                    WaveCounter++; //Termina a wave, incrementando o contador
                    contadorSpawnMax -= 5;
                }
            }
            //Movimentação e Colisões do Inimigo
            for (int i = enemyList.Count - 1; i >= 0; i--)
            {
                Enemy inimigo = enemyList[i];
                inimigo.Mover();

                //Verificar se saiu da tela
                if (inimigo.SaiuDaTela())
                {
                    RemoverInimigo(inimigo);
                    continue; //Continue por algum motivo até 
                }
                //Colisão disparo x inimigo
                for (int j = jogador.Balas.Count - 1; j >= 0; j--)
                {
                    //Faz o inimigo tomar dano
                    Bullet disparo = jogador.Balas[j];
                    //Se disparo intersecta com inimigo...
                    if (disparo.Bounds.IntersectsWith(inimigo.Bounds))
                    {
                        inimigo.ReceberDano();
                        RemoverBala(disparo);

                        
                        break;
                    }
                }
                //Verificar se inimigo morreu
                if (inimigo.EstaMorto())
                {
                    //Adicionar pontos por morte de inimigo (coitado)
                    //Checar se inimigo for EnemyQuick
                    if (inimigo is EnemyQuick enemy)
                    {
                        jogador.Pontos += 2; //Adicionar dois pontos ao jogador
                    }
                    else
                    {
                        jogador.Pontos += 1; //Adicionar um ponto ao jogador
                    }

                    //Remover o inimigo do jogo
                    RemoverInimigo(inimigo);
                    continue;
                }
                //Colisão inimigo x zona de morte (na esquerda da tela)
                if (inimigo.Bounds.IntersectsWith(deathZone.Bounds))
                {
                    //O jogador toma dano (perde vida)
                    jogador.Vida--;
                    RemoverInimigo(inimigo);

                    if (jogador.Vida <= 0)
                    {
                        this.BackColor = Color.DarkRed; //Red de SANGUEEEEEEEEEEEEE
                        gameTimer.Stop();
                        MessageBox.Show("GAME OVER (tradução: você perdeu)");
                    }
                }

            }

            //Atualizar contadores
            lbPontos.Text = String.Format("Pontos: {0}", jogador.Pontos);
            lbVida.Text = String.Format("Vida: {0}", jogador.Vida);
            lbOnda.Text = String.Format("Onda: {0}", WaveCounter);
            
        }
        private void Timer_Tick_RedrawGraphics(object sender, EventArgs e) {
            //***Redesenhar Objetos***
            //A cada tick, redesenhamos os objetos.

            Rectangle aRedesenhar = Rectangle.Empty;

            foreach (var objeto in Canvas.ObjectList)
            {
                foreach (var area in objeto.PreviousBounds)
                    aRedesenhar = Rectangle.Union(aRedesenhar, area);

                objeto.PreviousBounds.Clear();

                aRedesenhar = Rectangle.Union(aRedesenhar, objeto.Bounds);
            }

            if (!aRedesenhar.IsEmpty)
                Canvas.Invalidate(aRedesenhar);
        }
        public void LimparProjeteis()
        {
            // Remove as balas que saíram da tela do formulário
            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet bala = jogador.Balas[i];
                //Atualizar posição da bala
                bala.Mover();
                //Checar se a bala saiu da tela
                if (bala.SaiuDaTela(ClientSize.Width))
                {
                    //Chama o método de remover a bala da memória interna do jogo
                    RemoverBala(bala);

                }
            }
        }
        private void IniciarJogo()
        {

            //Definir uma posição para o jogador.
            jogador.Location = new Point(50, 340);

            //Não precisamos adicionar o Player no formulário, já que fizemos isso ao adicionar aos controles do Canvas;

            //Ativa a verificação de teclas pressionadas
            KeyPreview = true;
            //Quando a tecla for pressionada, executa o método Game_KeyDown
            KeyDown += Game_KeyDown;
        }

        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            //Executa o método mover passando a chave (tecla) pressionada
            jogador.Mover(e.KeyCode, ClientSize.Width, ClientSize.Height);

            if (e.KeyCode == Keys.Space)
            {
                //Colocar um limite de balas do jogador na tela, para não sobrecarregar o jogo
                if (jogador.Balas.Count < 50)
                {
                    Bullet disparo = jogador.Atirar();
                    Canvas.ObjectList.Add(disparo);
                    disparo.BringToFront(); // Garante que a bala fique na frente de outros elementos
                }
            }
        }

        private void CriarInimigo()
        {
            int x = ClientSize.Width;
            int y = random.Next(0, ClientSize.Height - 100);

            Enemy inimigo;
            if (random.Next(0, 100) < 30)
            {
                inimigo = new EnemyQuick(x, y);
            }
            else
            {
                inimigo = new Enemy(x, y);
            }

            enemyList.Add(inimigo); //Adiciona o inimigo em EnemyList
            Canvas.AddGameObject(inimigo); //Adiciona o inimigo a Controles

            InimigosCriados++;
        }

        private void RemoverInimigo(Enemy inimigo)
        {
            //Remover o inimigo da memória do jogo (coitado)
            Canvas.RemoveGameObject(inimigo);
            enemyList.Remove(inimigo);

            //O .Dispose() é feito pelo Canvas.
        }

        private void RemoverBala(Bullet bala)
        {
            //Remover a bala da memória do jogo 
            Canvas.RemoveGameObject(bala);
            jogador.Balas.Remove(bala);

            //O .Dispose() é feito pelo Canvas.
        }


        private void Game_Load(object sender, EventArgs e)
        {

        }
    }
}
