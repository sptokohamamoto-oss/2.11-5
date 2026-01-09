using System;

class Program {

    static void Main(string[] args) 
    {

        int score = 75;
        string evaluation;

        if (score >= 80 && score <= 100)
        {
            evaluation = "優秀";

        }
        else if (score >= 60 && score < 80)
        {
            evaluation = "合格";
        }
        else 
        {
            evaluation = "不合格";
        }

        Console.WriteLine($"点数:{score}");
        Console.WriteLine(evaluation);

        
    }

}
