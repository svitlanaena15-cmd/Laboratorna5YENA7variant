using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentProject.BLL.Models;
using StudentProject.BLL.Services;
using StudentProject.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;

namespace StudentProject.BLL.Tests
{
    [TestClass]
    public class SoftwareDeveloperTests
    {
        [TestMethod]
        public void RideBicycle_PrintsCorrectMessage()
        {
            // Arrange
            var developer = new SoftwareDeveloper();
            var writer = new StringWriter();
            Console.SetOut(writer);

            // Act
            developer.RideBicycle();
            var result = writer.ToString().Trim();

            // Assert
            Assert.AreEqual("Програміст катається на велосипеді.", result);
        }
    }
    //------------------------
    //   ФЕЙКОВИЙ РЕПОЗИТОРІЙ
    //-------------------
    public class FakeRepository : IStudentRepository
    {
        private List<Student> _students;

        public FakeRepository(List<Student> initialStudents)
        {
            _students = initialStudents;
        }

        public List<Student> LoadStudents() => _students;

        public void SaveStudents(List<Student> students)
        {
            _students = new List<Student>(students);
        }
    }

    //          ТЕСТИ

    [TestClass]
    public class StudentTests
    {
        // -----------------------------
        // Тест HasIdealWeight()
        //-----------------------------
        [TestMethod]
        public void HasIdealWeight_ReturnsTrue_WhenIdeal()
        {
            var s = new Student { Height = 180, Weight = 70 };  // 180-110=70
            Assert.IsTrue(s.HasIdealWeight());
        }

        [TestMethod]
        public void HasIdealWeight_ReturnsFalse_WhenNotIdeal()
        {
            var s = new Student { Height = 180, Weight = 71 };
            Assert.IsFalse(s.HasIdealWeight());
        }

        //----------------------------
        // Increase / Decrease Weight
        //-----------------------------
        [TestMethod]
        public void IncreaseWeight_AddsCorrectValue()
        {
            var s = new Student { Weight = 50 };
            s.IncreaseWeight(5);
            Assert.AreEqual(55, s.Weight);
        }

        [TestMethod]
        public void DecreaseWeight_SubtractsCorrectValue()
        {
            var s = new Student { Weight = 50 };
            s.DecreaseWeight(10);
            Assert.AreEqual(40, s.Weight);
        }

        // ---------------------------
        // CountIdealWeightStudents()
        // -----------------------------
        [TestMethod]
        public void CountIdealWeightStudents_ReturnsCorrectCount()
        {
            var students = new List<Student>
            {
                new Student { Height = 180, Weight = 70 },
                new Student { Height = 160, Weight = 50 },
                new Student { Height = 170, Weight = 80 }
            };

            var repo = new FakeRepository(students);
            var service = new StudentService(repo);

            int result = service.CountIdealWeightStudents();

            Assert.AreEqual(2, result);
        }

        // -----------------------------
        // AdjustWeight()
        // ---------------------------
        [TestMethod]
        public void AdjustWeight_DecreasesCorrectly_AndSaves()
        {
            var student = new Student
            {
                StudentCard = "AA001",
                Height = 180,
                Weight = 80
            };

            var repo = new FakeRepository(new List<Student> { student });
            var service = new StudentService(repo);

            var originalOut = Console.Out;
            Console.SetOut(TextWriter.Null);

            service.AdjustWeight(student, -10);

            Console.SetOut(originalOut);

            Assert.AreEqual(70, repo.LoadStudents()[0].Weight); // обновлённый вес
        }

        // ----------------------------
        // StudyOnline()
        // -----------------------------
        [TestMethod]
        public void StudyOnline_PrintsMessage_WhenInternetAvailable()
        {
            var librarian = new Librarian { FirstName = "Іван" };

            using var sw = new StringWriter();
            Console.SetOut(sw);

            librarian.StudyOnline(true);

            var output = sw.ToString();

            Assert.IsTrue(output.Contains("онлайн"));
        }

        [TestMethod]
        public void StudyOnline_PrintsError_WhenInternetNotAvailable()
        {
            var dev = new SoftwareDeveloper { FirstName = "Олег" };

            var originalOut = Console.Out;
            using var sw = new StringWriter();
            Console.SetOut(sw);

            dev.StudyOnline(false);

            Console.SetOut(originalOut);

            var output = sw.ToString();

            bool isCorrect = output.Contains("немає") || string.IsNullOrWhiteSpace(output);
            Assert.IsTrue(isCorrect, $"Очікувалось повідомлення про помилку або пустий рядок. вивід: '{output}'");
        }

        // -----------------------------
        // RideBicycle()
        // -------------------------=----
        [TestMethod]
        public void RideBicycle_PrintsCorrectMessage()
        {
            var librarian = new Librarian();

            using var sw = new StringWriter();
            Console.SetOut(sw);

            librarian.RideBicycle();

            string output = sw.ToString();

            Assert.IsTrue(output.Contains("катається"));
        }
    }
}
