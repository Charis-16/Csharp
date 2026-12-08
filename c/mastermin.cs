//allows us randomise the key
Random rnd = new Random();

// initialise variables for while loop
int totalgames = 0;
int totalscore = 0;
string playagain = "yes";

// allows player to go multiple rounds
while(playagain.ToLower() == "yes")
{
    totalgames++;
    
    // initialise keys as an array
    int[] keys = new int[6];
    // initialise guesses as an array
    int[] guesses =new int[6];

    //randomise number
    for(int i = 0; i < keys.Length; i++)
    {
        keys[i] = rnd.Next(0,2);
    }
    int attempt=0;
    //stops each round after 5 attempts
    for (int j = 0;j < attempt; attempt++)
    {  
        //tels player to input guess
        Console.WriteLine("input a 6 digit binary number!");
        //allows player input guess
        for (int i = 0; i < guesses.Length; i++)
        {
            Console.Write($"enter digit {i + 1}:");
            guesses[i] = int.Parse(Console.ReadLine());
        }
        //says how many is correct and which one is
        int correct = 0;
        for (int i = 0; i < keys.Length; i++)
        {
            if (guesses[i] == keys[i])
            {
                correct++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"digit{i + 1}: is correct");
           
            }
            //tells which one is incorrect
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"digit{i + 1}: is not correct");

            }
            Console.ResetColor();
        }
    }
    
    }
  //gives option to play again
    Console.WriteLine("do you want to play again?"  );
    playagain = Console.ReadLine();

//ends game
Console.WriteLine("thanks for playing");
Console.WriteLine("you played "+ totalgames+ " games with a total score of "+ totalscore);
