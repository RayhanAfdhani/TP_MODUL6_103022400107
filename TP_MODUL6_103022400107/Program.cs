using System;

class SayaMusicTrack
{
    Random random = new Random();
    private int id;
    private string playCount;
    private string title;

    public SayaMusicTrack(string title)
    {
        if (string.IsNullOrEmpty(title))
        {
            throw new Exception("Title tidak boleh kosong.");
        }

        if (title.Length > 100)
        {
            throw new Exception("Title tidak boleh lebih dari 100 karakter.");
        }

        string placeholder = "";
        for (int i = 0; i < 5; i++)
        {
            placeholder += random.Next(10);
        }
        id = int.Parse(placeholder);

        this.playCount = "0";
        this.title = title;
    }

    public void IncreasePlayCount(int count)
    {
        if (count > 10000000)
        {
            throw new Exception("Jumlah count tidak boleh lebih dari 10.000.000");
        }

        checked
        {
            int currentPlayCount = int.Parse(this.playCount);
            int addedPlayCount = currentPlayCount + count;
            this.playCount = addedPlayCount.ToString();
        }
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("ID: " + this.id);
        Console.WriteLine("Play Count: " + this.playCount);
        Console.WriteLine("Title: " + this.title);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        {
            SayaMusicTrack track1 = new SayaMusicTrack("Shape of My Heart");
            track1.IncreasePlayCount(12360000);
            track1.PrintTrackDetails();

            Console.WriteLine();

            SayaMusicTrack track2 = new SayaMusicTrack("Multo");
            track2.IncreasePlayCount(564000000);
            track2.PrintTrackDetails();
        }
    }
}