using Csharp_Final;

try
{
    UserInterface.HomePage();
}
catch (Exception ex)
{
    Console.WriteLine("\n\nSomething went wrong :( \n");
    Console.WriteLine($"Error: {ex.Message}");
}