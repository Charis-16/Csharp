int number1;
int number2;
int result1;
int result2;

Console.WriteLine("Input a number");
number1 = int.Parse(Console.ReadLine());

Console.WriteLine("Input a second number");
number2 = int.Parse(Console.ReadLine());

if (number1>number2)
{
    result1 = number1 + number2;
    Console.WriteLine("The total is " + result1);
}
else
{
    result2 = number1 * number2;
    Console.WriteLine("Your result is " + result2);
}
Console.ReadKey();

int number3;
int number4;
int result3;
int result4;

Console.WriteLine("Input a number");
number3 = int.Parse(Console.ReadLine());

Console.WriteLine("Input a second number");
number4 = int.Parse(Console.ReadLine());

if (number3 > number4)
{
    result3 = number4 + number3;
    Console.WriteLine("The total is " + result3);
}
else
{
    result4 = number4 - number3;
    Console.WriteLine("Your result is " + result4);
}
Console.ReadKey();


int score;
Console.WriteLine("What is the score");
score = Int32.Parse(Console.ReadLine());  
if(score>=80)
{ Console.WriteLine("your garde is A"); }
else if (score >= 70 && score<80)
{ Console.WriteLine("your garde is B"); }
else if (score >= 60 && score<70)
{ Console.WriteLine("your garde is C"); }
else if (score >= 50 && score<60)
{ Console.WriteLine("your garde is D"); }
else if (score >= 40 && score<50)
{ Console.WriteLine("your garde is E"); }
else
{
    Console.WriteLine("you failed");
}
Console.ReadKey();
