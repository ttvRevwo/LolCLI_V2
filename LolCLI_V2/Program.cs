
using LolCLI_V2.Models;

namespace LolCLI_V2
{
    public class Program
    {
        public static List<Hos> hosok = new List<Hos>();
        static void Main(string[] args)
        {
            Beolvas();
            Feladat2();
            Feladat3();
            Feladat5();
        }

        private static void Feladat5()
        {
            Hos legnagyobb = hosok.OrderByDescending(h => h.HpErtek(15)).First();
            Console.WriteLine($"5. feladat: 15. szinten a legnagyobb HP-vel rendelkező hős {legnagyobb.Name}; HP={legnagyobb.HpErtek(15)}");
        }

        private static void Feladat3()
        {
            Hos keresettHos = null;
            do
            {
                Console.WriteLine("3. Feladat: Kérem adja meg a hős nevét: ");
                string keresett = Console.ReadLine();
                keresettHos = hosok.FirstOrDefault(h => h.Name == keresett);
            } while (keresettHos == null);

            Console.WriteLine($"{keresettHos} adatai: HP: {keresettHos.HP}; Kategória: {keresettHos.Category}");
        }

        private static void Feladat2()
        {
            Console.WriteLine($"2. feladat: Az állományban {hosok.Count} hős található.");
        }

        public static void Beolvas()
        {
            StreamReader sr = new StreamReader("champions2017_V2.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                hosok.Add(new Hos(sr.ReadLine()));
            }
            sr.Close();
        }
    }
}
