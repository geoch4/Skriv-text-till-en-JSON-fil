using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace Skriv_text_till_en_JSON_fil
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Fråga användaren om namn
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();   // Sparar det användaren skrev

            // Fråga användaren om ålder
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine()); // Konverterar till int

            //  Skapa ett User-objekt
            User user = new User
            {
                Name = name,     // Fyller i namnet
                Age = age        // Fyller i åldern
            };

            // Konvertera objektet till JSON-string
            string json = JsonSerializer.Serialize(user, new JsonSerializerOptions
            {
                WriteIndented = true   // Gör JSON-filen snygg & formaterad
            });

            // Spara JSON-stringen i en fil som heter user.json
            File.WriteAllText("user.json", json);

            // 6. Bekräftelse
            Console.WriteLine("User data saved to user.json!");



            //EXTRA

            //detta lägger vi in för att veta den exakta vägen om var filen ligger
            string path = Path.GetFullPath("user.json");
            File.WriteAllText(path, json);
            Console.WriteLine("Saved to: " + path);

            //detta lägger vi om vi vill att filen ALLTID sparas i projektmappen (istället för bin-mappen)
            string projectFolder = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string fullPath = Path.Combine(projectFolder, "user.json");

            File.WriteAllText(fullPath, json);
        }
        
    }
}
    
//1.Skriv text till en JSON-fil
//Be användaren skriva sitt namn och ålder, och spara det i en JSON-fil (user.json).
// 💡 Tips: använd JsonSerializer.Serialize() och File.WriteAllText().

