
using System;

public class Encouragement
{
    private string[] _messages;
    private Random _random;

    public Encouragement()
    {
        _messages = new string[]
        {
            "Remember to be kind to yourself.",
            "You're doing better than you think.",
            "Every small step counts. Keep going!",
            "You deserve the same kindness you give others.",
            "Take a deep breath. You've got this!",
            "I'm proud of you for showing up today."
        };

        _random = new Random();
    }

    public void ShowStuffie()
    {
        Console.WriteLine();
        Console.WriteLine(@"       ʕ•ᴥ•ʔ");
        Console.WriteLine(@"      /|   |\");
        Console.WriteLine(@"       |   |");
        Console.WriteLine(@"      /     \");
        Console.WriteLine(@"    _____________");
        Console.WriteLine(@"   |             |");
        Console.WriteLine(@"   |  YOU DID IT! |");
        Console.WriteLine(@"   |  I'M PROUD  |");
        Console.WriteLine(@"   |    OF YOU   |");
        Console.WriteLine(@"   |_____________|");
        Console.WriteLine();

        string message = _messages[_random.Next(_messages.Length)];

        Console.WriteLine(message);
        Console.WriteLine();
    }
}
