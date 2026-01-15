namespace Calcio
{
    internal class Program
    {
        
        static void EventoCaloFisico(int min, int[] titolari, string squadra)
        {
           
            for (int i = 0; i < titolari.Length; i++)
            {
                titolari[i] = titolari[i] - 10;
                if (titolari[i] < 0)
                {
                    titolari[i] = 0;
                }
            }
            Console.WriteLine("Min " + min + ": Calo fisico " + squadra);
        }
        static void EventoInfortunio(int min, int[] titolari, string squadra)
        {
            Random rnd = new Random();
            int i = rnd.Next(titolari.Length);
            int danno = rnd.Next(15, 21);
            titolari[i] = titolari[i] - danno;
            if (titolari[i] < 0)
            {
                titolari[i] = 0;
            }
            Console.WriteLine("Min " + min + ": Infortunio " + squadra);
        }

        static void EventoSostituzione(int min, int[] titolari, int[] panchina, string squadra)
        {
            Random rnd = new Random();
            if (panchina.Length == 0)
            {
                return;
            }
            int tit = rnd.Next(titolari.Length); // titolare casuale
            int pan = 0; // prendiamo sempre il primo panchinaro
            int temp = titolari[tit];
            titolari[tit] = panchina[pan];
            panchina[pan] = temp;
            Console.WriteLine("Min " + min + ": Sostituzione " + squadra + " titolare " + tit + " con panchina " + pan);

        }

        static void EventoRosso(int min, int[] titolari, string squadra)
        {
            Random rnd = new Random();
            int i = rnd.Next(titolari.Length); 
            titolari[i] = 0; 
            Console.WriteLine("Min " + min + ": Cartellino rosso " + squadra);
        }
        static void EventoGiallo(int min, int[] titolari, string squadra)
        {
            Random rnd=new Random();
            int i = rnd.Next(titolari.Length);
            titolari[i] = titolari[i] - 5;
            if (titolari[i] < 0)
            {
                titolari[i] = 0;
            }
            Console.WriteLine("Min " + min + ": Cartellino giallo " + squadra);
        }
        static void EventoGol(int min, int[] titolariA, int[] titolariB, ref int golA, ref int golB)
        {
            Random rnd = new Random();
            int chance = rnd.Next(100); 
            if (chance >= 2)
            {
                return;
            } 
              
            int potA = Potenza(titolariA);
            int potB = Potenza(titolariB);
            int totale = potA + potB;
            if (totale == 0)
            {
                return; 
            }

            int Prob = rnd.Next(totale);
            if (Prob < potA)
            {
                golA++;
                for (int i = 0; i < titolariA.Length; i++)
                    titolariA[i]++; 
                Console.WriteLine("Min " + min + ": Gol Squadra A");
            }
            else
            {
                golB++;
                for (int i = 0; i < titolariB.Length; i++)
                    titolariB[i]++; // effetto morale, ogni volta che segna una squadra riceve un bonus
                Console.WriteLine("Min " + min + ": Gol Squadra B");
            }
        }
        static int Potenza(int[] titolari)
        {
            int somma = 0;
            for (int i = 0; i < titolari.Length; i++)
            {

                somma += titolari[i];
            }
            return somma;
        }
        static void InizializzaSquadra(int[] titolari, int[] panchina)
        {
            Random rnd = new Random();

            for (int i = 0; i < titolari.Length; i++)
            {
                titolari[i] = rnd.Next(30, 101);
            }

            for (int i = 0; i < panchina.Length; i++)
            {
                panchina[i] = rnd.Next(30, 101);
            }
        }
        static void MostraPotenza(int[] titolari)
        {
            for (int i = 0; i < titolari.Length; i++)
            {
                Console.WriteLine("Giocatore " + (i + 1) + ": " + titolari[i]);
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {

            Random rnd = new Random();

            
            int[] titolariA = new int[11];
            int[] panchinaA = new int[5];
            int[] titolariB = new int[11];
            int[] panchinaB = new int[5];
            InizializzaSquadra(titolariA, panchinaA);
            InizializzaSquadra(titolariB, panchinaB);
            Console.WriteLine("Potenza squadra A:");
            MostraPotenza(titolariA);
            Console.WriteLine("Potenza squadra B:");
            MostraPotenza(titolariB);


            int golA = 0, golB = 0, sostA = 0, sostB = 0;
            int finePartita = 90;
            for (int min = 1; min <= finePartita; min++)
            {
                int evento = rnd.Next(0, 7);
                if (evento == 1)
                    EventoGol(min, titolariA, titolariB, ref golA, ref golB);
                else if (evento == 2)
                {
                    int SquadraScelta = rnd.Next(2);
                    if (SquadraScelta == 0)
                    {
                        string squadra = "Squadra A";
                        EventoGiallo(min, titolariA, squadra);
                    }
                    else
                    {
                        string squadra = "Squadra B";
                        EventoGiallo(min, titolariB, squadra);
                    }
                }
                else if (evento == 3)
                {
                    int SquadraScelta = rnd.Next(2);
                    if (SquadraScelta == 0)
                    {
                        string squadra = "Squadra A";
                        EventoRosso(min, titolariA, squadra);
                    }
                    else
                    {
                        string squadra = "Squadra B";
                        EventoRosso(min, titolariB, squadra);
                    }
                }
                else if (evento == 4)
                {
                    int Scelta = rnd.Next(2);
                    if (Scelta == 0 && sostA < 5)
                    {
                        string squadra = "Squadra A";
                        EventoSostituzione(min, titolariA, panchinaA, squadra);
                        sostA++;
                    }
                    else if (Scelta == 1 && sostB < 5)
                    {
                        string squadra = "Squadra B";
                        EventoSostituzione(min, titolariB, panchinaB, squadra);
                        sostB++;
                    }
                }
                else if (evento == 5)
                {
                    int SceltaInfortunio = rnd.Next(2);
                    if (SceltaInfortunio == 0)
                    {
                        string squadra = "Squadra A";
                        EventoInfortunio(min, titolariA, squadra);
                    }
                    else
                    {
                        string squadra = "Squadra B";
                        EventoInfortunio(min, titolariB, squadra);
                    }


                }
                else if (evento == 6)
                {
                    int SceltaCalo=rnd.Next(2);
                    if(SceltaCalo == 0)
                    {
                        string squadra = "Squadra A";
                        EventoCaloFisico(min, titolariA, squadra);
                    }
                    else
                    {
                        string squadra = "Squadra B";
                        EventoCaloFisico(min, titolariB, squadra);
                    }
                    
                }
            }

           
            Console.WriteLine("RISULTATO FINALE");
            Console.WriteLine("Squadra A " + golA + " - " + golB + " Squadra B");
        }
    }
}
