    int choice = int.Parse(Console.ReadLine());
    Console.WriteLine();
    string character;
    //create story for each character
    switch (choice)
    {
        case 1:
            Warriorstory();
            break;
        case 2:
            Wizardstory();
            break;
        case 3:
            Thiefstory();
            break;
        default:
            Warriorstory();
            Console.WriteLine("invalid choice. Your character is the warrior");
            break;
    }
    //making choice not be void
    static void Warriorstory()
    {
        Console.WriteLine("Warrior Episode");
        Console.WriteLine("Your name is Stanley and you fight for honour,justince and all the things good");
        Console.WriteLine("At least that is what you tell people");
        Thread.Sleep(4000);
        Console.Clear();
        Console.WriteLine("Today,you are guarding the palace while the king is partying");
        //give them first choice for story
        Console.WriteLine("1.Patrol every nook and cranny of the royal palace");
        Console.WriteLine("2.Get drunk on booze and party since no one is watching");
        string c1 = Getchoice();
        if (c1 == "1")
        {
            Console.WriteLine("You walk towards the treasury");
        }
        else
        {
            Console.WriteLine("You collapse in front of your superior");
            Console.WriteLine("GAME OVER! YOUR ARE JOBLESS AND STUPID!");

            return;

        }
        Thread.Sleep(3000);
        Console.Clear();
        //give them second choice
        Console.WriteLine("You notice an unfamiliar looking girl inside the castle");
        Console.WriteLine("1. Memorise her face and alert your superiors immediately");
        Console.WriteLine("2.Go and confront her immediately");
        string c2 = Getchoice();
        if (c2 == "1")
        {
            Console.WriteLine("She notices you and whacks your head");
            Console.WriteLine("GAME OVER! OH DAMN I'M SURE THAT HURTS");
            return;

        }
        else
        {
            Console.WriteLine("You sieze her immediately and take her to dungeon");

        }
        Thread.Sleep(3000);
        Console.Clear();
        //giving them third choice
        Console.WriteLine("On your way to the dungeon, she kicks you where the sun does not shine and runs");
        Console.WriteLine("Will you?");
        Console.WriteLine("1.Try and catch her again");
        Console.WriteLine("2.GIVE UP");
        string c3 = Getchoice();
        if (c3 == "1")
        {
            Console.WriteLine("She out runs you and escapes ");
            Console.WriteLine("YOU ARE SO WEAK! CHAI");
            return;
        }
        else
        {
            Console.WriteLine("The wizard appears in time and stops her");
        }
        Thread.Sleep(1000);
        Console.Clear();
        //LAST LEG OF STORY

        Console.WriteLine("You get promoted because the wizard saw your effort in catching the girl");
        Console.WriteLine("YOU  WIN");


    }
    static void Wizardstory()
    {
        Console.WriteLine("Wizard story");
        Console.WriteLine("Your name is Steven, recently promoted from apprentice to full wizard ");
        Console.WriteLine("Most of it was nepotism");
        Thread.Sleep(4000);
        Console.Clear();
        Console.WriteLine("Your mission: track down the crazy thief who robbed the palace");
        //give them first choice for story
        Console.WriteLine("1.Look up helpful spells in that might help");
        Console.WriteLine("2.Disguise yourself and infiltrate the thieves' guild");
        string c1 = Getchoice();
        if (c1 == "1")
        {
            Console.WriteLine("You find a location-tracking spell");

        }
        else
        {
            Console.WriteLine("You were caught immediately - you look nothing like a theif");
            Console.WriteLine("GAME OVER! They kill you");
            return;
        }
        Thread.Sleep(3000);
        Console.Clear();
        //give them second choice
        Console.WriteLine("The trail leads into a dark alley");
        Console.WriteLine("The thief jumps out and tries to escape");
        Console.WriteLine("1. Use a stun spell to catch the thief");
        Console.WriteLine("2.Try to catch the thief on foot");
        string c2 = Getchoice();
        if (c2 == "1")
        {
            Console.WriteLine("The thief attacks you before you can cast the spell ");
            Console.WriteLine("GAME OVER! ");
            return;


        }
        else
        {
            Console.WriteLine("You trip on your robe, and fall face first into the mud");


        }
        Thread.Sleep(3000);
        Console.Clear();
        //giving them third choice
        Console.WriteLine("You still have the trail to track her");
        Console.WriteLine("Will you?");
        Console.WriteLine("1.Call the guards to chase after her");
        Console.WriteLine("2.Stand up and continue chasing after her");
        string c3 = Getchoice();
        if (c3 == "1")
        {
            Console.WriteLine("The thief gets caught  ");
        }
        else
        {
            Console.WriteLine("You trip again and break your nose");
            Console.WriteLine("GAME OVER");
        }
        Thread.Sleep(1000);
        Console.Clear();
        //LAST LEG OF STORY

        Console.WriteLine("You get rewarded");
        Console.WriteLine("YOU  WIN");


    }
    static void Thiefstory()
    {
        Console.WriteLine("THIEF EPISODE");
        Console.WriteLine("Your name is Natalie and a good day for you means lots of ale and a good score");
        Thread.Sleep(3000);
        Console.Clear();
        Console.WriteLine("Today,you are striking the palace");
        //give them first choice for story
        Console.WriteLine("1.use secret underground route you learnt from a tip");
        Console.WriteLine("2.Buy disguise from local armery to fit in with the royal guards");
        string c1 = Getchoice();
        if (c1 == "1")
        {
            Console.WriteLine("You are inside,but you are spotted by a guard and you woo him with your feminine charm");
        }
        else
        {
            Console.WriteLine("Women are not allowed to be royal guards,dummy");
            Console.WriteLine("GAME OVER! UP THE PATRIARCHY!");

            return;

        }
        Thread.Sleep(3000);
        Console.Clear();
        //give them second choice
        Console.WriteLine("The guard looks the other way");
        Console.WriteLine("1.Whack his head with a stick");
        Console.WriteLine("2.Do nothing");
        string c2 = Getchoice();
        if (c2 == "1")
        {
            Console.WriteLine("He collapses");

        }
        else
        {
            Console.WriteLine("You start going to the treasury,the same guard spots you and calls his superior on you");
            Console.WriteLine("GAME OVER! YOUR TICKS WON'T WORK TWICE");
            Console.Beep(100, 100);
            Console.Beep(100, 100);
            Console.Beep(100, 100);
            Console.Beep(100, 100);
            return;
        }
        Thread.Sleep(3000);
        Console.Clear();
        //giving them third choice
        Console.WriteLine("You start picking the lock of the treasury and it sets off some sort of magic security system");
        Console.WriteLine("Will you?");
        Console.WriteLine("1.Stay and try to carry the loot");
        Console.WriteLine("2.Run away");
        string c3 = Getchoice();
        if (c3 == "1")
        {
            Console.WriteLine("The king is currently partying with his 52 concubines,so no one pays attention to the alarm");
        }
        else
        {
            Console.WriteLine("You collide with the prince and become his first concubine");
            Console.WriteLine("GAME OVER!");

            return;
        }
        Thread.Sleep(3000);
        Console.Clear();
        //LAST LEG OF STORY

        Console.WriteLine("The alarm bells ring and you just pulled off the greatest heist in history");
        Console.WriteLine("YOU  WIN");


    }
    static string Getchoice()
    {
        Console.WriteLine("choose 1 or 2:");
        string input = Console.ReadLine();
        for (; input != "1" && input != "2";)
        {
            Console.WriteLine("invalid choose 1 0r 2:");
            input = Console.ReadLine();
        }
        return input;
    }
    Console.WriteLine("do you want to play again?(y/n)");
    playagain = Console.ReadLine();

while (playagain.ToLower() == "y");


// lets them choose to play a mini game
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("Before you leave the realm,a binary spirit appears...");
Console.WriteLine("It offers you one final challenge: a short binary quiz");
Console.ResetColor();
Console.WriteLine("Do you accept the Binary spirit's challenge?");
Console.WriteLine("(yes/no)");
string ans = Console.ReadLine().ToLower();
if (ans == "yes")
{
    Binaryquiz();
}
else
{
    Console.WriteLine("Good bye " + name);
    Console.WriteLine("You log off the realm and the realm sighs of relief");
}




static void Binaryquiz()
{
    int score = 0;
    //chooses fact from list
    Random random = new Random();
    //fun facts that show at the end
    string[] facts =
    {
        "Fun fact:Binary is base-2 - only 0s and 1s",
        "Fun fact: 8 in binary is 1000",
        "Fun fact: Every photo,video and game you use stored as binary",
        "Fun fact: 16 in binary is 10000",
    };
    Console.Clear();
    //title of game
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=============================================");
    Console.WriteLine("         BINARY SPIRIT QUIZ            ");
    Console.WriteLine("=============================================");
    Console.ResetColor();

    Console.WriteLine("The Binary Spirit is preparing your questions in");
    //countdown to start of game
    for (int i = 3; i > 0; i--)
    {
        Console.WriteLine(i + "");
        Thread.Sleep(700);
    }
    Console.WriteLine("\n");

    //question 1
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("1) What is 5 in binary");
    Console.ResetColor();
    string q1 = Console.ReadLine();

    ShowThinkingDots();// small dot timer
    if (q1 == "101")
    {
        score++;
        CorrectEffect();
    }
    else
    {
        WrongEffect();
        Console.WriteLine("The correct answer was 101");
    }

    //question 2
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("2) What is 12 in binary");
    Console.ResetColor();
    string q2 = Console.ReadLine();

    ShowThinkingDots();// small dot timer
    if (q2 == "1100")
    {
        score++;
        CorrectEffect();
    }
    else
    {
        WrongEffect();
        Console.WriteLine("The correct answer was 1100");
    }

    //question 3
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("3) What is 7 in binary");
    Console.ResetColor();
    string q3 = Console.ReadLine();

    ShowThinkingDots();// small dot timer
    if (q3 == "111")
    {
        score++;
        CorrectEffect();
    }
    else
    {
        WrongEffect();
        Console.WriteLine("The right answer is 111");
    }

    //Gives them rank
    if (score == 3)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Rank:Binary Master");
    }
    else if (score == 2)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Rank:Binary Aprentice");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Rank: Beginner Explorer");
    }
    Console.ResetColor();


    //showing fun fact
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine(facts[random.Next(facts.Length)]);
    Console.ResetColor();

    Console.WriteLine("The Binary Spirit fades away.....");
}

//small helper:"thinking dots"timer
static void ShowThinkingDots()
{
    Console.Write("Checking");
    for (int i = 0; i < 3; i++)
    {
        Console.Write(".");
        Thread.Sleep(500);
    }
    Console.WriteLine();
}

static void CorrectEffect()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Correct");
    Console.ResetColor();
    Console.Beep(700, 200);
}


static void WrongEffect()
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Wrong");
    Console.WriteLine();
    Console.ResetColor();
    Console.Beep(300, 200);
}
