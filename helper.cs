using System;

namespace JulenissensGavelager;
public     enum DataType{text,age,boolean,price} 

public class helper
{
   static public string GetYesOrNo(bool isWarrped)
    {
        if (isWarrped)
        {
            return "Yes";
        }
        else
        {
            return "No";
        }

    }
  static public string EnterData(DataType dataType,string errorMessage)
    {
        bool exit=false;
        string text=string.Empty;
        do
        {
            text=Console.ReadLine();

            switch(dataType)
            {
             
            case DataType.text:
            if (!string.IsNullOrEmpty(text.Trim()))
                    {
                        if (text.Length>18) text=text.Substring(0,18);
                        exit=true;   
                    }
            break;   
            case DataType.age:
            int age=0;
                  if ( int.TryParse(text,out age))
                    {
                        if ((age>=1) &&(age<=70)) exit=true;
                    }
            break;
            case DataType.boolean:         
           text= text.Trim().ToUpper();
            if (text.Equals("YES"))
                    {
                    text="true";exit=true;
                    }else if (text.Equals("NO"))
                    {
                        text="false";exit=true;
                    }
            break;
            case DataType.price:
           if ( double.TryParse(text,out double price))
                    {
                        if (price >0)
                        {
                            exit=true;
                        }
                    } 
            break;

            }//switch
            
            if (!exit)  Console.Write(errorMessage);

        }while(!exit);

        return text;

    }

}
