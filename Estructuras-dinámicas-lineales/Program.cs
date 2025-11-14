using Estructuras_dinámicas_lineales.Clases;

class Program
{
    static void Main(string[] args)
    {
        PlayList playlist = new PlayList();

        playlist.AddList(new Song { Title = "Dejau", Artist = "Rauw Alejando", DurationInSeconds = 200 });
        playlist.AddList(new Song { Title = "Tus vas Sin", Artist = "Reels B", DurationInSeconds = 180 });
        playlist.AddList(new Song { Title = "La plena", Artist = "WSound", DurationInSeconds = 220 });

        Console.WriteLine("NEXT: " + playlist.Next().Title);
        Console.WriteLine("NEXT: " + playlist.Next().Title);
        Console.WriteLine("PREV: " + playlist.Prev().Title);

        playlist.Shuffle(45);
        Console.WriteLine("JSON: " + playlist.ExportJson());
    }
}