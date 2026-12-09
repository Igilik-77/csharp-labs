using System;

struct STUDENT
{
    public string FullName;
    public string Group;
    public int[] Grades;
}

class Program
{
    static int ReadInt(string prompt)
    {
        int value;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Қате! Бүтін сан енгізіңіз: ");
        }
        return value;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        STUDENT[] students = new STUDENT[5];

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\n--- {i + 1}-студент ---");
            if (i == 0)
            {
                Console.WriteLine("(1-жазба: өзіңіздің аты-жөніңіз бен тобыңызды енгізіңіз)");
            }

            Console.Write("Аты-жөні: ");
            students[i].FullName = Console.ReadLine() ?? "";

            Console.Write("Топ нөмірі: ");
            students[i].Group = Console.ReadLine() ?? "";

            students[i].Grades = new int[5];
            for (int g = 0; g < 5; g++)
            {
                students[i].Grades[g] = ReadInt($"  {g + 1}-баға: ");
            }
        }

        Console.WriteLine("\n=== СТУДЕНТТЕР КЕСТЕСІ ===");
        Console.WriteLine($"{"№",-3} | {"Аты-жөні",-25} | {"Топ",-12} | {"5 баға"}");
        Console.WriteLine(new string('-', 65));

        for (int i = 0; i < students.Length; i++)
        {
            string gradesStr = string.Join(" ", students[i].Grades);
            Console.WriteLine($"{i + 1,-3} | {students[i].FullName,-25} | {students[i].Group,-12} | {gradesStr}");
        }
    }
}
 