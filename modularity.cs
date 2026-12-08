
Console.WriteLine();
DisplayMessage();
Console.WriteLine("Message from the top level statements");
DisplayMessage();
Console.ReadKey();


void DisplayMessage()
{
    Console.WriteLine();
    Console.WriteLine("Message from within my DisplayMessage procedure");
}




char Answer;

Console.WriteLine("Welcome to my revision quiz");
Console.WriteLine();
Console.WriteLine("What is the maximum number that can be represented by a 4 bit binary number?");
Console.WriteLine();
Console.WriteLine("A. 7");
Console.WriteLine("B. 15");
Console.WriteLine("C. 8");
Answer = char.Parse(Console.ReadLine());
//switch case to check answer and give corresponding reply
switch (Answer)
{
    case 'A':
    case 'a':
        
        WrongAnswer();

        break;
    case 'B':
    case 'b':
        Goodanswer();
        break;
    case 'C':
    case 'c':
        WrongAnswer();
        break;
    default:
        Displayerror();
        break;
}
Console.ReadKey();

//DisplayError() code
void Displayerror()
{
    Console.WriteLine("Incorrect selection please choose A, B or C as your answer");

}


//GoodAnswer()
void Goodanswer()
{
    Console.WriteLine("You are correct, go to the top of the class" );
}

//WrongAnswer()
void WrongAnswer()
{
    Console.WriteLine("Bad luck, you got the question wrong please try again");
}



//initialises variables
double answer;
int ShortestSide;
int NextShortestSide;
//asks for values
Console.Write("Please enter the length of the shortest side of the right-angled triangle: ");
ShortestSide = int.Parse(Console.ReadLine());
Console.Write("Please enter the length of the next shortest side: ");
NextShortestSide = int.Parse(Console.ReadLine());

answer = hypotenuse(ShortestSide, NextShortestSide);
Console.Write("Length of the hypotenuse = " + answer);
Console.ReadKey();

//funcion tofind hypotenuse
double hypotenuse(int ShortestSide, int NextShortestSide)
{
    return Math.Sqrt(Math.Pow(ShortestSide, 2) + Math.Pow(NextShortestSide, 2));
}






double Celsius;
double Fahrenheit;
double pounds;
double kilograms;
double Centimeter;
double Inches;

Console.WriteLine("Please enter a Celsius value to convert into Fahrenheit");
Celsius = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter a Fahrenheit value to convert into Celsius");
Fahrenheit = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter a Pounds value to convert into Kilogram");
pounds = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter a Kilograms value to convert into Pounds");
kilograms = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter a Centimeter value to convert into Inches");
Centimeter = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter a Centimeter value to convert into Inches");
Inches = double.Parse(Console.ReadLine());
Console.WriteLine("Please enter a Celsius value to convert into Fahrenheit");
Celsius = double.Parse(Console.ReadLine());
Fahrenheit = CelsiusToFahrenheit(Celsius);
Console.WriteLine(Celsius + " Celsius = " + Fahrenheit);
Console.ReadKey();


double CelsiusToFahrenheit(double Celsius)
{
    return Celsius * 9 / 5 + 32;
}

double FahrenheitToCelsius(double Fahrenheit)
{
    return (Fahrenheit - 32) * 5 / 9;
}

double PoundsToKilograms(double Pounds)
{
    return Pounds / 2.205;
}

double KilogramsToPounds(double Kilograms)
{
    return Kilograms * 2.205;
}

double CentimetersToInches(double Centimeters)
{
    return Centimeters / 2.54;
}

double InchesToCentimeters(double Inches)
{
    return Inches * 2.54;
}