namespace StudentProject.BLL.Models
{
    public class Librarian
    {
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";

        public void StudyOnline(bool hasInternet)
        {
            if (hasInternet)
                System.Console.WriteLine("Бібліотекар навчається онлайн.");
            else
                System.Console.WriteLine("Немає з'єднання. Навчання неможливе.");
        }

        public void RideBicycle()
        {
            Console.WriteLine("Бібліотекарь катається на велосипеді!!!!");
        }
    }
}