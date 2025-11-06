int attemptCount = 0;
const string login = "admin";
const string password = "pass123";

while (attemptCount < 3)
{
    Console.WriteLine("Podaj login:");
    string logowanieLogin = Console.ReadLine();
    Console.WriteLine("Podaj hasło:");
    string logowaniePassword = Console.ReadLine();
    if (logowanieLogin != login || logowaniePassword != password)
    {
        attemptCount++;
        Console.WriteLine("Podano nieprawidłowy login lub hasło. Pozostałych prób: " + (3 - attemptCount));
    }
    else
        break;
}
if(attemptCount == 3)
{
    Console.WriteLine("Konto zablokowane");
}
else
{
    Console.WriteLine("Zalogowano. Udało się zalogować po "+attemptCount+" nieudanych próbach.");
}