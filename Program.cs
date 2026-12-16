namespace JulenissensGavelager;

using System.Collections;
using System.Linq.Expressions;
using System.Text.Json;


class Program
{
 static string path="giftsData.text";
  static  List<Gift> Gifts=new List<Gift>();
    static void Main(string[] args)
    {

Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
Gifts.Add(new Gift(){GiftName="box",ReceiverName="Tom",ReceiverAge=18,IsWrapped=false,Price=50});
//FileHelper.SaveGiftToFile(Gifts,path);
   FileHelper.LoadGiftFromFile(path);

     //Console.WriteLine(  AddGift());
       bool exit=false;
       char command;
/*         do {
        ShowMenu();
        command=Console.ReadKey().KeyChar;
    
        switch(command)
            {
             case 'e' or 'E':
             exit=true;break;    

            }
        }while(!exit);
 */
        
         
        
//            File.WriteAllText(fileName, jsonString);

       
    }
     static Gift AddGift()
    {
        Gift gift=new Gift();
        
        Console.WriteLine("===New gift===");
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
        //Console.Write(temp);  
     return gift;
    }
   
    static void ShowGifts()
    {
        
    }
    static void ShowMenu()
    {
    Console.WriteLine("============ Main menu ========");
    Console.WriteLine("(A)dd a new gift "); 
    Console.WriteLine("(S)how Gifts");
    Console.WriteLine("(E)xit");
    Console.Write("Enter the command key:");
   // Console.WriteLine("");   
        
    }

}
