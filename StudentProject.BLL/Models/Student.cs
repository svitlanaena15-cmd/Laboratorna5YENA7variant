namespace StudentProject.BLL.Models
{
    /// <summary> Модель студента з базовими даними </summary>
    public class Student
    {
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public int Height { get; set; }
        public int Weight { get; set; }
        public string StudentCard { get; set; } = "";
        public string PassportSeries { get; set; } = "";
        public string PassportNumber { get; set; } = "";

        /// <summary> Збільшує вагу студента та перевіряє на ідеальну вагу </summary>
        public void IncreaseWeight(int kilograms)
        {
            Weight += kilograms;
            // Якщо нова вага ідеальна, можна викликати подію або інше сповіщення
        }

        /// <summary> Зменшує вагу студента та перевіряє на ідеальну вагу </summary>
        public void DecreaseWeight(int kilograms)
        {
            Weight -= kilograms;
            // Якщо нова вага ідеальна, можна викликати подію або інше сповіщення
        }

        /// <summary> Перевіряє, чи є вага ідеальною (Height - 110 == Weight) </summary>
        public bool HasIdealWeight()
        {
            return Weight == Height - 110;
        }

        public void StudyOnline(bool hasInternet)
        {
            if (hasInternet)
                Console.WriteLine("Студент навчається онлайн.");
            else
                Console.WriteLine("Немає з'єднання. Навчання неможливе.");
        }

    }
}
