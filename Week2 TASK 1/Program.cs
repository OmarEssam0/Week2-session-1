namespace Week2_TASK_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Student Attendance Evaluation
            string[] attendanceStatus = ["Not Eligible", "Eligible", "Excellent Attendance"];

            Console.WriteLine("Enter Days Of Attend:");
            int daysAttend = Convert.ToInt32(Console.ReadLine());
            if (daysAttend < 10 && daysAttend > 0)
            {
                Console.WriteLine($"attendance status {attendanceStatus[0]}");
            }
            else if (daysAttend >= 10 && daysAttend <= 19)
            {
                Console.WriteLine($"attendance status {attendanceStatus[1]}");
            }
            else if (daysAttend >= 20)
            {
                Console.WriteLine($"attendance status {attendanceStatus[2]}");
            }
            else
            {
                Console.WriteLine("Invalid Number");
            }

        }
    }
}
 