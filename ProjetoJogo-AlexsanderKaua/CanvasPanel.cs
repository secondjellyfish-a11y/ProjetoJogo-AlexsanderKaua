using ProjetoJogo_AlexsanderKaua;

public class CanvasPanel : Panel
{

    public List<GameObject> ObjectList { get; } = new List<GameObject>();

    public int CanvasWidth { get { return this.Width; } }
    public int CanvasHeight { get { return this.Height; } }

    public CanvasPanel(Image? backgroundImage = null, bool autoSize = true)
    {
        DoubleBuffered = true; //Ativa o DoubleBuffer, isso é útil para desenhar melhor.
        if (autoSize) Dock = DockStyle.Fill; //Se autoSize não for passado com false no construtor, ocupará automaticamente todo o espaço de seu parente.
        BackColor = Color.Black; //Cor de fundo

        BackgroundImageLayout = ImageLayout.Stretch; 
        //Opção de adicionar imagem de fundo.
        if (backgroundImage != null) this.BackgroundImage = backgroundImage;

    }

//Lista para guardar a área morta ainda remanecente após uma exclusão de objeto.
    private List<Rectangle> leftoverDirtyArea = new List<Rectangle>();

    private const bool DebugShowHitboxes = false; //Se verdadeiro, desenha as hitboxes dos objetos do jogo na tela, para debug.
    private const bool DebugAlertDrawWithCustomSize = false;
    private const bool DebugAlertDrawRegular = false;
    private const bool DebugLogDraw = false; //Se verdadeiro, imprime no console a cada frame o que está sendo desenhado na tela, para debug. Pode ser evitado por objetos GameObject que tenham DebugIgnoreDrawLog = true.

    //Adiciona um objeto de jogo à lista de objetos do CanvasPanel
    public void AddGameObject(GameObject obj)
    {

        //***Não adicione o objeto à lista de controles do painel, pois isso fará com que o objeto seja desenhado pelo próprio painel, e não pelo método OnPaint do CanvasPanel.***
        obj.Canvas = this; //Atribuir o Canvas do objeto para este CanvasPanel
        ObjectList.Add(obj);
    }
    //Remove um objeto de jogo da lista de objetos do CanvasPanel
    public void RemoveGameObject(GameObject obj)
    {
        leftoverDirtyArea.Add(obj.SpriteBounds); //Adicionar a área suja do objeto à lista de áreas sujas do CanvasPanel, para redesenho
        ObjectList.Remove(obj);
        obj.Dispose();
    }

    /// <summary>
    /// Método para redesenhar apenas as áreas que foram alteradas pelos objetos do jogo.
    /// </summary>
    public void RedesenharObjetos()
    {
        Rectangle aRedesenhar = Rectangle.Empty;

        foreach (var objeto in this.ObjectList)
        {
            foreach (var area in objeto.PreviousDirtyBounds)
                //Limpar cada área que o objeto ocupava antes do movimento, para evitar "fantasmas" na tela.
                aRedesenhar = Rectangle.Union(aRedesenhar, area);
            //Limpar a lista de áreas anteriores do objeto, pois já foram consideradas para redesenho.
            objeto.PreviousDirtyBounds.Clear();
            //Adicionar a área atual do objeto para redesenho, garantindo que a nova posição seja atualizada na tela.
            aRedesenhar = Rectangle.Union(aRedesenhar, objeto.SpriteBounds);

        }
        for (int i = 0; i < leftoverDirtyArea.Count; i++)
        {
            aRedesenhar = Rectangle.Union(aRedesenhar, leftoverDirtyArea[i]); //Adicionar as áreas sujas remanecentes à área a redesenhar
            leftoverDirtyArea.RemoveAt(i);
        }

        if (!aRedesenhar.IsEmpty)
        {
            if (DebugShowHitboxes == false)
            {
                this.Invalidate(aRedesenhar);
            }
            else
            {
                this.Invalidate(Rectangle.Inflate(aRedesenhar, 4, 4));  // 2px pen, 2px safety
            }
        }
    }

    //Método de desenho do Canvas
    //!! Não chama o método base base.OnPaint(e), então esse painel não desenhará controles atribuídos a Controls.
    protected override void OnPaint(PaintEventArgs e)
    {
        //Desenha objetos.
        e.Graphics.Clear(BackColor);   // Apagar os gráficos

        if (BackgroundImage != null)
            e.Graphics.DrawImage(BackgroundImage, 0, 0, this.Width, this.Height); //Desenhar a imagem de fundo do Canvas

        /***/
        if (ObjectList.Count > 0)
        {
            // Desenhar os objetos do jogo na tela
            foreach (GameObject sprite in ObjectList)
            {
                //**DEBUG**
                if (DebugLogDraw && !sprite.DebugIgnoreDrawLog) System.Diagnostics.Debug.WriteLine(
    $"{sprite.GetType().Name}: pos=({sprite.SpriteX},{sprite.SpriteY}) " +
    $"pix={sprite.pixelWidth}x{sprite.pixelHeight} " +
    $"img={(sprite.Image == null ? "null" : $"{sprite.Image.Width}x{sprite.Image.Height}")} " +
    $"frame={sprite.CurrentFrame ?? "null"}");
                //-***-

                //Para cada sprite na lista de objetos,
                //Se o sprite não tem um frame porque o frame atual (CurrentFrame) é nulo, continuar o loop.
                if (string.IsNullOrEmpty(sprite.CurrentFrame)) continue;

                //Senão,
                //*Desenhar o sprite na tela se existir,
                //Se a imagem for do mesmo tamanho que o controle, desenhar como está
                if (sprite.Width == sprite.Image.Width && sprite.Height == sprite.Image.Height)
                {
                    e.Graphics.DrawImage(sprite.Image, sprite.SpriteX, sprite.SpriteY); //Desenhar imagem

                    //**DEBUG**
                    if (DebugAlertDrawRegular)
                        System.Diagnostics.Debug.WriteLine(String.Format("Desenhou sprite com método simples (sem redimensionamento), com largura {0} e altura {1}, na posição [{2},{3}]. Pertencente à classe {4}.", sprite.Width, sprite.Height, sprite.Left, sprite.Top, sprite.GetType().Name));
                    //-***-
                }
                else
                {
                    //Senão, redimensionar a imagem e então desenhar
                    e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

                    //Ver se tem tamanho de pixel especificado, e se tiver, desenhar o sprite naquele tamanho, não ligando para o tamanho real
                    //Isso possibilita fazer caixas de colisão menores que o próprio sprite.
                    if (sprite.pixelWidth != -1 && sprite.pixelHeight != -1)
                    {
                        //**DEBUG**
                        if (DebugAlertDrawWithCustomSize)
                            System.Diagnostics.Debug.WriteLine(String.Format("Desenhou sprite com tamanho de pixel personalizado, com largura {0} e altura {1}, na posição [{2},{3}]. Pertencente à classe {4}.", sprite.pixelWidth, sprite.pixelHeight, sprite.Left, sprite.Top, sprite.GetType().Name));
                        //-***-

                        e.Graphics.DrawImage(sprite.Image, sprite.SpriteX, sprite.SpriteY, sprite.pixelWidth, sprite.pixelHeight); //Desenhar imagem
                    }
                    else
                    {
                        //**DEBUG**
                        if (DebugAlertDrawRegular)
                            System.Diagnostics.Debug.WriteLine(String.Format("Desenhou sprite com tamanho redimensionado ao tamanho do controle, com largura {0} e altura {1}, na posição [{2},{3}]. Pertencente à classe {4}.", sprite.Width, sprite.Height, sprite.Left, sprite.Top, sprite.GetType().Name));
                        //-***-

                        e.Graphics.DrawImage(sprite.Image, sprite.SpriteX, sprite.SpriteY, sprite.Width, sprite.Height); //Desenhar imagem
                    }
                }


//**DEBUG**
                //Desenhar hitbox do objeto, se DebugShowHitboxes for verdadeiro
                if (DebugShowHitboxes)
                {
                    using (Pen pen = new Pen(Color.Red, 2))
                    {
                        //*Desenhar posição de sprite (SpriteX, SpriteY) e tamanho de sprite (Width, Height)
                        using (Pen penBlue = new Pen(Color.Blue, 2))
                        {

                            //Desenhar na localização da hitbox do objeto, que é diferente da localização do sprite.
                            e.Graphics.DrawRectangle(penBlue, sprite.SpriteX, sprite.SpriteY, sprite.pixelWidth, sprite.pixelHeight);


                        }
                        //*Desenhar posição de Hitbox (Hitbox.X, Hitbox.Y) e tamanho de Hitbox (Hitbox.Width, Hitbox.Height)
                        //Desenhar na localização da hitbox do objeto, que é diferente da localização do sprite.
                        e.Graphics.DrawRectangle(pen, sprite.Hitbox);
                    }
                }
                //-***-

            }
        }


    }

}
