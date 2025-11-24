namespace StudentProject.BLL.Models
{
    public class SoftwareDeveloper
    {
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";

        public void StudyOnline(bool hasInternet)
        {
            if (hasInternet)
                Console.WriteLine("Програміст навчається онлайн");
            else
                Console.WriteLine("Немає зєднання. Навчання неможливе");
        }

        public void RideBicycle()
        {
            Console.WriteLine("Програміст катається на велосипеді");
        }
    }
}
