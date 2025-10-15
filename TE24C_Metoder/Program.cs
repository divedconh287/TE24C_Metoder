// metoder är kod som andra skrivit så att vi kan skriva kod som programmet/C# kan läsa & köra
Console.WriteLine("Hello, World!");
// skriver text
string name = Console.ReadLine();
// pausar & väntar på enter & allt innan enter sparas 
// det inom paranteser kallas parameter
// void betyder att den inte kommer returnerna ngt som writeline olikt readline
int i = Random.Shared.Next(10, 20);
// tar emot två parametrar, returnerar alltid en int, heltal, om bara skriv 100 så blir det maxvärdet och 0 min värdet
Console.Clear();
// rensar consolen, kan vara användbart om man vill se endast en fråga i en frågesport tex (då clearar man innan frågan kommer)

// Micke ritar hund på tavlan, nämnd metod
// matar "lorem" till hunden (WriteLine)
// man kan fånga upp det hunden returnerar med en variabel 

static void Hello(string name)

{
    Console.WriteLine($"Hello {name}");
}
// skapar egen metod "isolerar metod som en extra, har inte tillgång till ngt utanför, inga variabler, det är en lokal metod
// void betyder ingen data
// helst nämnd stor bokstav, inga siffror i början
// nu kan man använda den här hello'en istället för den första Writeline

static int gimmenumber()
{
    string s = Console.ReadLine();
    int t = 0;
    int.TryParse(s, out t);

    return t;
}

// ett fel alla kommer göra:

Eternal();

static void Eternal()
{
    Console.WriteLine("hello");
    Always();
}

// samma saker, de anropar varandra, kommer inte ta slut

static void Always()
{
    Eternal();
}

// likt inception, går in i varandras drömmar eller nåt, hoppar inte bara ned till nästa kod utan pausar och går in i en ny körning, djupare och djupare, pausar nuvarande och skapar en kopia att gå till, vilket crashar ALLT
