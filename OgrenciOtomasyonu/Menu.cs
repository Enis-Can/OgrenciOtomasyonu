using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrenciOtomasyonu
{
    internal class Menu
    {
        static List<Ogrenci> ogrenciler = new();
        public static void Islemler(ConsoleKey key)
        {
            
            switch (key)
            {
                case ConsoleKey.NumPad1:
                case ConsoleKey.D1:
                    Ekle("ÖĞRENCİ EKLE");
                    break;
                case ConsoleKey.NumPad2:
                case ConsoleKey.D2:
                    Listele("ÖĞRENCİ LİSTESİ");
                    break;
                case ConsoleKey.NumPad3:
                case ConsoleKey.D3:
                    Sil("ÖĞRENCİ SİLME");
                    break;
                case ConsoleKey.NumPad4:
                case ConsoleKey.D4:
                    NotOrtalamasi("ÖĞRENCİLERİN GENEL NOT ORTALAMASI");
                    break;
                case ConsoleKey.NumPad5:
                case ConsoleKey.D5:
                    YasOrtalamasi("ÖĞRENCİLERİN YAŞ ORTALAMASI");
                    break;
                case ConsoleKey.NumPad6:
                case ConsoleKey.D6:
                    OgrenciSayisi("TOPLAM ÖĞRENCİ SAYISI");
                    break;
            }
        }

        private static void OgrenciSayisi(string v)
        {
            BaslikYazdir(v);
            if (ogrenciler.Any())
            {
                AnaMenuyeDon(string.Format("Listede {0} öğrenci kayıtlıdır", ogrenciler.Count));
            }
            else
            {
                AnaMenuyeDon("Listede öğrenci bulunmamaktadır.");
            }
        }

        private static void YasOrtalamasi(string v)
        {
            BaslikYazdir(v);
            if (ogrenciler.Any())
            {
                double yasOrtalamasi = 0;
                foreach (var ogr in ogrenciler)
                {
                    yasOrtalamasi += ogr.Yas;
                }
                yasOrtalamasi /= ogrenciler.Count;
                AnaMenuyeDon(string.Format("{0} öğrencinin yaş ortalaması: {1}", ogrenciler.Count, Math.Round(yasOrtalamasi, 2)));
            }
            else
            {
                AnaMenuyeDon("Listede öğrenci bulunmamaktadır.");
            }
        }

        private static void NotOrtalamasi(string v)
        {
            BaslikYazdir(v);
            if (ogrenciler.Any())
            {
                double genelOrtalama=0;
                foreach (var ogr in ogrenciler)
                {
                    genelOrtalama += ogr.Ortalama;
                }
                genelOrtalama /= ogrenciler.Count;
                AnaMenuyeDon(string.Format("{0} öğrencinin not ortalaması: {1}",ogrenciler.Count,Math.Round(genelOrtalama,2)));
            }
            else
            {
                AnaMenuyeDon("Listede öğrenci bulunmamaktadır.");
            }
        }

        private static void Sil(string v)
        {
            BaslikYazdir(v);
            if (ogrenciler.Any())
            {
                for (int i = 0; i < ogrenciler.Count; i++)
                {
                    ogrenciler[i].Yazdir(i + 1);
                }
                Console.WriteLine();
                int SiraNo = Metodlar.GetInt("Silmek istediğiniz öğrencinin sıra numarasını giriniz: ", 1, ogrenciler.Count);
                int indexNo = SiraNo - 1;
                string silinecek = ogrenciler[indexNo].TamAd;
                Console.WriteLine("{0} isimli öğrenciyi silmek istediğinize emin misin?(e) ",silinecek);
                if(Console.ReadKey().Key == ConsoleKey.E)
                {
                    ogrenciler.RemoveAt(indexNo);
                    AnaMenuyeDon(string.Format("{0} isimli öğrenci listeden silinmiştir.", silinecek));
                }
                else
                {
                    AnaMenuyeDon("Silme işlemi iptal edildi.");
                }

            }
            else
            {
                AnaMenuyeDon("Listede öğrenci bulunmamaktadır.");
            }
        }

        private static void Listele(string v)
        {
            BaslikYazdir(v);
            if (ogrenciler.Any())
            {
                for (int i = 0; i < ogrenciler.Count; i++)
                {
                    ogrenciler[i].Yazdir(i + 1);
                }
                AnaMenuyeDon(string.Format("{0} öğrenci listelenmiştir.", ogrenciler.Count));
            }
            else
            {
                AnaMenuyeDon("Listede öğrenci bulunmamaktadır.");
            }
        }

        private static void Ekle(string v)
        {
            BaslikYazdir(v);
            Ogrenci o = new();
            o.Ad = Metodlar.GetString("Öğrenci Adı: ", 2, 20);
            o.Soyad = Metodlar.GetString("Öğrenci Soyadı: ", 2, 20);
            o.N1 = Metodlar.GetDouble("1. Not: ", 0, 100);
            o.N2 = Metodlar.GetDouble("2. Not: ", 0, 100);
            o.DogumTarihi = Metodlar.GetDateTime("Doğum Tarihi: ", DateTime.Now.AddYears(-40).Year, DateTime.Now.AddYears(-16).Year);
            ogrenciler.Add(o);
            AnaMenuyeDon(string.Format("{0} öğrencisi listeye başarıyla eklendi.", o.TamAd));
        }

        private static void BaslikYazdir(string v)
        {
            Console.Clear();
            Console.WriteLine(v);
            Console.WriteLine("---------------");
            Console.WriteLine();
        }

        private static void AnaMenuyeDon(string v)
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(v);
            Console.WriteLine("Ana menüye dönmek için bir tuşa basınız.");
            Console.ReadKey();
        }
    }
}
