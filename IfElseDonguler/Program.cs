using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IfElseDonguler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region   If Else Donguleri
            //int number;
            //Console.Write("Bir Sayı Giriniz: ");
            //number = int.Parse(Console.ReadLine());
            //if (number == 5) { Console.WriteLine("SAYI DOĞRU TEBRİKLER... "); }
            //else { Console.WriteLine("SAYI HATALI :("); }






            //int exam1, exam2, exam3, average;
            //string result = "Hatalı Not Girişi!! ";
            //Console.Write("Sınav 1: ");
            //exam1 = int.Parse(Console.ReadLine());
            //Console.Write("Sınav 2: ");
            //exam2 = int.Parse(Console.ReadLine());
            //Console.Write("Sınav 3: ");
            //exam3 = int.Parse(Console.ReadLine());
            //average = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine($"Sınav Not Ortalamanız: {average} ");

            //if (average >= 60 && average <= 100)
            //{ result = "TEBRİKLER DERSİ GEÇTİNİZ"; }
            //else if (average <= 59 && average >= 0) 
            //{ result = "DERSTEN KALDIN! "; }
            //else { result = "HATALI NOT GİRDİNİZ"; }
            //Console.WriteLine(result);






            //string username;
            //Console.Write("LÜTFEN BİR KULLANICI ADI GİRİNİZ: ");
            //username = Console.ReadLine();
            //if (username != "admin")
            //{
            //    Console.WriteLine("HATALI GİRİŞ YAPTINIZ!"); 
            //}
            //else
            //{
            //    Console.WriteLine("HOŞ GELDİNİZ");
            //}
            #endregion

            #region MOD İŞLEMLERİ

            //int number;
            //number = 26;
            //int result = number % 5;
            //Console.WriteLine(result);

            //Console.Write("Lütfen birinci sayıyı giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());
            //Console.Write("Lütfen ikinci sayıyı giriniz: ");
            //int number2 = int.Parse(Console.ReadLine());

            //int result = number1 % number2;
            //Console.Write($"Birinci sayının ikinci sayıya bölümünden kalan: {result}");



            //char team;
            //Console.Write("Bir Takım Sembolünü giriniz:");

            // team = char.Parse(Console.ReadLine());

            //if (team == 'G' | team == 'g')
            //{
            //    Console.Write("Galatasaray");

            //}
            //else if (team == 'f' | team == 'F')
            //{
            //    Console.Write("Fenerbahçe");

            //}
            //else if (team == 'b' | team == 'B')
            //{
            //    Console.Write("Beşiktaş");

            //}



            //string menuitem;
            //Console.WriteLine("----------------------Hasanın Mutfağı----------------------");
            //Console.WriteLine();
            //Console.WriteLine("1- ANA YEMEKLER");
            //Console.WriteLine("2- ÇORBALAR");
            //Console.WriteLine("3- TATLILAR");
            //Console.WriteLine();
            //Console.WriteLine("----------------------Hasanın Mutfağı----------------------");
            //Console.WriteLine();
            //Console.Write("ERİŞMEK İSTEDİĞİNİZ MENÜ NUMARASINI SEÇİNİZ.");
            //menuitem = Console.ReadLine();
            //if (menuitem == "1")
            //{
            //    Console.WriteLine("----------------------ANA YEMEKLER----------------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- PATLICAN MUSAKKA");
            //    Console.WriteLine("2- TAVUK SOTELİ PİLAV");
            //    Console.WriteLine("3- KÖRİ SOSLU TAVUK");
            //    Console.WriteLine("4- MARGARİTA PİZZA");
            //    Console.WriteLine("5- KASAP KÖFTELİ HAMBURGER");
            //    Console.WriteLine();
            //    Console.WriteLine("----------------------ANA YEMEKLER----------------------");
            //    Console.WriteLine();

            //}
            //else if (menuitem == "2")
            //{
            //    Console.WriteLine("----------------------ÇORBALAR----------------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- İŞKEMBE ÇORBASI");
            //    Console.WriteLine("2- KREMALI MANTAR ÇORBASI");
            //    Console.WriteLine("3- EZOGELİN ÇORBASI");
            //    Console.WriteLine("4- MERCİMEK ÇORBASI");
            //    Console.WriteLine("5- KELLE PAÇA ÇORBASI");
            //    Console.WriteLine();
            //    Console.WriteLine("----------------------ÇORBALAR----------------------");
            //    Console.WriteLine();

            //}
            //else if (menuitem == "3")
            //{
            //    Console.WriteLine("----------------------TATLILAR----------------------");
            //    Console.WriteLine();
            //    Console.WriteLine("1- SUPANGLE");
            //    Console.WriteLine("2- PROFİTEROL");
            //    Console.WriteLine("3- EKLER");
            //    Console.WriteLine("4- SOĞUK BAKLAVA");
            //    Console.WriteLine("5- KAZANDİBİ");
            //    Console.WriteLine();
            //    Console.WriteLine("----------------------TATLILAR----------------------");
            //    Console.WriteLine();
            //}


            //Console.Write("Lütfen bir ay girişi yapınız: ");
            //int monthnumber = int.Parse(Console.ReadLine());
            //switch (monthnumber)
            //{
            //    case 1: Console.Write("OCAK"); break;
            //    case 2: Console.Write("ŞUBAT"); break;
            //    case 3: Console.Write("MART"); break;
            //    case 4: Console.Write("NİSAN"); break;
            //    case 5: Console.Write("MAYIS"); break;
            //    case 6: Console.Write("HAZİRAN"); break;
            //    case 7: Console.Write("TEMMUZ"); break;
            //    case 8: Console.Write("AĞUSTOS"); break;
            //    case 9: Console.Write("EYLÜL"); break;
            //    case 10: Console.Write("EKİM"); break;
            //    case 11: Console.Write("KASIM"); break;
            //    case 12: Console.Write("ARALIK"); break;
            //    default: Console.Write("HATALI VERİ GİRİŞİ YAPTINIZ! "); break; 

            //}



















            #endregion

            #region switch case hesap makinesi

            //int number1, number2, result;
            //char symbol;
            //Console.Write("1. SAYIYI GİRİNİZ: ");
            //number1 = int.Parse(Console.ReadLine());
            //Console.Write("2. SAYIYI GİRİNİZ: ");
            //number2 = int.Parse(Console.ReadLine());
            //Console.Write("YAPMAK İSTEDİĞİNİZ İŞLEMİ GİRİNİZ (*,/,+,-) ");
            //symbol = char.Parse(Console.ReadLine());

            //switch (symbol)
            //{
            //    case '+': result = number1 + number2;
            //        Console.Write($"Toplama Sonucunuz: {result}"); break;
            //    case '-': result = number1 - number2;
            //        Console.Write($"Çıkarma Sonucunuz: {result}"); break;
            //     case '*': result = number1 * number2;
            //        Console.Write($"Çarpma Sonucunuz: {result}"); break;
            //    case '/': 
            //        if (number2 == 0) 
            //        { 
            //            Console.WriteLine("BİR SAYI SIFIRA BÖLÜNEMEZ!"); 
            //        }
            //    else 
            //        { 
            //            result = number1 / number2;
            //            Console.Write($"Bölme Sonucunuz: {result}");
            //        } 
            //        break;
            //    default: Console.Write("HATALI SEMBOL GİRDİNİZ!"); break; 


            //}





            #endregion

            #region For Döngüsü ile karar yapıları
            //Döngünler 1+2+3+4+5+6
            //3+3=6+4=10+5=15+5=20
            //For(x;y;z)
            //x:başlangıç
            //y:bitiş
            //z:artış-azalış

            //int i;
            //for (i = 1; i <= 15; i++)
            //{
            //    Console.WriteLine("Hasan Çoraklık");
            //}




            //for (i = 9; i<=90;i-=5)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.Write("LÜTFEN EKRANA YAZILMASINI İSTEDİĞİNİZ ADETİ GİRİN: ");
            //int finishValue= int.Parse(Console.ReadLine());
            //for (int i = 1; i <= finishValue; i++)
            //{ Console.WriteLine("HASAN Ç");
            //}





            //for (int i = 1; i <= 100; i++)
            //{
            //    if (i % 5 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //int totalValue = 0;
            //for (int i = 1; i<56; i++)
            //{
            //    if (i % 2 == 0)
            //    {

            //        totalValue += i;
            //        Console.WriteLine(i);
            //    }
            //    }
            //Console.WriteLine("-----BU SAYILARIN TOPLAMI-----");
            //Console.WriteLine(totalValue);




            //int count = 0;
            //for (int i=1; i<=50; i++)
            //{ if (i % 7 == 0)
            //    {
            //        count++;
            //        Console.WriteLine(i);

            //    }

            //}
            //Console.WriteLine($"7 ile tam bölünen sayı miktarı: {count}");




            //int bacterium = 1;
            //for (int i=1; i<=24;i++)
            //{
            //    bacterium *= 2;
            //    Console.WriteLine(i + $". Saatte Olan Bakteri Sayısı: { bacterium}");
            //}




            #endregion

            #region While Döngüsü

            //While (şart)
            //{
            //işlemler
            //}

            //int i = 1;
            //while (i<=10)
            //{
            //    Console.WriteLine("Merhaba Döngüler");
            //    i++;
            //}


            //int i = 1;
            //while (i<=10)
            //{
            //    if (i%3 ==0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    i++;
            //}



            //int i = 1;
            //int sum = 0;

            //while (i<=10)
            //{
            //    sum += i;
            //    i++;


            //}
            //Console.WriteLine(sum);












            #endregion

            #region Örnek Sınav Sorusu

            // Klavyeden girilen 3 basamıklı sayının basamakları toplamını hesaplayan kodu yazınız
            //int number;
            //do {


            //    Console.Write("3 BASAMAKLI BİR SAYI GİRİNİZ: ");
            //    number = int.Parse(Console.ReadLine());

            //    if (number < 100 ||number >999)
            //    {
            //        Console.WriteLine("HATALI GİRİŞ YAPTINIZ!");
            //    }
            //} while (number < 100 || number > 999)  ;
            //int ones = number % 10;
            //int tens = (number % 100) / 10;
            //int hundreds = number / 100;


            //Console.WriteLine($"{hundreds}-{tens}-{ones}");

            //int sum = ones + tens + hundreds;
            //Console.WriteLine($"Basamaklar Toplamı: {sum}");








            //dik üçgen oluşturma 
            //for (int i = 1; i<=5; i++)
            //{
            //    for (int j=1; j<= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}






            //ters dik üçgen oluşturma
            //for (int i = 5; i >= 1; i--)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}


            int n = 5;
            for (int i = 1; i<= n; i++)
            {
                for (int j = n - 1; j > 0; j--)
                {
                    Console.Write(" ");
                }

                for (int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");

                }
                Console.WriteLine();
            }

            for (int i = n -1; i>=1; i--)
            {
                for (int j = n-1; j>0;j-- )
                {
                    Console.Write(" ");

                }
                for (int k = 1; k<=2 * i - 1;k++)
                {
                    Console.Write("*");
                        
                }
                Console.WriteLine();
            }













            #endregion





            Console.Read();
        }
    }
}
