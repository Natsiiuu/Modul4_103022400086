using System;

namespace Modul4_103022400086
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Output Bagian C: Table-Driven ===");
            KodePaket kp = new KodePaket();

            Console.WriteLine("Paket 'Business' memiliki kode: " + kp.getKodePaket("Business"));
            Console.WriteLine("Paket 'Traveler' memiliki kode: " + kp.getKodePaket("Traveler"));
            Console.WriteLine();

            Console.WriteLine("=== Output Bagian E: State Mesin Kopi ===");
            MesinKopi mesin = new MesinKopi();

            mesin.TeruskanTrigger("POWER_ON");
            mesin.TeruskanTrigger("START_BREW");
            mesin.TeruskanTrigger("FINISH_BREW");
            mesin.TeruskanTrigger("START_MAINTENANCE");
            mesin.TeruskanTrigger("FINISH_MAINTENANCE");
            mesin.TeruskanTrigger("POWER_OFF");

            mesin.TeruskanTrigger("START_BREW");

            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();

        }
    }
}