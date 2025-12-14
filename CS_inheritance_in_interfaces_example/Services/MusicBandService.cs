namespace CS_inheritance_in_interfaces_example.Services;

public class MusicBandService : IMusicBandService
{
    private string BandName;
    public MusicBandService(string bandName)
    {
        BandName = bandName;
    }

    public void SignAuthograph()
    {
        Console.WriteLine("Signing autograph from MusicBandService");
    }

    public void PlayConcert()
    {
        Console.WriteLine($"{BandName} is Playing concert");
    }

    public void RecordAlbum()
    {
        Console.WriteLine($"{BandName} is Recording album");
    }
 
}