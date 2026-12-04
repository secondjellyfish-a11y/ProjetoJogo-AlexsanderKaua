using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//(comentado por Alexsander)

namespace ProjetoJogo_AlexsanderKaua
{
    /// <summary>
    /// Classe HighScoreStore
    /// </summary>
    //Classe responsável por armazenar e recuperar a pontuação máxima do jogador em um arquivo de texto.
    public static class HighScoreStore
    {
        private static string Path =>
            System.IO.Path.Combine(Application.UserAppDataPath, "highscore.txt");

        //Carregar o arquivo de pontuação máxima. Se o arquivo não existir ou não for um número válido, retorna 0.
        public static int Load()
        {
            try
            {
                if (!File.Exists(Path)) return 0; // Arquivo não existe, retorna 0
                var txt = File.ReadAllText(Path).Trim(); // Lê o conteúdo do arquivo e remove espaços em branco no início e no final
                return int.TryParse(txt, out var v) ? v : 0;
            }
            catch { return 0; } // Arquivo não existe ou não é um número válido, retorna 0
        }

        //Salvar um novo recorde no arquivo de pontuação máxima. Se houver algum erro ao salvar, ele será registrado no console de depuração.
        public static void Save(int score)
        {
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
                File.WriteAllText(Path, score.ToString()); //Sobrescreve todo o texto do arquivo com a nova pontuação máxima
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Falha ao salvar recorde: {ex.Message}");
            }
        }
    }
}
