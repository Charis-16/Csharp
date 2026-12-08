
Console.Title = "Battleships 10x10";
while (true)
{
    PlayGame();
    Console.WriteLine("Play again? (Y/N)");
    var again=Console.ReadLine().Trim().ToUpper();
    if (again != "Y")
     { break; }
    
    

}

static void PlayGame()

{
    //initialise players characters

    char hit = 'H';
    char missed = 'M';
    //initialise two grids

    char[,] player = new char[10, 10];
    char[,] grid = new char[10, 10];

    // Fill with water
    for (int row = 0; row < 10; row++)
    {
        for (int col = 0; col < 10; col++)
        { grid[row, col] = '~'; }
            
    }
    int[] shipLengths = { 5, 4, 3, 3, 2 };
    Random rand = new Random();

    // Place ships
    for (int s = 0; s < shipLengths.Length; s++)
    {
        int length = shipLengths[s];
        bool placed = false;

        while (!placed)
        {
            int r = rand.Next(0, 10);
            int c = rand.Next(0, 10);
            bool horizontal = rand.Next(0, 2) == 0;

            // check fit
            if (horizontal && c + length > 10) continue;
            if (!horizontal && r + length > 10) continue;

            // check overlap
            bool clear = true;
            for (int i = 0; i < length; i++)
            {
                int rr = horizontal ? r : r + i;
                int cc = horizontal ? c + i : c;

                if (grid[rr, cc] != '~')
                {
                    clear = false;
                    break;
                }
            }
            if (!clear) continue;

            // place ship
            for (int i = 0; i < length; i++)
            {
                int rr = horizontal ? r : r + i;
                int cc = horizontal ? c + i : c;
                grid[rr, cc] = 's';
            }

            placed = true;
        }
    }

    // Print grid
    
    for (int row = 0; row < 10; row++)
    {
        for (int col = 0; col < 10; col++)
        { player[row, col] = '~'; }

    }
    int hits = 0;

    for (int w=0; w<20; w++)
    {

       
        int totalshipcells = 17;
        int chosenrow;
        int chosencol;

        Console.Write("Choose a row (0-9): ");
        while (!int.TryParse(Console.ReadLine(), out chosenrow) || chosenrow < 0 || chosenrow > 9)
        {
            Console.Write("Invalid row. Enter 0-9: ");
        }

        Console.Write("Choose a column (0-9): ");
        while (!int.TryParse(Console.ReadLine(), out chosencol) || chosencol < 0 || chosencol > 9)
        {
            Console.Write("Invalid column. Enter 0-9: ");
        }

        if (grid[chosenrow, chosencol] != 's')
        {
            player[chosenrow, chosencol] = missed;
        }
        else if (grid[chosenrow, chosencol] == 's')
        {
            player[chosenrow, chosencol] = hit;
            hits++;
        }


        for (int row = 0; row < 10; row++)
        {
            for (int col = 0; col < 10; col++)
                Console.Write(player[row, col] + " ");

            Console.WriteLine();
        }
        if(hits==totalshipcells)
        {
            Console.WriteLine("you win");
            break;
        }

    }











}
