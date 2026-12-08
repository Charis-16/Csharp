using System.Reflection;

string[] array = new string[] {
    "Arlo", 
    "Cleo",
    "Cora",
    "Faye",
    "Felix",
    "Finn",
    "Hugo",
    "Ines",
    "Jasper",
    "Julian",
    "Juniper",
    "Lydia",
    "Maya",
    "Milo",
    "Nora",
    "Otis",
    "Rowan",
    "Sienna",
    "Silas",
    "Thea"  };

Console.WriteLine("Guess a name on the list:");
string searchterm = Console.ReadLine().ToLower();

Console.WriteLine("Which search would you like to use?");
Console.WriteLine("1. Binary Search");
Console.WriteLine("2. Linear Search");
string choice = Console.ReadLine();

bool isfound = false;

if (choice == "1")
{
    Console.WriteLine("\n--- Running Binary Search ---");
    isfound = binarysearch(searchterm, array);
}
else if (choice == "2")
{
    Console.WriteLine("\n--- Running Linear Search ---");
    isfound = linearsearch(searchterm, array);
}
else
{
    Console.WriteLine("Invalid choice. defaulting to Linear Search.");
    isfound = linearsearch(searchterm, array);
}

Console.WriteLine("Result: " + (isfound ? "Found it!" : "Not in the list."));



bool binarysearch(string searchterm, string[]array)
{
    
    bool found=false;
    int first = 0;
    int last= array.Length-1;
    int pointer = 0;

    while (!found && first <= last)
    {
        int midpoint = (first + last) / 2;
        if (array[midpoint].ToLower() == searchterm)
        {
            found = true;
        }
        else
        {
            pointer ++;
           
            if (array[midpoint].ToLower().CompareTo(searchterm)<0)
            {

                first = midpoint + 1;
            }
            else
            {
                last = midpoint - 1;
            }
        }
    }
    Console.WriteLine("It took "+ pointer +" comparisons");
    return found;
}





bool linearsearch(string seacrchterm, string[] array)
{
    bool found = false;
    int pointer = 0;
    
    while (!found && pointer < array.Length)
    {
        if (array[pointer] != seacrchterm)
        {
           
            pointer++;
        }
        else
        {
            found = true;
                       
        }
    }
    return found ;

}
