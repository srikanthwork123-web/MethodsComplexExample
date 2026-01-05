using System;

class Program
{
    //create a method called "City" in "Program" class
    //void doesnot return any value.
  public  static void City()
    {
        for(int i=0;i<=10;i++)
        {
            Console.WriteLine("hai");
        }
        //display message
        System.Console.WriteLine("Hyderabad");
        //in one method we can call another method also.
        //call "Country" method from "City" method
        Country();
    }

    //create a method called "Country" in "Program" class
     public  static void Country()
    {
        //display message
        System.Console.WriteLine("India");
    }
    public static int calculateData(int a,int b)
    {
        int result= a + b;
        return result;
    }
    static void Main()
    {
        System.Console.WriteLine("Message from Main");//which is used to print the values.

        //call "City" method of "Program" class
        //synatx:calling the method is    methodname();
        City();
        //methodname();
        //call "Country" method of "Program" class
        Country();


        int result= calculateData(10, 20);
        Console.WriteLine(result);
        System.Console.ReadKey();
    }
}


