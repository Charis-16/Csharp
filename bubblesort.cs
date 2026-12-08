Random rand = new Random();
int[] list = new int[10];
for(int i =0; i<10;i++)
{
    list[i] = rand.Next(1, 11);
}
Console.WriteLine(list);
int n=list.Length;
bool flag = true;
for (int i = 0;( i <n-1) &&flag; i++)
{
  flag = false;
    for(int j = 0; j < n-i-1;j++)
    {
        if(list[j] > list[j+1])
        {
            int temp = list[j];
            list[j]=list[j+1];
            list[j+1]=temp;
            flag = true;
        }
    }
    Console.WriteLine("pass" + i + ":");
    Console.WriteLine(list);
    Console.WriteLine("swap= "+ flag);
    Console.WriteLine();
}
for(int i = 0; i<10; i++)
{
    Console.WriteLine(list[i]+ " , ");
}

