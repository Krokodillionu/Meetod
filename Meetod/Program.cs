internal class Program
{
    private static void Main(string[] args)
    {
        List<string> ostunimekiri = new List<string>();
        Console.WriteLine("Sisesta oma tänane poeskäigunimekiri");
        string kasutajasisestus = "";
        while (kasutajasisestus == "")
        {
            Console.WriteLine("Palun järgmine ost ostunimekirja, kirjuta \"nüüd on kõik\" et lõpetada:");
           kasutajasisestus = Console.ReadLine();
            if (kasutajasisestus == "nüüd on kõik")
            {
                break;
            }
            ostunimekiri.Add(kasutajasisestus);
            kasutajasisestus = "";
        }
        Console.WriteLine("See on sinu nimekiri");
         foreach (var söök in ostunimekiri)
        {
            Console.WriteLine($"-*- {söök}");
        }
    }
}