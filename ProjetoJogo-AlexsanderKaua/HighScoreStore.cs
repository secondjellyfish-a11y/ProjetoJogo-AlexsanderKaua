using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoJogo_AlexsanderKaua
{
    public static class HighScoreStore
    {
        private static string Path =>
            System.IO.Path.Combine(Application.UserAppDataPath, "highscore.txt");

        public static int Load()
        {
            try
            {
                if (!File.Exists(Path)) return 0;
                var txt = File.ReadAllText(Path).Trim();
                return int.TryParse(txt, out var v) ? v : 0;
            }
            catch { return 0; } // corrupt/unreadable → treat as 0
        }

        public static void Save(int score)
        {
            try
            {
                Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
                File.WriteAllText(Path, score.ToString());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Falha ao salvar recorde: {ex.Message}");
            }
        }
    }
}
