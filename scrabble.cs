using System.Threading.Tasks.Sources;
using System.Xml.Schema;
using GnuDict = gnuciDictionary.EnglishDictionary; 

actualplay();
void actualplay()
{
    
    //initialise variables
    char[] Tiles = new char[100];
    char[] player = new char[7];
    int[] assignedvalue = new int[100];
    Console.ForegroundColor= ConsoleColor.Green;
    Console.WriteLine("======================Welcome to Scrabble=======================");
   Console.ResetColor();
    bool playagain = true;
    //main game loop
    while (playagain) 
    {
        Generatetiles(ref Tiles);
        //picks seven letters from the tiles array
        for (int i = 0; i < 7; i++)
        {
            player[i] = drawletter(ref Tiles);
        }
        //shows letters and prompt
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(player);
        Console.ResetColor();
        Console.ForegroundColor=ConsoleColor.Blue;
        Console.WriteLine("This is your set of letters");
        gameplayloop(ref player);
        Console.ResetColor();
       //gives option to play game again or not
        Console.WriteLine("Do you want to play again?");
        Console.WriteLine("y/n");
        string answer = Console.ReadLine().ToLower();
        if(answer == "n")
        {
            playagain=false;
            break;
        }
    }
}

//an array for teh tiles
void Generatetiles (ref char[] Tiles)
{
    Tiles = new char[]
    {
        'A','A','A','A','A','A','A','A','A',
        'B','B',
        'C','C',
        'D','D','D','D',
        'E','E','E','E','E','E','E','E','E','E','E','E',
        'F','F',
        'G','G','G',
        'H','H',
        'I','I','I','I','I','I','I','I',
        'J',
        'K',
        'L','L','L','L',
        'M','M',
        'N','N','N','N','N','N',
        'O','O','O','O','O','O','O','O',
        'P','P',
        'Q',
        'R','R','R','R','R','R',
        'S','S','S','S',
        'T','T','T','T','T','T',
        'U','U','U','U',
        'V','V',
        'W','W',
        'X',
        'Y','Y',
        'Z'

    };
    
}



//checks the tiles array and picks random letters from it
char drawletter(ref char[]Tiles)
{
    Random rnd = new Random();
    char letters;
    letters= Tiles[rnd.Next( 0,100)];
    
    return letters;

}

 static void gameplayloop(ref char []players)
{
    //variables
    string play;
    int score = 0;
    Console.WriteLine("Type-tired-if you want to end the round ");
    Console.WriteLine("You may begin");
    do
    {
       //changes written word into uppercase
        play = Console.ReadLine().ToUpper();
        for (int i = 0; i < play.Length; i++)
        {
            //gives value to all the letters
            switch (play[i])
            {
                case 'A':
                case 'E':
                case 'I':
                case 'O':
                case 'U':
                case 'L':
                case 'N':
                case 'S':
                case 'T':
                case 'R':
                    score = score + 1;
                    break;
                case 'D':
                case 'G':
                    score = score + 2;
                    break;
                case 'B':
                case 'C':
                case 'M':
                case 'P':
                    score = score + 3;
                    break;
                case 'F':
                case 'H':
                case 'V':
                case 'W':
                case 'Y':
                    score = score + 4;
                    break;
                case 'K':
                    score = score + 5;
                    break;
                case 'J':
                case 'X':
                    score = score + 8;
                    break;
                case 'Q':
                case 'Z':
                    score = score + 8;
                    break;

            }
        }
        
        
        //checks if letters in the word are the letters given
        foreach (char c in play)
        {
            if(!players.Contains(c))
            {
                Console.WriteLine("You can only use the letters given");
                break;
            }
            
            

        }
        //checks dictinary is word is in
        var definitions = GnuDict.Define(play);
        if (definitions == null)
        {
            Console.WriteLine($"'{play}' was not found in the dictionary");
            
        }
        //ends game when player is ready
        else if (play == "TIRED")
        {
            break;
        }
        else
        { 
            Console.WriteLine(score);
        }

      



    }
    //keeps running uintil tired input
    while (play != "TIRED");
}