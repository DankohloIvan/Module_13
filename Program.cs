using Module_13_2;
using NLog;
using Serilog;
using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    private static Logger logger = LogManager.GetCurrentClassLogger();

    static void Main()
    {

        // 1

        //logger.Info("Program started");

        //Console.WriteLine("Enter file path:");
        //string path = Console.ReadLine();

        //if (!File.Exists(path))
        //{
        //    logger.Error("File not found");
        //    Console.WriteLine("File not found");
        //    return;
        //}

        //string text = File.ReadAllText(path);

        //string[] sentences = Regex.Split(text, @"(?<=[.!?])");

        //Console.WriteLine("Choose search option:");
        //Console.WriteLine("1 - sentence with lowercase English letter");
        //Console.WriteLine("2 - sentence with digit");
        //Console.WriteLine("3 - sentence with uppercase English letter");

        //int option = int.Parse(Console.ReadLine());

        //logger.Info($"User selected option {option}");

        //foreach (string sentence in sentences)
        //{
        //    if (MatchSentence(sentence, option))
        //    {
        //        Console.WriteLine(sentence.Trim());
        //        logger.Info($"Matched sentence: {sentence.Trim()}");
        //    }
        //}

        //logger.Info("Program finished");

        // 2

        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File("log.txt")
            .CreateLogger();

        Log.Information("Program started");

        FakeUserGenerator generator = new FakeUserGenerator();

        for (int i = 0; i < 5; i++)
        {
            User user = generator.GenerateUser();

            Console.WriteLine($"Name: {user.FirstName}");
            Console.WriteLine($"Last Name: {user.LastName}");
            Console.WriteLine($"Phone: {user.Phone}");
            Console.WriteLine($"Email: {user.Email}");
            Console.WriteLine($"Address: {user.Address}");
            Console.WriteLine("----------------------");

            Log.Information("Generated user {FirstName} {LastName}", user.FirstName, user.LastName);
        }

        Log.Information("Program finished");
        Log.CloseAndFlush();
    }

    static bool MatchSentence(string sentence, int option)
    {
        switch (option)
        {
            case 1:
                return Regex.IsMatch(sentence, "[a-z]");
            case 2:
                return Regex.IsMatch(sentence, "[0-9]");
            case 3:
                return Regex.IsMatch(sentence, "[A-Z]");
            default:
                return false;
        }
    }
}
