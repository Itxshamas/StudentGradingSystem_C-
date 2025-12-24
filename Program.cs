using System;

class Program
{
    static void Main()
    {
        int CurrentAssignment = 3;
 
        //Student_One
        int Aslam_One = 90;
        int Aslam_Two = 46;
        int Aslam_Three = 70;
        int Aslam_Four = 89;
        int Aslam_Five = 78;

        //Student_Two

        int Haris_One = 45;
        int Haris_Two = 76;
        int Haris_Three = 45;
        int Haris_Four = 76;
        int Haris_Five = 62;

        //Student_Three      

        int Ahmed_One = 56;
        int Ahmed_Two = 76;
        int Ahmed_Three = 96;
        int Ahmed_Four = 68;
        int Ahmed_Five = 68;

// Calculate the sum of all assignments for each student

        int AslamSum = Aslam_One + Aslam_Two + Aslam_Three + Aslam_Four + Aslam_Five;
        int HarisSum = Haris_One + Haris_Two + Haris_Three + Haris_Four + Haris_Five;
        int AhmedSum = Ahmed_One + Ahmed_Two + Ahmed_Three + Ahmed_Four + Ahmed_Five;

        Console.WriteLine("Sum of Aslam :" + AslamSum);
        Console.WriteLine("Sum of Aslam :" + HarisSum);
        Console.WriteLine("Sum of Aslam :" + AhmedSum);

// Calculate the average score of every student

        double AslamAvg = (double)AslamSum / CurrentAssignment;
        double HarisAvg = (double)HarisSum / CurrentAssignment;
        double AhmedAvg = (double)AhmedSum / CurrentAssignment;

        Console.WriteLine("Average of Aslam = " + AslamAvg);
        Console.WriteLine("Average of Haris= " + HarisAvg);
        Console.WriteLine("Average of Ahmed = " + AhmedAvg);

        double AslamPercentage = (AslamAvg / 100) * 100;
        double HarisPercentage = (HarisAvg / 100) * 100 ; 
        double AhmedPercentage = (AhmedAvg / 100) * 100 ;


        string AslamGrade = GetGrade(AslamPercentage);
        string HarisGrade = GetGrade(HarisPercentage);
        string AhmedGrade = GetGrade(AhmedPercentage);
      
      
      Console.WriteLine("Student Grades:\n");
        Console.WriteLine($"Aslam: Total={AslamSum}, Average={AslamAvg}, Percentage={AslamPercentage}%, Grade={AslamGrade}");
        Console.WriteLine($"Haris: Total={HarisSum}, Average={HarisAvg}, Percentage={HarisPercentage}%, Grade={HarisGrade}");
        Console.WriteLine($"Ahmed: Total={AhmedSum}, Average={AhmedAvg}, Percentage={AhmedPercentage}%, Grade={AhmedGrade}");
    }

    static string GetGrade(double percentage)
    {
        if (percentage >= 90)
            return "A";
        else if (percentage >= 80)
            return "B";
        else if (percentage >= 70)
            return "C";
        else
            return "F";
    }
}
