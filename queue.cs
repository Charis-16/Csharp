int menuChoice = -1;
int frontpointer = 0;
int rearpointer = 0;
int [] myqueue = new int [6];
int numberinqueue=0 ;
//Menu for the user, within a loop the quits when user enters 0
do
{
    Console.WriteLine("What would you like to do?");
    Console.WriteLine("0 - Quit.");
    Console.WriteLine("1 - enQueue (Add to queue).");
    Console.WriteLine("2 - deQueue (Remove from queue).");
    Console.WriteLine("3 - View the front item.");
    Console.WriteLine("4 - Check if full.");
    Console.WriteLine("5 - Check if empty.");
    Console.WriteLine("6 - For testing only... Display queue contents.");
    try
    {
        menuChoice = int.Parse(Console.ReadLine());

        //Switch which calls the relevant functions based on the users choice
        switch (menuChoice)
        {
            case 0:
                Console.WriteLine("Thank you. Goodbye!");
                break;
            case 1:
                enQueue(ref frontpointer,ref rearpointer,ref  myqueue, ref numberinqueue);
                break;
            case 2:
                deQueue();
                break;
            case 3:
                peek();
                break;
            case 4:
                isFull( frontpointer,  rearpointer);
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
    }

    catch
    {
        Console.WriteLine("Incorrect entry. Please choose a valid option. Press any key to continue.");
        Console.ReadKey();
        Console.Clear();
    }

} while (menuChoice != 0);

Console.ReadKey();


//enQueue() should add an item on to the back of the queue
void enQueue(ref int frontpointer,ref int rearpointer,ref int[] myqueue, ref int numberinqueue)
{

    //take the data from a user input
    Console.WriteLine("Add data to queue");
    myqueue[rearpointer] = int.Parse(Console.ReadLine());
    rearpointer++; numberinqueue++;

    //algorithm to check if queue is full. If full then display message. Else add to queue and increment back pointer.
    if (rearpointer > 6 && frontpointer == 0)
    {
        Console.WriteLine("Queue is full");
    }
    //print out confirmation
    Console.WriteLine("Item has been added to queue");
    
    
    //Wait for user
    Console.WriteLine("Press any key to continue.");
    Console.ReadKey();
    Console.Clear();
    
}

//deQueue() should remove the top item from front of the queue
void deQueue()
{ }

//peek() should get and display the front data element of the queue
void peek()
{ }

//isFull() should check if queue is full.
void isFull( int frontpointer,  int rearpointer)
{ 
    if (rearpointer>6  && frontpointer==0)
    {
        Console.WriteLine("Queue is full");
    }
    else
    {
        Console.WriteLine("Queue is not full");
    }
}

//isEmpty() should check if queue is empty.
void isEmpty()
{ 
   
}

//display() should display the contents of the queue... this is just for testing purposes
void display()
{ }

