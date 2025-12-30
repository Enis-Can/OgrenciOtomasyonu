
// ÖĞRENCİ KAYIT OTOMASYONU
// 1- Öğrenci Ekle
// 2- Öğrencileri Listele
// 3- Öğrenci Sil
// 4- Öğrencilerin Genel Not Ortalaması
// 5- Öğrencilerin Yaş Ortalaması
// 6- Öğrenci Sayısı
// 0- Çıkış

#region Ogrenci-Metodlar
// Ad               => string
// Soyad            => string
// N1               => double
// N2               => double
// DogumTarihi      => DateTime

// min: 2 karakter, max 15 karakter
// min: 2 karakter, max 15 karakter
// double => girilen değer double mı, 0, 100
// double => girilen değer double mı, 0, 100
// girilen değer DateTime tipinde mi, 16, 40
// int => girilen değer int'mi, 1 ile listedeki kişi sayısı
#endregion



using OgrenciOtomasyonu;

ConsoleKey cevap;
do
{
    Console.Clear();
    Console.WriteLine("ÖĞRENCİ KAYIT OTOMASYONU");
    Console.WriteLine("------------------------");
    Console.WriteLine("1- Öğrenci Ekle");
    Console.WriteLine("2- Öğrencileri Listele");
    Console.WriteLine("3- Öğrenci Sil");
    Console.WriteLine("4- Öğrencilerin Genel Not Ortalaması");
    Console.WriteLine("5- Öğrencilerin Yaş Ortalaması");
    Console.WriteLine("6- Öğrenci Sayısı");
    Console.WriteLine("0- Çıkış");
    Console.WriteLine();
    Console.Write("Hangi işlemi yapmak istersiniz? ");
    cevap = Console.ReadKey().Key;
    Menu.Islemler(cevap);
}
while (cevap != ConsoleKey.NumPad0 && cevap != ConsoleKey.D0);

Console.Clear();
Console.WriteLine("Programı kullandığınız için teşekkür ederiz.");
Console.WriteLine("Kapatmak için bir tuşa basınız.");


Console.ReadKey();
