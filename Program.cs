string nom;
string ville;
string activitePrefere;
string presentationComplete;

Console.WriteLine("Inscrivez votre nom");
nom = Console.ReadLine();
Console.Clear();

Console.WriteLine("Inscrivez votre ville");
ville = Console.ReadLine();
Console.Clear();

Console.WriteLine("Inscrivez votre activitePrefere");
activitePrefere = Console.ReadLine();
Console.Clear();

presentationComplete = "Bonjour! Je m'appelle " + nom + ", j'habite à " + ville + " et mon activité préférée est " + activitePrefere;
Console.WriteLine(presentationComplete);