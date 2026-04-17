Ismartphone hpBudi = new IPhone();

Fotografer fotografer = new Fotografer();
fotografer.Kerja(hpBudi);

hpBudi = new Samsung();
fotografer.Kerja(hpBudi);

interface Ismartphone
{
    public void AmbilFoto();
}

class IPhone : Ismartphone
{
    public void AmbilFoto()
    {
        Console.WriteLine("mengaktifkan sensor kamera premium cekrek");
    }
}

class Samsung : Ismartphone
{
    public void AmbilFoto()
    {
        Console.WriteLine("mengaktifkan fitur beauty cekrek");
    }
}

class Fotografer
{
    public void Kerja(Ismartphone hp)
    {
        hp.AmbilFoto();
    }
}