using System.Data;

namespace DigitalClock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Digital Clock";
            Console.CursorVisible = false;

            //while (true)
            //{
            //    Console.Clear();
            //    Console.WriteLine("Digital Clock\n");
            //    Console.WriteLine(DateTime.Now.ToString("HH:mm: ss"));
            //    Thread.Sleep(1000);
            //}

            
             for (; ; ) {
                //puhastab konsooli akna
                Console.Clear();
                //võtab praeguse kellaaja ja vormindab selle kujule tunnid:minutid:sekundid
                string time = DateTime.Now.ToString("HH:mm: ss");
                //arvutab X - koordinaadi, et tekst oleks horisantaalselt keskel
                int x = (Console.WindowWidth - time.Length) / 2;
                //avrutab Y - koordinaadi (Vertikaalne keskkoht)
                int y = Console .WindowHeight / 2;
                //seab kursori arvutatud asukohta
                Console.SetCursorPosition(x, y);
                //kuvab praeguse kellaaja konsoolis
                Console.Write(time);
                //peatab programmi töö 1 sekundiks
                Thread.Sleep(1000); 
             }
        }
    }
}
