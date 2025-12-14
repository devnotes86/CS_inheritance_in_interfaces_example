namespace CS_inheritance_in_interfaces_example.Services;

public interface IArtistService
{
   void SignAuthograph()
   {
      Console.WriteLine("Signing autograph from IArtistService interface (default implementation)");
   }
}