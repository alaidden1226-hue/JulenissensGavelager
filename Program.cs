namespace JulenissensGavelager;

using System.Collections;
using System.Linq.Expressions;
using System.Text.Json;


class Program
{
 static string path="giftsData.text";
  static  List<Gift> Gifts=null;
    static void Main(string[] args)
    {
        
       Gifts=FileHelper.LoadGiftFromFile(path);
       bool exit=false;
       char command;

       do {
        Console.Clear();
        ShowMenu();
        command= char.ToLower( Console.ReadKey().KeyChar);
        
        Console.WriteLine();
    
        switch(command)
            {
             case 'a':
             AddGift();
              break;
             
             case 's':
             ShowGifts();
             break;
             
             case 'e':
             exit=true;
             break;

             default:
             Wait("Unkonw command ,press any key to continue.");
             break;    

            }
        }while(!exit);
 
       
    }
     static void AddGift()
    {
        Gift gift=new Gift();
    Console.WriteLine();    
    Console.WriteLine("============ New Gift =============");
        Console.Write("Gift Name :");
         gift.GiftName=helper.EnterData(DataType.text,"The gift name should not be empty, try again :"); 
        Console.Write("Reciver Name :"); 
        gift.ReceiverName=helper.EnterData(DataType.text,"The receiver name should not be empty, try again :"); 
        Console.Write("Reciver age :"); 
          gift.ReceiverAge=int.Parse(  helper.EnterData(DataType.age,"the receiver age should be number and between 70 and 1,Try again:"));
        Console.Write("is warpped(yes/no):"); 
         gift.IsWrapped= Boolean.Parse(  helper.EnterData(DataType.boolean,"enter yes or no,Try again:"));
        Console.Write("Price:"); 
        gift.Price =double.Parse(helper.EnterData(DataType.price,"The price should be number and not negative like 50.44,Try again:"));
        gift.SaveDate= DateOnly.FromDateTime(DateTime.Now);

        Gifts.Add(gift);
        FileHelper.SaveGiftToFile(Gifts,path);  
     
    }
   
    static void ShowGifts()
    {
     Console.WriteLine("__________________________________________________________________________________________________");      
     Console.WriteLine($"{"Gift Name",-20}{"Receiver Name",-20}{"Age",10}{"Is Warpped",15}{"price",15}{"Date",15}");
     Console.WriteLine("__________________________________________________________________________________________________");
     if  (Gifts is not null)
        {//load data
        
        foreach(Gift gift in Gifts)
            {
                
   Console.WriteLine($"{gift.GiftName,-20}{gift.ReceiverName,-20}{gift.ReceiverAge,10}{helper.GetYesOrNo(gift.IsWrapped),15}{gift.Price.ToString("F"),15} Kr{gift.SaveDate.ToString(),15}");
           

            }

            

        }  else
        {
            
Console.WriteLine("No data yet");
        }
 
 Console.WriteLine("__________________________________________________________________________________________________");   

    Wait("Press any key to contuine ...");
        
    }
    static void ShowMenu()
    {
    
    Console.WriteLine("============ Main menu ============");
    
    Console.WriteLine("(A)dd a new gift "); 
    Console.WriteLine("(S)how Gifts");
    Console.WriteLine("(E)xit");
    Console.WriteLine("===================================");
    Console.Write("Enter the command key:");
    
   // Console.WriteLine("");   
        
    }
    static void Wait(string Message)
    {
        Console.WriteLine(Message);
        Console.ReadKey();

    }

}




/* Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
 */