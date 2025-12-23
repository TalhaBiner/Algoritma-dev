namespace AlgoritmaTemelleriOgrenciNotuUygulamaOdevi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Algoritma Temelleri Öğrenci Notu Uygulama Ödevi";

            int ogrenciSayisi = 0;
            while (true)
            {
                try
                {
                    Console.Write("Sınıftaki öğrenci sayısını giriniz: ");
                    ogrenciSayisi = int.Parse(Console.ReadLine());
                    if (ogrenciSayisi > 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Lütfen 0'dan büyük bir sayı giriniz.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Hata: Lütfen geçerli bir sayı giriniz!");
                }
            }

            ulong[] numaralar = new ulong[ogrenciSayisi];
            string[] isimler = new string[ogrenciSayisi];
            string[] soyisimler = new string[ogrenciSayisi];
            double[] vizeNotlari = new double[ogrenciSayisi];
            double[] finalNotlari = new double[ogrenciSayisi];
            double[] ortalamalar = new double[ogrenciSayisi];
            string[] harfNotlari = new string[ogrenciSayisi];

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                Console.WriteLine(" ");
                Console.WriteLine($"--- {i + 1}. Öğrenci Bilgileri ---");

                while (true)
                {
                    try
                    {
                        Console.Write("Öğrenci Numarası: ");
                        numaralar[i] = ulong.Parse(Console.ReadLine());
                        if (numaralar[i] > 0)
                        {
                            break;
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Lütfen sayı formatında giriniz.");

                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Lütfen 0'dan büyük bir sayı giriniz.");

                    }
                }

                Console.Write("Adı: ");
                isimler[i] = Console.ReadLine();

                Console.Write("Soyadı: ");
                soyisimler[i] = Console.ReadLine();



                while (true)
                {
                    try
                    {
                        Console.Write("Vize Notu: ");
                        vizeNotlari[i] = double.Parse(Console.ReadLine());

                        if (vizeNotlari[i] < 0 || vizeNotlari[i] > 100)
                        {
                            Console.WriteLine("Hata: 0-100 arası giriniz.");
                        }
                        else
                        {
                            break;
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Hata: Sayısal değer giriniz.");
                    }
                }

                while (true)
                {
                    try
                    {
                        Console.Write("Final Notu: ");
                        finalNotlari[i] = double.Parse(Console.ReadLine());

                        if (finalNotlari[i] < 0 || finalNotlari[i] > 100)
                        {
                            Console.WriteLine("Hata: 0-100 arası giriniz.");
                        }
                        else
                        {
                            break;
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Hata: Sayısal değer giriniz.");
                    }
                }

                ortalamalar[i] = (vizeNotlari[i] * 0.4) + (finalNotlari[i] * 0.6);


                double ort = ortalamalar[i];
                if (ort >= 85 && ort <= 100) harfNotlari[i] = "AA";
                else if (ort >= 70 && ort < 85) harfNotlari[i] = "BA";
                else if (ort >= 60 && ort < 70) harfNotlari[i] = "BB";
                else if (ort >= 50 && ort < 60) harfNotlari[i] = "CB";
                else if (ort >= 40 && ort < 50) harfNotlari[i] = "CC";
                else if (ort >= 30 && ort < 40) harfNotlari[i] = "DD";
                else if (ort >= 20 && ort < 30) harfNotlari[i] = "DC";
                else if (ort >= 10 && ort < 20) harfNotlari[i] = "FD";
                else harfNotlari[i] = "FF";
            }

            double ortToplam = 0;
            double enYuksek = -1;
            double enDusuk = 1000;

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                ortToplam += ortalamalar[i];

                if (ortalamalar[i] > enYuksek)
                {
                    enYuksek = ortalamalar[i];
                }
                if (ortalamalar[i] < enDusuk)
                {
                    enDusuk = ortalamalar[i];
                }
            }
            double sinifOrt = ortToplam / ogrenciSayisi;

            Console.Clear();

            Console.WriteLine("================================================================================================================");

            Console.WriteLine("| {0,-4} | {1,-17} | {2,-15} | {3,-17} | {4,-10} | {5,-10} | {6,-10} | {7,-4} |",
                "SIRA", "NUMARA", "AD", "SOYAD", "VIZE", "FINAL", "ORT", "HARF");

            Console.WriteLine("================================================================================================================");

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                Console.WriteLine("| {0,-4} | {1,-17} | {2,-15} | {3,-17} | {4,-10} | {5,-10} | {6,-10} | {7,-4} |",
                    (i + 1), numaralar[i], isimler[i], soyisimler[i], vizeNotlari[i], finalNotlari[i], ortalamalar[i], harfNotlari[i]);
            }

            Console.WriteLine("================================================================================================================");

            Console.WriteLine(" ");
            Console.WriteLine(" ");
            Console.WriteLine("*** SINIF İSTATİSTİKLERİ ***");
            Console.WriteLine($"Sınıf Ortalaması           : {sinifOrt:F2}");
            Console.WriteLine($"En Yüksek Ortalama Notu    : {enYuksek:F2}");
            Console.WriteLine($"En Düşük Ortalama Notu     : {enDusuk:F2}");



        }
    }
}