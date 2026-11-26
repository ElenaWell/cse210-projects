
using System;
using System.IO;

public class ActivityHistory
{
    private string _fileName;

    public ActivityHistory()
    {
        _fileName = "activityHistory.txt";
    }

    public void SaveActivity(string activityName, int duration)
    {
        string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        string record = $"{date}|{activityName}|{duration} seconds";

        File.AppendAllText(_fileName, record + Environment.NewLine);
    }

    public void DisplayHistory()
    {
        Console.Clear();
        Console.WriteLine("===== ACTIVITY HISTORY =====");
        Console.WriteLine();

        if (File.Exists(_fileName))
        {
            string[] records = File.ReadAllLines(_fileName);

            if (records.Length == 0)
            {
                Console.WriteLine("No activities recorded yet.");
            }
            else
            {
                foreach (string record in records)
                {
                    Console.WriteLine(record);
                }
            }
        }
        else
        {
            Console.WriteLine("No activity history found yet.");
        }

        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");
        Console.ReadLine();
    }
}
