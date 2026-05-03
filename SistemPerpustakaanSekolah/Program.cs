using System.Runtime.ExceptionServices;

//kelas Item
class Item
{
    public string judul;
    public int tahun;

    public Item(string judul, int tahun)
    {  this.judul = judul; 
       this.tahun = tahun;
    }
    public virtual void Deskripsi()
    { Console.WriteLine("Item: " + judul + 
        " (" + tahun + ")");}

    public void InfoItem()
    { 
        Console.WriteLine("Judul : " + judul);
        Console.WriteLine("Tahun : " + tahun);
    }
}

//Kelas Buku
class Buku : Item
{
    public string penulis;
    public Buku(string judul, int tahun, string penulis) : base(judul, tahun)
    { 
        this.penulis = penulis;
    }
    public override void Deskripsi()
    {
        Console.WriteLine("Buku :" + judul +
            " Penulis: " + penulis + 
            " Tahun: " + tahun);
    }
    public void CekPenulis()
    {
        Console.WriteLine("Penulis: " + penulis);
    }
}

//Kelas Majalah
class Majalah : Item
{
    public int edisi;
    public Majalah(string judul, int tahun, int edisi)
        : base(judul, tahun)
    {
        this.edisi = edisi;
    }

    public override void Deskripsi()
    {
        Console.WriteLine("Majalah: " + judul +
                          "  Tahun: " + tahun +
                          "  Edisi: " + edisi);
    }
     public void InfoEdisi()
    {
        Console.WriteLine("Edisi majalah: " + edisi);
    }
}

//Kelas Novel dan Komik
class Novel : Buku
{
    public Novel(string judul, int tahun, string penulis)
        : base (judul, tahun, penulis) { }
    public override void Deskripsi()
    {
        Console.WriteLine("Novel : " + judul +
                          " Penulis: " + penulis + 
                          " Tahun: " + tahun);
    }
    // Method Novel
    public void BacaSinopsis()
    {
        Console.WriteLine("Membaca sinopsis novel: "
            + judul);
    }
}

//CLASS KOMIK-mewarisi Buku
class Komik : Buku
{
    public Komik(string judul, int tahun, string penulis)
        : base(judul, tahun, penulis) { }
    public override void Deskripsi()
    {
        Console.WriteLine("Komik : " + judul +
                          " Tahun: " + tahun +
                          " Penulis: " + penulis);
    }

    //Method khusus Komik
    public void TampilkanIlustrasi()
    {
        Console.WriteLine("Menampilkan ilustrasi komik: "
            + judul);
    }
}

//Kelas Majalah Anak dan Majalah Teknologi
//CLASS MAJALAH ANAK
class MajalahAnak : Majalah
{
    public MajalahAnak(string judul, int tahun, int edisi)
        : base(judul, tahun, edisi) { }
    public override void Deskripsi()
    {
        Console.WriteLine("Majalah Anak     : " + judul +
                          "  Tahun: " + tahun +
                           "  Edisi: " + edisi);
    }
    //method majalah anak
    public void KategoriAnak()
    {
        Console.WriteLine("Kategori: Majalah Anak-anak" + 
                          "\nJudul: " + judul);
    }
}

//CLASS MAJALAH TEKNOLOGI
class MajalahTeknologi : Majalah
{
    public MajalahTeknologi(string judul, int tahun, int edisi)
        : base(judul, tahun, edisi) { }
    public override void Deskripsi()
    {
        Console.WriteLine("Majalah Teknologi: " + judul + 
            "  Tahun: " + tahun +
             "  Edisi: " + edisi);
    }
    public void TopikTeknologi()
    {
        Console.WriteLine("Topik teknologi terkini: "
            + judul);
    }
}

//CLASS PERPUSTAKAAN
class Perpustakaan
{
    public List<Item> daftarItem = new List<Item>();

    public void TambahItem(Item item)
    {
        daftarItem.Add(item);
        Console.WriteLine("✓ Berhasil ditambahkan: " + item.judul);
    }

    public void DaftarItem()
    {
        Console.WriteLine("\n=============================================");
        Console.WriteLine("         DAFTAR KOLEKSI PERPUSTAKAAN         ");
        Console.WriteLine("=============================================");
        foreach (Item item in daftarItem)
        {
            item.Deskripsi();
        }
        Console.WriteLine("=============================================\n");
    }
}


class Program
{
    static void Main(string[] args)
    {
        // a. Buat objek perpustakaan
        
        Perpustakaan perpustakaan = new Perpustakaan();

        // b. Buat beberapa objek item
        Novel novel1 = new Novel("Bumi Manusia", 1980, "Pramoedya Ananta Toer");
        Komik komik1 = new Komik("Si Juki", 2011, "Faza Meonk");
        Majalah majalah1 = new Majalah("National Geographic", 2023, 10 );
        MajalahAnak majalahAnak1 = new MajalahAnak("Bobo", 2023, 5);
        MajalahTeknologi majalahTeknologi1 = new MajalahTeknologi("Chip", 2023, 3);

        //c. Tambahkan ke perpustakaan
        Console.WriteLine("=========MENAMBAHKAN ITEM KE PERPUSTAKAAN=========");
        perpustakaan.TambahItem(novel1);
        perpustakaan.TambahItem(komik1);
        perpustakaan.TambahItem(majalah1);
        perpustakaan.TambahItem(majalahAnak1); 
        perpustakaan.TambahItem(majalahTeknologi1);

        perpustakaan.DaftarItem();
        Console.WriteLine("========= DEMONSTRASI POLYMORPHISM ==========");
        Item item1 = new Novel("Bumi Manusia", 1980, "Pramoedya Ananta Toer");
        Item item2 = new Komik("Si Juki", 2011, "Faza Meonk");
        Item item3 = new MajalahTeknologi("Chip", 2023, 3);

        item1.Deskripsi(); // milik Novel
        item2.Deskripsi(); // milik Komik
        item3.Deskripsi(); // milik MajalahTeknologi
        Console.WriteLine();


        Console.WriteLine("=============== METHOD KHUSUS ===============");
        Console.WriteLine("\n-- Novel --");
        novel1.BacaSinopsis();
        novel1.CekPenulis();
        novel1.InfoItem();

        Console.WriteLine("\n-- Komik --");
        komik1.TampilkanIlustrasi();
        komik1.CekPenulis();

        Console.WriteLine("\n-- Majalah --");
        majalah1.InfoEdisi();

        Console.WriteLine("\n-- Majalah Anak --");
        majalahAnak1.KategoriAnak();
        majalahAnak1.InfoEdisi();

        Console.WriteLine("\n-- Majalah Teknologi --");
        majalahTeknologi1.TopikTeknologi();
        majalahTeknologi1.InfoEdisi();

        Console.WriteLine("\n========================================");
        Console.WriteLine("           PROGRAM SELESAI              ");
        Console.WriteLine("========================================");
    }
}










