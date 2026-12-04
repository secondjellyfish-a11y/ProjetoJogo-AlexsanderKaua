namespace ProjetoJogo_AlexsanderKaua
{
    public class GameObject : PictureBox
    {
        //Propriedades do objeto do jogo
        public int speedX { get; set; } = 0; //Velocidade de movimento horizontal
        public int speedY { get; set; } = 0; //Velocidade de movimento vertical

        protected List<IDisposable> UsedTickSubscriptions = new(); //Contém os eventos de objetos do jogo que estão sendo usados, para que eles possam ser removidos quando o objeto for destruído.

        //Tamanho customizado de sprite
        public int pixelWidth { get; set; } = -1;
        public int pixelHeight { get; set; } = -1;

        private int _hitboxXWidth;
        private int _hitboxYHeight;
        public int HitboxWidth { get => _hitboxXWidth; set => _hitboxXWidth = value; } //Largura da hitbox do objeto do jogo
        public int HitboxHeight { get => _hitboxYHeight; set => _hitboxYHeight = value; } //Altura da hitbox do objeto do jogo

        //*DEBUG*
        protected bool DebugAlertCreation = true; //Se ativado, alerta no console toda vez que um objeto do jogo é criado, com os valores passados para o construtor.
        protected bool DebugAlertImageChangeAttempts = true; //Se ativado, toda tentativa de mudança de CurrentFrame será alertada no console.
        public bool DebugIgnoreDrawLog = true; //Ignora a impressão de log de desenho do objeto do jogo no console, mesmo que DebugAlertDrawRegular seja verdadeiro.
        //***

        //Construtor(es) do objeto do jogo
        public GameObject(int sizeHitboxX = 0, int sizeHitboxY = 0, bool IsVisible = false, int customImageWidth = -1, int customImageHeight = -1)
        {
            //**DEBUG**
            if (DebugAlertCreation)
                System.Diagnostics.Debug.WriteLine("[{0}]: Criou objeto. Valores passados para o construtor: FrameDirectory: {1}, FrameSheet: [{2}], AnimationFrames: [{3}]", DateTime.Now, FrameDirectory != null ? FrameDirectory : "null", FrameSheet != null ? string.Join(", ", FrameSheet) : "null", AnimationFrames != null ? string.Join(", ", AnimationFrames) : "null");
            //-***-

            this.SizeMode = PictureBoxSizeMode.StretchImage; //Definir o modo de redimensionamento da imagem
            this.BackColor = Color.Transparent; //Definir a cor de fundo como transparente
            this.Size = new Size(sizeHitboxX, sizeHitboxY);
            this.Visible = IsVisible; //Inicialmente invisível, para que possamos controlar quando ele aparece na tela

            if (customImageWidth != -1 && customImageHeight != -1)
            {
                //Setar valores customizados de imagem, se tiver
                pixelWidth = customImageWidth;
                pixelHeight = customImageHeight;

            }
            else
            {
                pixelWidth = sizeHitboxX;
                pixelHeight = sizeHitboxY;
            }
            //*Hitbox (Colisão)
            HitboxWidth = sizeHitboxX;
            HitboxHeight = sizeHitboxY;
            //O próprio retângulo da hitbox é atualizado automaticamente quando a largura e altura da hitbox são alteradas, então não precisamos atualizar o retângulo da hitbox aqui.
        }
        public GameObject(string FirstFrame, int sizeHitboxX = 0, int sizeHitboxY = 0, string FrameDirectory = null, bool IsVisible = false, int customImageWidth = -1, int customImageHeight = -1)
        {
            //Para objetos de só um frame ("estáticos")

            this.SizeMode = PictureBoxSizeMode.StretchImage; //Definir o modo de redimensionamento da imagem
            this.BackColor = Color.Transparent; //Definir a cor de fundo como transparente
            this.Size = new Size(sizeHitboxX, sizeHitboxY);
            this.Visible = IsVisible; //Inicialmente invisível, para que possamos controlar quando ele aparece na tela

            //Diretório onde os frames (sprites) do objeto estão localizados
            if (FrameDirectory != null) this.FrameDirectory = FrameDirectory; else this.FrameDirectory = "raw-assets/sprites/";

            //Criar objeto de única imagem
            FrameSheet = [FirstFrame];
            AnimationFrames = [FirstFrame];
            CurrentFrame = FirstFrame;

            if (customImageWidth != -1 && customImageHeight != -1)
            {
                //Setar valores customizados de imagem, se tiver
                pixelWidth = customImageWidth;
                pixelHeight = customImageHeight;
            }
            else
            {
                pixelWidth = sizeHitboxX;
                pixelHeight = sizeHitboxY;
            }
            //*Hitbox (Colisão)
            HitboxWidth = sizeHitboxX;
            HitboxHeight = sizeHitboxY;
            //O próprio retângulo da hitbox é atualizado automaticamente quando a largura e altura da hitbox são alteradas, então não precisamos atualizar o retângulo da hitbox aqui.
            //**DEBUG**
            if (DebugAlertCreation)
                System.Diagnostics.Debug.WriteLine(String.Format("[{0}]: Criou objeto. Valores passados para o construtor: FirstFrame: {1}, FrameDirectory: [{2}]", DateTime.Now, FirstFrame, FrameDirectory != null ? FrameDirectory : "null") + String.Format("|| FrameSheet: [{0}], AnimationFrames: [{1}]. Current Frame: {2}", FrameSheet != null ? string.Join(", ", FrameSheet) : "null", AnimationFrames != null ? string.Join(", ", AnimationFrames) : "null", CurrentFrame));
            //-***-
        }
        public GameObject(int sizeHitboxX = 0, int sizeHitboxY = 0, string FrameDirectory = null, string[] FrameSheet = null, string[] AnimationFrames = null, bool IsVisible = false, int customImageWidth = -1, int customImageHeight = -1)
        {
            //**DEBUG**
            if (DebugAlertCreation)
                System.Diagnostics.Debug.WriteLine(String.Format("[{0}]: Criou objeto. Valores passados para o construtor: FrameDirectory: {1}, FrameSheet: [{2}], AnimationFrames: [{3}]", DateTime.Now, FrameDirectory != null ? FrameDirectory : "null", FrameSheet != null ? string.Join(", ", FrameSheet) : "null", AnimationFrames != null ? string.Join(", ", AnimationFrames) : "null"));
            //-***-

            this.SizeMode = PictureBoxSizeMode.StretchImage; //Definir o modo de redimensionamento da imagem
            this.BackColor = Color.Transparent; //Definir a cor de fundo como transparente
            this.Size = new Size(sizeHitboxX, sizeHitboxY);
            this.Visible = IsVisible; //Inicialmente invisível por padrão, para que possamos controlar quando ele aparece na tela

            /*  Mudar propriedades internas */
            //*Desenho

            if (FrameDirectory != null) this.FrameDirectory = FrameDirectory; else this.FrameDirectory = "raw-assets/sprites/"; //Diretório onde os frames (sprites) do objeto estão localizados
            if (FrameSheet != null)
                //Adicionar frames totais para a animação do objeto, que são as imagens que serão mostradas na tela
                this.FrameSheet = FrameSheet;
            if (AnimationFrames != null)
                //Adicionar endereços de frames usados para a animação do objeto, que são os frames que serão mostrados na tela durante a animação.
                //No caso, são os tres frames totais, então usamos todos eles.
                this.AnimationFrames = AnimationFrames;
            else this.AnimationFrames = this.FrameSheet;

            if (FrameSheet != null)
            {
                //Se FrameSheet foi passado,
                //Mudar o sprite
                CurrentFrame = FrameSheet[0]; //Mudar o frame atual para o primeiro frame em Frames
            }
            else
            {
                FrameSheet = new string[0];
                AnimationFrames = new string[0];
            }

            if (customImageWidth != -1 && customImageHeight != -1)
            {
                //Setar valores customizados de imagem, se tiver
                pixelWidth = customImageWidth;
                pixelHeight = customImageHeight;
            }
            else
            {
                pixelWidth = sizeHitboxX;
                pixelHeight = sizeHitboxY;
            }
            //*Hitbox (Colisão)
            HitboxWidth = sizeHitboxX;
            HitboxHeight = sizeHitboxY;
            //O próprio retângulo da hitbox é atualizado automaticamente quando a largura e altura da hitbox são alteradas, então não precisamos atualizar o retângulo da hitbox aqui.
        }

        // ***Movimento***
        // Guarda os retângulos da posição ANTES do último movimento
        public List<Rectangle> PreviousDirtyBounds { get; } = new List<Rectangle>();

        // Retângulo da hitbox do objeto, que é usado para colisão
        public Rectangle Hitbox => new Rectangle(
    SpriteX + (pixelWidth - _hitboxXWidth) / 2,
    SpriteY + (pixelHeight - _hitboxYHeight) / 2,
    _hitboxXWidth, _hitboxYHeight);
        //Guarda os retângulos da posição ATUAL da imagem do objeto de jogo, para que possamos redesenhar apenas a área que foi alterada.
        public Rectangle SpriteBounds => new Rectangle(SpriteX, SpriteY, pixelWidth, pixelHeight);

        private int _spriteX, _spriteY;

        public int SpriteX
        {
            get => _spriteX; set
            {
                if (_spriteX == value) return;                 // don't snapshot no-op writes
                PreviousDirtyBounds.Add(SpriteBounds);          // record where we *were*
                _spriteX = value;
            }
        }
        public int SpriteY
        {
            get => _spriteY; set
            {
                if (_spriteY == value) return;
                PreviousDirtyBounds.Add(SpriteBounds);
                _spriteY = value;
            }
        }

        //***Relacionado a desenho***
        // GameObject
        public CanvasPanel? Canvas { get; internal set; } //É o canvas do jogo, que é o painel onde os objetos do jogo são desenhados.

        protected string FrameDirectory { get; set; } //Diretório onde os frames (sprites) do objeto do jogo estão localizados
        public string[] FrameSheet //Array de frames (strings de imagem) do objeto do jogo, com todos os frames disponíveis para animação no total.
        {
            get => _frameSheet;
            set
            {
                if (ReferenceEquals(_frameSheet, value)) return;   // Se o Array for igual a nova array, retornar.

                foreach (var img in _images.Values) img.Dispose(); //*Descarta imagens antigas (se este objeto é dono delas)
                _images.Clear(); //Limpa o dicionário

                _frameSheet = value; //Atribui à propriedade privada
                if (value == null) return; //*Se o intuito era apagar frameSheet, interromper o código.

                //*Senão,
                //Para cada nome distinto na lista, 
                foreach (var nome in value.Distinct())
                {
                    //*Achar uma Imagem baseado nas entradas de string, e adicioná-las ao dicionário _images.
                    string path = GameObjectUtils.FindImageFile(nome, FrameDirectory);
                    if (File.Exists(path)) //**Se arquivo existe,
                        _images[nome] = Image.FromFile(path); //Adicionar imagem à _images
                    else //**
                        System.Diagnostics.Debug.WriteLine($"Frame não encontrado: '{path}'"); //Mensagem de DEBUG
                }
            }
        }
        public string[] AnimationFrames { get; set; } = []; //Array de frames (strings de imagem) do objeto do jogo que estão sendo usados atualmente (para animação)

        protected string[] _frameSheet;
        protected string _currentFrame;
        protected Dictionary<string, Image> _images = new Dictionary<string, Image>();   // Dicionário com: nome → Image carregada

        public int FrameTurnSpeed = 30; //Frames até mudar de frame novamente
        public virtual string CurrentFrame
        {
            get => _currentFrame;
            set
            {
                //*Se o frame atual for diferente do frame que queremos mudar, mudar o frame atual para o novo frame, e mudar a imagem do objeto do jogo para a imagem correspondente ao novo frame.

                if (_currentFrame == value) return; //Se o frame atual for o mesmo que o frame que queremos mudar, não fazer nada
                if (_images.TryGetValue(value, out var img) == false) //*Se o frame que queremos mudar não existe no dicionário de imagens, não fazer nada
                {
                    // Frame inexistente — log no console e return
                    //**DEBUG**
                    if (DebugAlertImageChangeAttempts) System.Diagnostics.Debug.WriteLine(String.Format("[{0}]: Tentativa de mudar para frame inexistente '{1}' em GameObject do tipo {2}. Frame atual: '{3}'.", System.DateTime.Now, value, GetType().Name, _currentFrame));
                    //-***-
                    return;
                }
                //*Senão, atribuir valor para o frame atual, mudando a imagem, e editar a propriedade privada respectiva.
                _currentFrame = value;
                Image = img;

                //**DEBUG**
                if (DebugAlertImageChangeAttempts) System.Diagnostics.Debug.WriteLine(String.Format("[{0}]: Mudando frame de GameObject do tipo {1} para '{2}'.", System.DateTime.Now, GetType().Name, _currentFrame));
                //-***-
            }
        }

        //Método de animação do objeto do jogo, que muda o frame atual para o próximo frame em AnimationFrames (frames usados no momento para animação)
        protected virtual void TurnFrameForward()
        {
            //Método de animação do objeto do jogo, que muda o frame atual para o próximo frame em AnimationFrames
            for (int i = 0; i <= AnimationFrames.Length - 1; i++)
            {
                if (AnimationFrames.Length > 0)
                {
                    //Se o frame atual for o último frame em AnimationFrames, mudar para o primeiro frame em AnimationFrames, senão mudar para o próximo frame em AnimationFrames
                    if (i == AnimationFrames.Length - 1)
                    {
                        CurrentFrame = AnimationFrames[0];
                        break;
                    }
                    else
                    {
                        //Se o frame atual for um frame em AnimationFrames, e não for o último,
                        if (CurrentFrame == AnimationFrames[i])
                        {
                            //Avançar uma casa nos frames de animação
                            CurrentFrame = AnimationFrames[i + 1];
                            break;
                        }
                    }
                }
            }
        }




        //Sobrescreve o método Dispose para remover eventos de tick usados por esse objeto do jogo,
        //para que eles não continuem rodando após o objeto ser destruído, e fiquem gastando memória.
        protected override void Dispose(bool disposing)
        {
            //Se livra dos eventos de tick usados por esse objeto do jogo, para que eles não continuem rodando após o objeto ser destruído.
            if (disposing)
            {
                // Remover cada evento de tick usado por esse objeto do jogo
                foreach (var subscription in UsedTickSubscriptions)
                {
                    subscription.Dispose();
                }
                UsedTickSubscriptions.Clear();
            }
            base.Dispose(disposing);
        }



        /// <summary>
        /// Método para adicionar um evento de tick usado por esse objeto do jogo, e retornar a assinatura do evento para que ele possa ser removido quando o objeto for destruído.
        /// </summary>
        /// <param name="t"></param>
        /// <param name="timerAction"></param>
        /// <param name="intervalMs"></param>
        /// <returns></returns>
        protected IDisposable AddObjectEvent(System.Windows.Forms.Timer t, Action timerAction, int intervalMs)
        {
            //Chama o método estático CreateTickEvent da classe GameObjectUtils para adicionar um evento de tick usado por esse objeto do jogo,
            //e retorna a assinatura do evento para que ele possa ser removido quando o objeto for destruído.
            var subscription = GameObjectUtils.CreateTickEvent(t, timerAction, intervalMs);
            //Adiciona um evento de tick usado por esse objeto do jogo, para que ele possa ser removido quando o objeto for destruído.
            UsedTickSubscriptions.Add(subscription);
            return subscription;
        }





        //Classe estática de utilidades para objetos do jogo, que contém métodos úteis para todos os objetos do jogo.
        public static class GameObjectUtils
        {
            //Classe simples que representa um evento de tick do Timer que já está rodando, e pode ser cancelado com Dispose() quando não for mais necessário.
            private sealed class TickSubscription(Action unsubscribe) : IDisposable
            {
                //unsubscribe deve ser criado com um método de "() => timer.Tick -= handler",
                //então quando chamamos Dispose(), ele remove o evento do Timer, para que ele não seja mais chamado.
                private Action? _unsubscribe = unsubscribe;

                //Remove o evento do Timer, para que ele não seja mais chamado.
                public void Dispose()
                {
                    _unsubscribe?.Invoke(); //Invoca o método de unsubscribe, que remove o evento do Timer
                    _unsubscribe = null; //Remove o método, caso seja chamado de novo.
                }
            }

            //Cria um Timer que pode ser usado por todos os objetos do jogo, para animação e movimentação.
            //private static System.Windows.Forms.Timer timer;
            //private static readonly int tickInterval = 32; //Intervalo de ticks do Timer, em milissegundos (aproximadamente 30 FPS)

            private static readonly bool DebugAlertImageChangeAttempts = true; //Se ativado, toda tentativa de mudança de CurrentFrame será alertada no console.


            //Construtor estático da classe GameObjectUtils, que inicializa o Timer global para objetos do jogo.
            static GameObjectUtils()
            {
                //timer = new System.Windows.Forms.Timer();
                //timer.Interval = tickInterval; // Aproximadamente 30 FPS
                //timer.Start();
            }

            //Método de encontrar arquivo de imagem no diretório Assets
            public static string FindImageFile(string name, string directory = "raw-assets/sprites/")
            {
                if (string.IsNullOrEmpty(name)) return string.Empty;



                return Path.Combine(Application.StartupPath, directory, name);
            }
            public static Dictionary<string, Image> StringArrayToImageResource(string[] chaves, string directory = "raw-assets/sprites/")
            {
                var images = new Dictionary<string, Image>();
                foreach (var key in chaves)
                {
                    string path = FindImageFile(key, directory);
                    if (File.Exists(path))
                    {
                        images.Add(key, Image.FromFile(path));
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"['{DateTime.Now}']: Frame não encontrado: '{path}'");
                    }
                }
                //**DEBUG**
                if (DebugAlertImageChangeAttempts) System.Diagnostics.Debug.WriteLine($"['{DateTime.Now}']: Carregou {images.Count} imagens de {chaves.Length} frames do diretório '{directory}'. Valores: {string.Join(", ", images.Keys)}");
                //-***-
                //Retornar dicionário criado, com as chaves do array de strings e os valores das imagens carregadas.
                return images;
            }

            public static IDisposable CreateTickEvent(System.Windows.Forms.Timer timerObj, Action timerAction, int interval)
            {
                int elapsed = 0;
                EventHandler handler = null;

                handler = (sender, e) =>
                {
                    elapsed += timerObj.Interval;
                    if (elapsed >= interval)
                    {
                        elapsed -= interval;   // Preserva o resto para o próximo ciclo
                        timerAction?.Invoke();
                    }
                };
                timerObj.Tick += handler;
                return new TickSubscription(() => timerObj.Tick -= handler);
            }


        }
    }

}
