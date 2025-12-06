Console.WriteLine("Enter the length of name:");
int nameLength = int.Parse(Console.ReadLine());
char[] name = new char[nameLength];

Console.WriteLine("Enter the length of surname:");
int surnameLength = int.Parse(Console.ReadLine());
char[] surname = new char[surnameLength];

for (int i = 0; i < nameLength; i++)
{
    Console.WriteLine("Keep name letter inside of char");
    char characters = char.Parse(Console.ReadLine());
    name[i] = characters;
}

for (int i = 0; i < surnameLength; i++)
{
    Console.WriteLine("Keep surname letter inside of char");
    char characters = char.Parse(Console.ReadLine());
    surname[i] = characters;
}
string fullName = new string(name) + " " + new string(surname);
void combineNames()
{
    Console.WriteLine(fullName);
}

combineNames();