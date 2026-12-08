
int[,] grid = new int[3, 5];
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.Write(grid[i, j] + "");
    }
    Console.WriteLine();
}
Console.ReadKey();



//Basic 2D array initialisation
int row, column;
char[,] Character = new char[3, 4];
for (row = 0; row <= 2; row++)
{
    for (column = 0; column <= 3; column++)
    {
        Console.Write("Type in a Character for Row " + row + "Column " + column + ": ");
        //fill in the missing code below
        Character[row,column] =char.Parse(Console.ReadLine());

    }
}

Console.WriteLine("Press any key to display your matrix of characters");
Console.ReadKey();

//clear the console screen
Console.Clear();

//Displaying a basic 2D Array
for (row = 0; row <= 2; row++)
{
    for (column = 0; column <= 3; column++)
    {
        //Display the matrix to the user
        Console.Write(Character[row,column] + "");

    }
    Console.WriteLine();
}

Console.ReadKey();


int  RandomNumber;
int credit = 5;

Console.WriteLine("You have " + credit + " credits left");
string[,] luckDipBoard = new string[6, 6];
//declare a Random number generator
Random rnd = new Random();
for (row = 0; row <= 5; row++)
{
    for (column = 0; column <= 5; column++)
    {
        RandomNumber = rnd.Next(1, 13);
        if (RandomNumber == 3)
            luckDipBoard[row, column] = "You Win ";


        else
            luckDipBoard[row, column] = "You Lose";
    }
}
do
{
    
    Console.WriteLine("The grid contains 6 rows and 6 columns");
    Console.WriteLine("chose a row");
    int c1= int.Parse(Console.ReadLine());
    Console.WriteLine("choose a column");
    int c2 = int.Parse(Console.ReadLine());
 
  
        Console.WriteLine("Press any key to display your matrix of characters");
    Console.WriteLine();
   
    //clear the console screen
    Console.Clear();

    //Display board
   
    for (row = 0; row <= 5; row++)
    {
        for (column = 0; column <= 5; column++)
        {
            if (c1 == row && c2 == column)
            {
                Console.SetCursorPosition(column * 10, row * 2);

                if (luckDipBoard[row, column] == "You Win ")
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ForegroundColor = ConsoleColor.Green;

                Console.Write(luckDipBoard[row, column]);
                if (luckDipBoard[row,column] == "You Win ")
                {
                    credit += 5;
                }
                else
                {
                    credit -= 1;
                }
            }
                
        }
    }
    Console.ResetColor();

    Console.ReadKey();
}
while (credit >0);
Console.WriteLine("You have run out of credits");
