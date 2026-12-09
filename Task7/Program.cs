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

    static void PrintTable(string title, STUDENT[] students)
    {
        Console.WriteLine($"\n{title}");
        Console.WriteLine($"{"№",-3} | {"Аты-жөні",-25} | {"Топ",-12} | {"5 баға"}");
        Console.WriteLine(new string('-', 65));

        for (int i = 0; i < students.Length; i++)
        {
            string gradesStr = string.Join(" ", students[i].Grades);
            Console.WriteLine($"{i + 1,-3} | {students[i].FullName,-25} | {students[i].Group,-12} | {gradesStr}");
        }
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

        PrintTable("=== БАСТАПҚЫ КЕСТЕ ===", students);

        // Көпіршікті сұрыптау: топ нөмірі бойынша өсу ретімен
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (string.Compare(students[j].Group, students[j + 1].Group, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    STUDENT temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        PrintTable("=== СҰРЫПТАЛҒАН КЕСТЕ (ТОП БОЙЫНША ӨСУ РЕТІМЕН) ===", students);

        // Іздеу: кем дегенде бір 2 бағасы бар студенттер (аты-жөні мен тобы)
        Console.WriteLine("\n=== ІЗДЕУ НӘТИЖЕСІ (КЕМ ДЕГЕНДЕ БІР 2 БАҒАСЫ БАР СТУДЕНТТЕР) ===");
        bool found = false;

        for (int i = 0; i < students.Length; i++)
        {
            bool hasTwo = false;
            for (int g = 0; g < students[i].Grades.Length; g++)
            {
                if (students[i].Grades[g] == 2)
                {
                    hasTwo = true;
                    break;
                }
            }

            if (hasTwo)
            {
                Console.WriteLine($"Аты-жөні: {students[i].FullName} | Топ: {students[i].Group}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("табылмады");
        }
    }
}

 