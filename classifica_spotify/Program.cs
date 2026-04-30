namespace classifica_spotify
{
    internal class Program
    {
        // funzione punto 2
        static void Tito(List<string> brani, string artista)
        {
            using (StreamWriter sw = new StreamWriter("titoli_artista.txt"))
            {
                foreach (string brano in brani)
                {
                    if (brano.Contains(artista))
                    {
                        sw.WriteLine(brano.Split("|")[1]);
                    }
                }
            }
        }

        // funzione punto 3
        static void Piu3Stream(List<string> brani)
        {
            using (StreamWriter sw = new StreamWriter("super_streams.txt"))
            {
                string[] stream;
                long numStream;
                foreach (string s in brani)
                {
                    stream = s.Split("|");
                    numStream = Convert.ToInt64(stream[4]);
                    if (numStream > 3000000000)
                    {
                        sw.WriteLine(stream[1]);
                    }

                }
            }
        }

        // funzione punto 4
        static void ContaBrani (List<string> classi)
        {
            List<string> arti = new List<string>();
            string[] splitto;
            for (int i = 0; i < classi.Count; i++)
            {
                splitto = classi[i].Split("|");
                if (!arti.Contains(splitto[2]))
                {
                    arti.Add(splitto[2]);
                }
            }
            foreach (string s in arti)
            {
                Console.WriteLine(s);
            }
            foreach (string s in arti)
            {
                int n = 0;
                foreach(string s2 in classi)
                {
                    if (s2.Contains(s))
                    {
                        n++;
                    }
                }
                Console.WriteLine(s + "=" + n);
            }
        }

        static void Main(string[] args)
        {
            // punto 1
            List<string> classifica = new List<string>();
            string[] rigaSplit;
            int anno = 0;

            using (StreamReader sr = new StreamReader("classifica.txt"))
            {
                sr.ReadLine();
                string riga = sr.ReadLine();

                while (riga != null)
                {
                    rigaSplit = riga.Split('|');
                    anno = Convert.ToInt32(rigaSplit[3]);
                    if (anno >= 2000)
                    {
                        classifica.Add(riga);
                    }

                    riga = sr.ReadLine();
                }
                foreach (string s in classifica)
                {
                    Console.WriteLine(s);
                }
            }
            // punto 2 
            Tito(classifica, "The Weeknd");

            // punto 3
            Piu3Stream(classifica);

            Console.WriteLine("");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("");

            // punto 4
            ContaBrani(classifica);
        }
    }
}
