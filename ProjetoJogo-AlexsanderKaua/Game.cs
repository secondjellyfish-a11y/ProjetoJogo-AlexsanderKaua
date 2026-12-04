namespace ProjetoJogo_AlexsanderKaua
{
    public partial class Game : Form
    {
        private Player jogador = new Player(); //Instanciar um novo Player em uma propriedade
        private List<Enemy> enemyList = new List<Enemy>(); //Lista de inimigos ativos
        private Random random = new Random(); //Gerador de RNG

        private int contadorSpawn = 0; //Número de ticks desde o último spawn de inimigo
        private int contadorSpawnTimeMax = 40; //Intervalo até criar um novo inimigo (em ticks do Timer, 32ms cada tick, então 40 ticks = 1.25 segundos)

        public int GameBoxWidth = 0;
        public int GameBoxHeight = 0;

        private int WaveCounter = 0; //Contador de waves (ondas) do jogo, aumenta a cada wave, para aumentar a dificuldade do jogo progressivamente.
        private int InimigosCriados = 0; //Número de inimigos criados, reseta a cada wave, para aumentar a dificuldade do jogo a cada wave.
        private int InimigosMortos = 0; //Número total de inimigos mortos.

        public int MelhorPontos { get; set; } = 0; //Propriedade para armazenar os pontos máximos obtidos pelo jogador durante qualquer jogo. Inicializado com 0.

        //Canvas do Form (para desenhar objetos)
        public CanvasPanel Canvas { get; }

        //Timer do Form, que executa eventos a cada tick (32ms, aproximadamente 30 FPS)
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        public Game()
        {
            InitializeComponent();

            //Fundo de Jogo
            this.BackgroundImage = Image.FromFile(GameObject.GameObjectUtils.FindImageFile("gameBackground.png", "assets-raw/ui/"));

            //Propriedades de Tela
            GameBoxWidth = this.Width;
            GameBoxHeight = this.Height;

            // **Configurar o Canvas de Desenho**
            //O Canvas é o painel que desenha os objetos do jogo.
            Canvas = new CanvasPanel(this.BackgroundImage, false); //Mandar a foto de fundo para o Canvas, para que ele desenhe a imagem de fundo do jogo. Também, não usar AutoSize, para que possamos controlar o tamanho do Canvas manualmente.
            Canvas.Width = this.Width; //Definir a largura do Canvas para a largura do Form
            Canvas.Height = this.Height - topMenuBar.Height; //Reduzir a altura do Canvas para não sobrepor o menu superior
            Canvas.Top += topMenuBar.Height; //Posicionar o Canvas abaixo do menu superior
            //Adicionar o jogador no Canvas
            Canvas.AddGameObject(jogador);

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

            foreach (Control c in this.Controls)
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

            if (jogador.DisparoCooldownAtual > 0)
                jogador.DisparoCooldownAtual--; //Decrementa o cooldown do disparo do jogador a cada tick do Timer

            //Criar novos inimigos
            //Esperar um intervalo de tempo (contadorSpawn) até criar um inimigo
            //Gera um novo inimigo a cada 50 ticks
            contadorSpawn++; //Incrementar a variável do tempo
            if (contadorSpawn >= contadorSpawnTimeMax)
            {
                if (enemyList.Count < 15)
                {
                    //Quando passar o tempo, criar o inimigo, com o máximo de 15 na tela
                    CriarInimigo();
                    InimigosCriados++; //Incrementar o contador de inimigos criados
                }
                contadorSpawn = 0;
                if (InimigosCriados > 15)
                {
                    WaveCounter++; //Termina a wave, incrementando o contador
                    contadorSpawnTimeMax -= 10; //Diminuir o tempo de spawn para aumentar a dificuldade
                    jogador.DisparoCooldown -= 1; //Diminuir o cooldown do disparo do jogador para diminuir a dificuldade um pouco
                    InimigosCriados = 0; //Resetar o contador de inimigos criados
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
                    if (disparo.Hitbox.IntersectsWith(inimigo.Hitbox))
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
                    //Adicionar ao contador
                    InimigosMortos++;
                    //Remover o inimigo do jogo 
                    RemoverInimigo(inimigo);
                    continue;
                }
                //Colisão inimigo x zona de morte (na esquerda da tela)
                if (inimigo.Hitbox.IntersectsWith(deathZone.Bounds))
                {
                    //O jogador toma dano (perde vida)
                    jogador.Vida--;
                    RemoverInimigo(inimigo);

                    if (jogador.Vida <= 0)
                    {
                        TerminarJogo(); //Chama o método de terminar o jogo, que fecha o form e abre o form de Game Over
                    }
                }

            }

            //Atualizar contadores
            lbPontos.Text = String.Format("Pontos: {0}", jogador.Pontos);
            
            lbOnda.Text = String.Format("Onda: {0}", WaveCounter);

            //Atualizar a barra de vida do jogador
            Image lifeShow = jogador.Vida switch
            {
                //Atribuir a imagem da barra de vida de acordo com a vida atual do jogador
                5 => Image.FromFile(GameObject.GameObjectUtils.FindImageFile("life-bar5.png", "assets-raw/ui/")),
                4 => Image.FromFile(GameObject.GameObjectUtils.FindImageFile("life-bar4.png", "assets-raw/ui/")),
                3 => Image.FromFile(GameObject.GameObjectUtils.FindImageFile("life-bar3.png", "assets-raw/ui/")),
                2 => Image.FromFile(GameObject.GameObjectUtils.FindImageFile("life-bar2.png", "assets-raw/ui/")),
                1 => Image.FromFile(GameObject.GameObjectUtils.FindImageFile("life-bar1.png", "assets-raw/ui/")),
                _ => Image.FromFile(GameObject.GameObjectUtils.FindImageFile("life-bar0.png", "assets-raw/ui/")),
            };
            lifeBar.Image = lifeShow;
        }
        private void Timer_Tick_RedrawGraphics(object sender, EventArgs e)
        {
            //***Redesenhar Objetos***
            //A cada tick, redesenhamos os objetos.

            Canvas.RedesenharObjetos();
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

        private void TerminarJogo()
        {
            //Salvar pontuação máxima do jogador, se for maior que a pontuação máxima atual
            if (jogador.Pontos > MelhorPontos)
            {
                MelhorPontos = jogador.Pontos;
                HighScoreStore.Save(MelhorPontos);
            }
            //Parar o Timer
            gameTimer.Stop();
            //Liberar os objetos usados no Form, já que não estamos usando ele.
            foreach (var objeto in Canvas.ObjectList) objeto.Dispose();
            Canvas.ObjectList.Clear();
            //Criar uma nova instância da classe GameOver e mudar ela para o novo form ativo.
            FormGameOver gameOverForm = new FormGameOver(jogador.Pontos, InimigosMortos, WaveCounter);
            gameOverForm.Show();
            this.Close(); //Fechar o form do jogo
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
                    if (jogador.PodeAtirar)
                    {
                        Bullet disparo = jogador.Atirar();
                        Canvas.ObjectList.Add(disparo);
                        disparo.BringToFront(); // Garante que a bala fique na frente de outros elementos

                        //Inicia o cooldown do disparo, para que o jogador não possa atirar novamente até o cooldown acabar
                        jogador.DisparoCooldownAtual = jogador.DisparoCooldown;
                    }



                }
            }
        }

        private void CriarInimigo()
        {
            int x = ClientSize.Width;
            int y = random.Next(0, ClientSize.Height - Canvas.CanvasHeight);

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
