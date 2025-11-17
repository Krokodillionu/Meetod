using System;

internal class Program
{
    private static void Main(string[] args)
    {
        NewMessage();
        List<string> ostunimekiri = new List<string>();
        Console.WriteLine("Sisesta oma tänane poeskäigunimekiri");
        string kasutajasisestus = "";
        // meetodi väljakutse
        GetUserInput(kasutajasisestus, ostunimekiri);
        Console.WriteLine("See on sinu nimekiri: \n");
        foreach (var söök in ostunimekiri)
        {
            Console.WriteLine($"-*- {söök}");
        }
        GetUserInput(kasutajasisestus, ostunimekiri);
    }

    static List<string> GetUserInput(string kasutajasisestus, List<string> ostunimekiri)
    {
        while (kasutajasisestus == "")
        {
            Console.WriteLine("Palun järgmine ost ostunimekirja, kirjuta \"rohkem pole\" et lõpetada:");
            kasutajasisestus = Console.ReadLine();
            if (kasutajasisestus == "rohkem pole")
            {
                break;
            }
            ostunimekiri.Add(kasutajasisestus);
            kasutajasisestus = "";
        }
        return ostunimekiri;

    }
    // static - staatiline selles klassis
    // private- meetod on saadaval ainult selles klassis
    // public - meetod on saadaval ükskõik millises klassis
    // protected - meetod on saadaval ainult seal klassis, või testes klassides mis pärib selle klassi andmed
    // internal - on saadaval ainult iseenda sees
    static void NewMessage()
    {
        Console.WriteLine("NewMessage");
    }

    private stativ void Main(string[] args)

Console.WriteLine("Kas sa soovid münti visata, või täringut veeretada?");
string müntVõiTäring = Console.ReadLine();

if (müntVõiTäring == "münt")

{ Console.WriteLine(müntVõiTäring(juhuarv));
    else if (müntVõiTäring == "täring")
}
Console.WriteLine(müntVõiTäring(juhuarv));
else
{
    Console.WriteLine("valikut ei ole");


    public static string Münt(Random juhuarv)
{
    int mündivise = juhuarv.Next(1, 2);
    if (mündivise == 1)
    { return "kull"; }
    else
    { return "kiri"; }
}



 public static int Täring(Random juhuarv)
{

    int täringuvise = juhuarv.Next(1, 6);
    return täringuvise;
}






    