
using System.Text;

string sentence;

sentence = "I can watch my favourite film time and time again";
Console.WriteLine(sentence.Substring(32,2)+ sentence.Substring(35,2)) ;



int asciivalue;
char singlechar;
string encrypted="";
string word;
int key ;


Console.WriteLine("Do you want to encrypt or decode?");
Console.WriteLine("1 or 2");
int choice = int.Parse(Console.ReadLine());
switch (choice)
{
    case 1:
        Encrypt();
        break;
    case 2:
        Decoder();
        break;
    default:
        Console.WriteLine("ENCRYPT");
        Encrypt();

}
static void Encrypt();
{
    Console.WriteLine("Give me a word");
    word = Console.ReadLine();

    Console.WriteLine("what key do you want?");
    key = int.Parse(Console.ReadLine());

    for (int i = 0; i < word.Length; i++)
    {
        asciivalue = (int)word[i];
        asciivalue = asciivalue + key;
        singlechar = (char)asciivalue;
        encrypted = encrypted + singlechar;
    }
    Console.WriteLine("Your encryted word is " + encrypted);
}
static void Decode();
{
    Console.WriteLine("Give me a word");
    word = Console.ReadLine();

    Console.WriteLine("what key do you want?");
    key = int.Parse(Console.ReadLine());

    for (int i = 0; i < word.Length; i++)
    {
        asciivalue = (int)word[i];
        asciivalue = asciivalue + key;
        singlechar = (char)asciivalue;
        encrypted = encrypted + singlechar;
    }
    Console.WriteLine("Your encryted word is " + encrypted);
}
