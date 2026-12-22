using System;
using System.Text.Json;

namespace JulenissensGavelager;

public class FileHelper
{
public static void SaveGiftToFile(List<Gift> gifts,string path)
    {
        
         var options = new JsonSerializerOptions { WriteIndented = true };
         string jsonString = JsonSerializer.Serialize(gifts,options);

         File.WriteAllText(path,jsonString);

    }
  public static List<Gift> LoadGiftFromFile(string path)
    {
       if  (File.Exists(path))
        {
                    string fileData=File.ReadAllText(path);
                List<Gift> data = JsonSerializer.Deserialize<List<Gift>>(fileData);
              return data;
            
        }else
        {
            return new List<Gift>();

        }

    }
  

}
