using GeOOP;
using System;
using System.Collections.Generic;
namespace GeOOP
{
    public class Program
    {
        public static void Main()
        {
            List<IKujund> kujundid = new List<IKujund>();

            while (true)
            {
                Console.WriteLine("\nVali kujund: 1=Ruut, 2=Ring, 3=Kolmnurk, 4=Ristkülik, 0=Välju");
                string valik = Console.ReadLine();

                if (valik == "0") break; 

                switch (valik)
                {
                    case "1":
                        Console.Write("Sisesta ruudu küljepikkus: ");
                        if (double.TryParse(Console.ReadLine(), out double külg))
                        {
                            kujundid.Add(new Ruut(külg)); 
                        }
                        else
                        {
                            Console.WriteLine("Vigane sisend! Palun sisesta number.");
                        }
                        break;
                    case "2":
                        Console.WriteLine("Sisesta ringi raadius: ");
                        if(double.TryParse(Console.ReadLine(), out double rad))
                        {
                            kujundid.Add(new Ring(rad));
                        }
                        else
                        {
                            Console.WriteLine("Vigane sisend! Palun sisesta number.");
                        }
                        break;

                    case "3":
                        Console.Write("A: ");
                        bool aOk = double.TryParse(Console.ReadLine(), out double a);

                        Console.Write("B: ");
                        bool bOk = double.TryParse(Console.ReadLine(), out double b);

                        Console.Write("C: ");
                        bool cOk = double.TryParse(Console.ReadLine(), out double c);

                        if (aOk && bOk && cOk)
                            kujundid.Add(new Kolmnurk(a, b, c));
                        break;


                    case "4":
                                Console.Write("Sisesta ristküliku pikkus: ");
                                bool pikkusOk = double.TryParse(Console.ReadLine(), out double pikkus);

                                Console.Write("Sisesta ristküliku laius: ");
                                bool laiusOk = double.TryParse(Console.ReadLine(), out double laius);

                                if (pikkusOk && laiusOk)
                                {
                                    kujundid.Add(new Ristkülik(pikkus, laius));
                                }
                                else
                                {
                                    Console.WriteLine("Vigane sisend! Pikkus ja laius peavad olema numbrid.");
                                }
                                break;


                            default:
                                Console.WriteLine("Tundmatu valik.");
                                break;
                            }
            }
            Console.WriteLine("\n--- Kujundite tulemused ---");
            foreach (var kujund in kujundid)
            {
                Console.WriteLine($"Tüüp: {kujund.GetType().Name} | Pindala: {kujund.ArvutaPindala():F2} | Ümbermõõt: {kujund.ArvutaÜmbermõõt():F2}");
            }
        }
    }
}