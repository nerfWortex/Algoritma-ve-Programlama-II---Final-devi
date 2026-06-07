namespace Algoritma_ve_Programlama_II_Final_Odevi
{//Ömer Asaf BAYBURT 253908067
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=================================================");
                Console.WriteLine("       KAMPÜS HARCAMA TAKİP SİSTEMİ MENÜSÜ       ");
                Console.WriteLine("=================================================");
                Console.WriteLine("1. Yeni Harcama Ekle");
                Console.WriteLine("2. Tüm Harcamaları Listele");
                Console.WriteLine("3. Kategoriye Göre Listele");
                Console.WriteLine("4. Toplam Harcamayı Hesapla");
                Console.WriteLine("5. Ortalama Harcamayı Hesapla");
                Console.WriteLine("6. En Yüksek Tutarlı Harcamayı Bul (Recursive)");
                Console.WriteLine("7. Kategori Bazlı Rapor (Histogram)");
                Console.WriteLine("8. Gün Bazlı Rapor (Histogram)");
                Console.WriteLine("9. Harcamaları Tutara Göre Sırala (Bubble Sort)");
                Console.WriteLine("10. Harcama Ara (Linear / Binary)");
                Console.WriteLine("11. Toplam Kayıt Sayısını Hesapla");
                Console.WriteLine("0. Çıkış");
                Console.WriteLine("=================================================");
                Console.Write("Lütfen yapmak istediğiniz işlemi seçiniz: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    YeniHarcamaEkle();
                }
                else if (secim == "2")
                {
                    HarcamalariListele();
                }
                else if (secim == "3")
                {
                    KategoriyeGoreListele();
                }
                else if (secim == "4")
                {
                    ToplamHarcamayiHesapla();
                }
                else if (secim == "5")
                {
                    OrtalamaHarcamayiHesapla();
                }
                else if (secim == "6")
                {
                    EnYuksekHarcamayiBul();
                }
                else if (secim == "7")
                {
                    KategoriBazliRapor();
                }
                else if (secim == "8")
                {
                    GunBazliRapor();
                }
                else if (secim == "9")
                {
                    TutaraGoreSirala();
                }
                else if (secim == "10") // 10. Seçenek Alt Menüsü
                {
                    Console.WriteLine("\n--- ARAMA YÖNTEMİNİ SEÇİNİZ ---");
                    Console.WriteLine("1. Doğrusal Arama (Linear Search)");
                    Console.WriteLine("2. İkili Arama (Binary Search)");
                    Console.Write("Seçiminiz: ");
                    string aramaSecimi = Console.ReadLine();

                    if (aramaSecimi == "1")
                    {
                        HarcamaAraLinear();
                    }
                    else if (aramaSecimi == "2")
                    {
                        HarcamaAraBinary();
                    }
                    else
                    {
                        Console.WriteLine("Hatalı seçim yaptınız. Ana menüye dönülüyor.");
                    }
                }
                else if (secim == "11") // 11. Seçenek: Kayıt Sayısı
                {
                    ToplamKayitSayisiniHesapla();
                }
                else if (secim == "0")
                {
                    Console.WriteLine("\nProgramdan çıkılıyor.");
                    break;
                }
                else
                {
                    Console.WriteLine("\nHatalı seçim! Lütfen menüdeki numaralardan birini giriniz.");
                }
            }
        }

        // 1. MADDE: Yeni Harcama Ekle
        static void YeniHarcamaEkle()
        {
            Console.WriteLine("\n--- YENİ HARCAMA EKLE ---");

            Console.Write("Harcama Adı (örn. Tost): ");
            string harcamaAdi = Console.ReadLine();

            Console.Write("Kategori (örn. Kantin, Yemekhane): ");
            string kategori = Console.ReadLine();

            int tutar;
            while (true)
            {
                Console.Write("Tutar (TL): ");
                string girilenTutar = Console.ReadLine();
                if (int.TryParse(girilenTutar, out tutar) == true) break;
                Console.WriteLine("Hata: Lütfen geçerli bir tam sayı giriniz!");
            }

            int gun;
            while (true)
            {
                Console.Write("Gün Numarası (örn. 1, 2): ");
                string girilenGun = Console.ReadLine();
                if (int.TryParse(girilenGun, out gun) == true) break;
                Console.WriteLine("Hata: Lütfen geçerli bir tam sayı giriniz!");
            }

            try
            {
                string eklenecekSatir = harcamaAdi + "," + kategori + "," + tutar + "," + gun + "\n";
                File.AppendAllText("harcamalar.csv", eklenecekSatir);
                Console.WriteLine("\nHarcama başarıyla eklendi!");
            }
            catch
            {
                Console.WriteLine("Hata: Dosyaya yazılırken bir problem oluştu.");
            }
        }

        // 2. MADDE: Tüm Harcamaları Listele
        static void HarcamalariListele()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false)
                {
                    Console.WriteLine("Sistemde henüz kayıtlı bir harcama bulunamadı.");
                    return;
                }

                string[] satirlar = File.ReadAllLines("harcamalar.csv");

                if (satirlar.Length == 0)
                {
                    Console.WriteLine("Kayıtlı harcama bulunmuyor. Dosya boş.");
                    return;
                }

                Console.WriteLine("\n--- KAYITLI TÜM HARCAMALAR ---");
                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] parcalar = satirlar[i].Split(',');
                    if (parcalar.Length == 4)
                    {
                        Console.WriteLine("Harcama: " + parcalar[0] + " | Kategori: " + parcalar[1] + " | Tutar: " + parcalar[2] + " TL | Gün: " + parcalar[3]);
                    }
                }
            }
            catch
            {
                Console.WriteLine("\nHata: Harcamalar listelenirken bir sorun oluştu.");
            }
        }

        // 3. MADDE: Kategoriye Göre Listele
        static void KategoriyeGoreListele()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false)
                {
                    Console.WriteLine("Sistemde henüz kayıtlı bir harcama bulunamadı.");
                    return;
                }

                Console.Write("\nListelemek istediğiniz kategoriyi giriniz: ");
                string arananKategori = Console.ReadLine();

                string[] satirlar = File.ReadAllLines("harcamalar.csv");
                bool bulunduMu = false;

                Console.WriteLine("\n--- " + arananKategori.ToUpper() + " KATEGORİSİ ---");
                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] parcalar = satirlar[i].Split(',');
                    if (parcalar.Length == 4)
                    {
                        if (parcalar[1].Trim().ToLower() == arananKategori.Trim().ToLower())
                        {
                            Console.WriteLine("Harcama: " + parcalar[0] + " | Tutar: " + parcalar[2] + " TL | Gün: " + parcalar[3]);
                            bulunduMu = true;
                        }
                    }
                }

                if (bulunduMu == false) Console.WriteLine("Bu kategoriye ait harcama bulunamadı.");
            }
            catch
            {
                Console.WriteLine("Hata: Kategori listelemesi yapılırken bir sorun oluştu.");
            }
        }

        // 4. MADDE: Toplam Harcamayı Hesapla
        static void ToplamHarcamayiHesapla()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false)
                {
                    Console.WriteLine("Toplam Harcama: 0 TL");
                    return;
                }

                string[] satirlar = File.ReadAllLines("harcamalar.csv");
                int toplam = 0;

                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] parcalar = satirlar[i].Split(',');
                    if (parcalar.Length == 4)
                    {
                        int tutar;
                        if (int.TryParse(parcalar[2], out tutar) == true)
                        {
                            toplam = toplam + tutar;
                        }
                    }
                }
                Console.WriteLine("\nSistemdeki toplam harcama tutarı: " + toplam + " TL");
            }
            catch
            {
                Console.WriteLine("Hata: Hesaplama işlemi başarısız.");
            }
        }

        // 5. MADDE: Ortalama Harcamayı Hesapla
        static void OrtalamaHarcamayiHesapla()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false)
                {
                    Console.WriteLine("Ortalama Harcama: 0 TL");
                    return;
                }

                string[] satirlar = File.ReadAllLines("harcamalar.csv");
                int toplam = 0;
                int kayitSayisi = 0;

                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] parcalar = satirlar[i].Split(',');
                    if (parcalar.Length == 4)
                    {
                        int tutar;
                        if (int.TryParse(parcalar[2], out tutar) == true)
                        {
                            toplam = toplam + tutar;
                            kayitSayisi++;
                        }
                    }
                }

                if (kayitSayisi > 0)
                {
                    double ortalama = (double)toplam / kayitSayisi;
                    Console.WriteLine("\nOrtalama Harcama Tutarı: " + ortalama.ToString("F2") + " TL (Toplam Kayıt: " + kayitSayisi + ")");
                }
                else
                {
                    Console.WriteLine("Hesaplanacak geçerli kayıt bulunamadı.");
                }
            }
            catch
            {
                Console.WriteLine("Hata: Hesaplama işlemi başarısız.");
            }
        }

        // 6. MADDE: En Yüksek Tutarlı Harcamayı Bul (Recursive)
        static void EnYuksekHarcamayiBul()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false)
                {
                    Console.WriteLine("Sistemde henüz kayıtlı bir harcama bulunamadı.");
                    return;
                }

                string[] satirlar = File.ReadAllLines("harcamalar.csv");
                if (satirlar.Length == 0) return;

                EnYuksekBulRecursive(satirlar, 0, -1, "");
            }
            catch
            {
                Console.WriteLine("Hata: Bulunamadı.");
            }
        }

        static void EnYuksekBulRecursive(string[] satirlar, int indeks, int enYuksekTutar, string enYuksekDetay)
        {
            if (indeks == satirlar.Length)
            {
                Console.WriteLine("\n--- EN YÜKSEK TUTARLI HARCAMA (RECURSIVE) ---");
                if (enYuksekTutar == -1) Console.WriteLine("Geçerli kayıt yok.");
                else Console.WriteLine(enYuksekDetay);
                return;
            }

            string[] parcalar = satirlar[indeks].Split(',');
            int mevcutTutar = enYuksekTutar;
            string mevcutDetay = enYuksekDetay;

            if (parcalar.Length == 4)
            {
                int tutar;
                if (int.TryParse(parcalar[2], out tutar) == true && tutar > enYuksekTutar)
                {
                    mevcutTutar = tutar;
                    mevcutDetay = "Harcama: " + parcalar[0] + " | Tutar: " + tutar + " TL | Gün: " + parcalar[3];
                }
            }

            EnYuksekBulRecursive(satirlar, indeks + 1, mevcutTutar, mevcutDetay);
        }

        // 7. MADDE: Kategori Bazlı Toplam Harcama Raporu (Histogram)
        static void KategoriBazliRapor()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false) return;

                string[] kategoriler = { "Yemekhane", "Kantin", "Ulaşım", "Fotokopi", "Kırtasiye" };
                string[] satirlar = File.ReadAllLines("harcamalar.csv");

                Console.WriteLine("\n--- KATEGORİ RAPORU (Her yıldız = 10 TL) ---");

                for (int i = 0; i < kategoriler.Length; i++)
                {
                    string mevcutKategori = kategoriler[i];
                    int kategoriToplam = 0;

                    for (int j = 0; j < satirlar.Length; j++)
                    {
                        string[] parcalar = satirlar[j].Split(',');
                        if (parcalar.Length == 4 && parcalar[1].Trim().ToLower() == mevcutKategori.ToLower())
                        {
                            int tutar;
                            if (int.TryParse(parcalar[2], out tutar) == true) kategoriToplam += tutar;
                        }
                    }

                    Console.WriteLine(mevcutKategori);
                    int yildiz = kategoriToplam / 10;
                    for (int k = 0; k < yildiz; k++) Console.Write("*");
                    Console.WriteLine(" (" + kategoriToplam + " TL)");
                }
            }
            catch { }
        }

        // 8. MADDE: Gün Bazlı Toplam Harcama Raporu (Histogram)
        static void GunBazliRapor()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false) return;
                string[] satirlar = File.ReadAllLines("harcamalar.csv");

                int enBuyukGun = 0;
                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] parcalar = satirlar[i].Split(',');
                    if (parcalar.Length == 4)
                    {
                        int gunNo;
                        if (int.TryParse(parcalar[3], out gunNo) == true && gunNo > enBuyukGun) enBuyukGun = gunNo;
                    }
                }

                Console.WriteLine("\n--- GÜNLÜK RAPOR (Her yıldız = 10 TL) ---");
                for (int g = 1; g <= enBuyukGun; g++)
                {
                    int gunToplam = 0;
                    bool kayitVar = false;

                    for (int i = 0; i < satirlar.Length; i++)
                    {
                        string[] parcalar = satirlar[i].Split(',');
                        if (parcalar.Length == 4)
                        {
                            int gunNo, tutar;
                            if (int.TryParse(parcalar[3], out gunNo) == true && gunNo == g)
                            {
                                if (int.TryParse(parcalar[2], out tutar) == true)
                                {
                                    gunToplam += tutar;
                                    kayitVar = true;
                                }
                            }
                        }
                    }

                    if (kayitVar == true)
                    {
                        Console.WriteLine("Gün " + g);
                        int yildiz = gunToplam / 10;
                        for (int k = 0; k < yildiz; k++) Console.Write("*");
                        Console.WriteLine(" (" + gunToplam + " TL)");
                    }
                }
            }
            catch { }
        }

        // 9. MADDE: Harcamaları Tutara Göre Sırala
        static void TutaraGoreSirala()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false) return;
                string[] satirlar = File.ReadAllLines("harcamalar.csv");

                if (satirlar.Length <= 1) return;

                Console.WriteLine("\n--- TUTARA GÖRE SIRALA (BUBBLE SORT) ---");

                for (int i = 0; i < satirlar.Length - 1; i++)
                {
                    for (int j = 0; j < satirlar.Length - i - 1; j++)
                    {
                        string[] parcalar1 = satirlar[j].Split(',');
                        string[] parcalar2 = satirlar[j + 1].Split(',');

                        int tutar1 = 0; int tutar2 = 0;
                        if (parcalar1.Length == 4) int.TryParse(parcalar1[2], out tutar1);
                        if (parcalar2.Length == 4) int.TryParse(parcalar2[2], out tutar2);

                        if (tutar1 > tutar2)
                        {
                            string gecici = satirlar[j];
                            satirlar[j] = satirlar[j + 1];
                            satirlar[j + 1] = gecici;
                        }
                    }

                    Console.WriteLine("\n>> " + (i + 1) + ". Dış Döngü Adımı:");
                    for (int k = 0; k < satirlar.Length; k++)
                    {
                        string[] p = satirlar[k].Split(',');
                        if (p.Length == 4) Console.WriteLine(p[0] + " - " + p[2] + " TL");
                    }
                }
            }
            catch { }
        }

        // 10. MADDE: Harcama Adına Göre Arama Yap
        // 10.A. MADDE: Linear Search
        static void HarcamaAraLinear()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false) return;

                Console.Write("\n[LINEAR SEARCH] Aranacak harcama: ");
                string arananIsim = Console.ReadLine().Trim().ToLower();

                string[] satirlar = File.ReadAllLines("harcamalar.csv");
                bool bulundu = false;

                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] p = satirlar[i].Split(',');
                    if (p.Length == 4 && p[0].Trim().ToLower() == arananIsim)
                    {
                        Console.WriteLine("Bulundu: " + p[0] + " | " + p[1] + " | " + p[2] + " TL");
                        bulundu = true;
                    }
                }

                if (bulundu == false) Console.WriteLine("Kayıt bulunamadı.");
            }
            catch { }
        }

        // 10.B. MADDE: Binary Search
        static void HarcamaAraBinary()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false) return;

                Console.Write("\n[BINARY SEARCH] Aranacak harcama: ");
                string arananIsim = Console.ReadLine().Trim().ToLower();

                string[] satirlar = File.ReadAllLines("harcamalar.csv");

                for (int i = 0; i < satirlar.Length - 1; i++)
                {
                    for (int j = 0; j < satirlar.Length - i - 1; j++)
                    {
                        string isim1 = satirlar[j].Split(',')[0].Trim().ToLower();
                        string isim2 = satirlar[j + 1].Split(',')[0].Trim().ToLower();

                        if (isim1.CompareTo(isim2) > 0)
                        {
                            string gecici = satirlar[j];
                            satirlar[j] = satirlar[j + 1];
                            satirlar[j + 1] = gecici;
                        }
                    }
                }

                int sol = 0;
                int sag = satirlar.Length - 1;
                bool bulundu = false;

                while (sol <= sag)
                {
                    int orta = sol + (sag - sol) / 2;
                    string mevcutIsim = satirlar[orta].Split(',')[0].Trim().ToLower();

                    int kiyas = mevcutIsim.CompareTo(arananIsim);

                    if (kiyas == 0)
                    {
                        string[] p = satirlar[orta].Split(',');
                        Console.WriteLine("Bulundu: " + p[0] + " | " + p[1] + " | " + p[2] + " TL");
                        bulundu = true;
                        break;
                    }
                    else if (kiyas < 0) sol = orta + 1;
                    else sag = orta - 1;
                }

                if (bulundu == false) Console.WriteLine("Kayıt bulunamadı.");
            }
            catch { }
        }

        // 11. MADDE: Toplam Kayıt Sayısını Hesapla
        static void ToplamKayitSayisiniHesapla()
        {
            try
            {
                if (File.Exists("harcamalar.csv") == false)
                {
                    Console.WriteLine("\nSistemde henüz kayıtlı bir harcama bulunamadı. Toplam Kayıt: 0");
                    return;
                }

                string[] satirlar = File.ReadAllLines("harcamalar.csv");
                int kayitSayisi = 0;

                // Sadece geçerli (4 parçadan oluşan) kayıtları sayıyoruz
                for (int i = 0; i < satirlar.Length; i++)
                {
                    string[] parcalar = satirlar[i].Split(',');
                    if (parcalar.Length == 4)
                    {
                        kayitSayisi++;
                    }
                }

                Console.WriteLine("\n--- KAYIT İSTATİSTİKLERİ ---");
                Console.WriteLine("Sistemdeki toplam geçerli kayıt sayısı: " + kayitSayisi);
            }
            catch
            {
                Console.WriteLine("Hata: Kayıt sayısı hesaplanırken bir sorun oluştu.");
            }
        }
    }
}
//Öğrenci Notu: Elimden geldiğince optimize etmeye, tüm maddeleri eksiksiz ve hatasız şekilde kodlamaya çalıştım. Umarım beklentilerinizi karşılar.

