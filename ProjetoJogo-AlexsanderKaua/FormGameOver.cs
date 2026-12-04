namespace ProjetoJogo_AlexsanderKaua
{
    public partial class FormGameOver : Form
    {
        int pontosObtidos = 0;
        int inimigosDerrotados = 0;
        int recordePontosMaximos = 0;
        public FormGameOver(int pontos, int inimigosDerrotados, int waves)
        {
            InitializeComponent();

            //Fundo de Jogo
            this.BackgroundImage = Image.FromFile(GameObject.GameObjectUtils.FindImageFile("deathScreenBackground.png", "assets-raw/ui/"));
            pontosObtidos = pontos;
            this.inimigosDerrotados = inimigosDerrotados;
            this.recordePontosMaximos = HighScoreStore.Load(); ;

            //Mostrar estatísticas de jogo
            lbPontos.Text = $"Pontos Obtidos: {pontosObtidos}";
            lbPersonalBest.Text = $"Recorde: {recordePontosMaximos}";
            lbEnemiesKilled.Text = $"Inimigos Derrotados: {inimigosDerrotados}";
            lbWaves.Text = $"Waves Completadas: {waves}";

            //Botão de reiniciar o jogo
            btGoBack.BackgroundImage = Image.FromFile(GameObject.GameObjectUtils.FindImageFile("buttonGoBack.png", "assets-raw/ui/"));
        }

        private void reiniciarJogo(object sender, EventArgs e)
        {
            Game gameForm = new Game();

            gameForm.MelhorPontos = recordePontosMaximos; //Passa o recorde para o novo jogo
            gameForm.Show();
            this.Close(); // Fecha o FormGameOver
        }

        private void goToTitle(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();
            newForm.Show();
            this.Close(); // Fecha o FormGameOver
        }

        private void mouseEnterBtGoBack(object sender, EventArgs e)
        {
            btGoBack.BackgroundImage = Image.FromFile(GameObject.GameObjectUtils.FindImageFile("buttonGoBackHover.png", "assets-raw/ui/"));
        }

        private void mouseLeaveBtGoBack(object sender, EventArgs e)
        {
            btGoBack.BackgroundImage = Image.FromFile(GameObject.GameObjectUtils.FindImageFile("buttonGoBack.png", "assets-raw/ui/"));
        }
    }
}
