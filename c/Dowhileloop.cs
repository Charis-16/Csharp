int sum = 0;
int n = 0;

do
{
    n = n + 1;
    sum = sum + n;
}
while (n<10);
Console.WriteLine( sum);
Console.ReadKey();




int lengthA, lengthB, lengthC;
char Finish = 'n';
do
{

    Console.Clear();
    Console.WriteLine("Enter the first side: ");
    lengthA = int.Parse(Console.ReadLine());
    Console.WriteLine("Enter the second side: ");
    lengthB = int.Parse(Console.ReadLine());
    Console.WriteLine("Enter the third side: ");
    lengthC = int.Parse(Console.ReadLine());

    if (lengthA < lengthB + lengthC && lengthB < lengthA + lengthC && lengthC < lengthB + lengthA)
        Console.WriteLine("It's a triangle");
    else
        Console.WriteLine("It's not a traingle");

    Console.WriteLine("Do you want to have another go? y or n ");
    Finish = char.Parse(Console.ReadLine());
}
while (Finish != 'n');


Console.ReadKey();
