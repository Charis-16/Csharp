void menu()
{
    //Declaration of pointer and stack and pointer
    int[] mystack = new int[6];
    int stackpointer = -1;

    int menuChoice = -1;
    //Menu for the user, within a loop the quits when user enters 0
    do
    {
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("0 - Quit.");
        Console.WriteLine("1 - Add to stack.");
        Console.WriteLine("2 - Remove from stack.");
        Console.WriteLine("3 - View the top item.");
        Console.WriteLine("4 - Check if full.");
        Console.WriteLine("5 - Check if empty.");
        Console.WriteLine("6 - For testing only... Display stack contents.");

        menuChoice = int.Parse(Console.ReadLine());

        //Switch which calls the relevant functions based on the users choice
        switch (menuChoice)
        {
            case 0:
                Console.WriteLine("Thank you. Goodbye!");
                break;
            case 1:
                push();
                break;
            case 2:
                pop();
                break;
            case 3:
                peek();
                break;
            case 4:
                isFull();
                break;
            case 5:
                isEmpty();
                break;
            case 6:
                display();
                break;
            default:
                Console.WriteLine("Incorrect entry. Please choose a valid option. Press any key to continue.");
                Console.ReadKey();
                Console.Clear();
                break;
        }

    } while (menuChoice != 0);

    Console.ReadKey();
}

//push() should add an item on to the top of the stack
void push(int[] mystack,int stackpointer)
{
    //take the data from a user input
    

    //algorithm to check if stack is full. If full then display message. Else add to stack and increment pointer.

    //print out confirmation and new stack pointer position

    //Wait for user
    Console.WriteLine("Press any key to continue.");
    Console.ReadKey();
    Console.Clear();
}

//pop() should remove the top item from the stack
void pop()
{

}

//peek() shout get the display the top data element of the stack
void peek()
{

}

//isFull() should check if stack is full.
void isFull(int st)
{

}

//isEmpty() should check if stack is empty.
void isEmpty(int stackpointer)
{
    bool empty= false;
    if (stackpointer ==-1)
    {
        empty = true;
        Console.WriteLine();
    }
}

//display() should display the contents of the stack... this is just for testing purposes
void display()
{

}

