using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DateLib;

namespace Tests
{
    [TestClass]
    public class DateTests
    {
        // Звичайний день
        [TestMethod]
        public void AddDay_MiddleOfMonth_NextDay()
        {
            // Arrange
            var a = new Date(10,3,2026);
            // Act
            var actual = a.AddDay().ToString();
            // Assert
            Assert.AreEqual("11.03.2026", actual);
        }

        // Кінець місяця
        [TestMethod]
        public void AddDay_EndOfMonth_NextMonth()
        {
            // Arrange
            var a = new Date(30,4,2026);
            // Act
            var actual = a.AddDay().ToString();
            // Assert
            Assert.AreEqual("01.05.2026", actual);
        }

        // Кінець року
        [TestMethod]
        public void AddDay_EndOfYear_NextYear()
        {
            // Arrange
            var a = new Date(31,12,2026);
            // Act
            var actual = a.AddDay().ToString();
            // Assert
            Assert.AreEqual("01.01.2027", actual);
        }

        // 28 лютого, звичайний рік
        [TestMethod]
        public void AddDay_Feb28Common_March()
        {
            // Arrange
            var a = new Date(28,2,2026);
            // Act
            var actual = a.AddDay().ToString();
            // Assert
            Assert.AreEqual("01.03.2026", actual);
        }

        // 28 лютого, високосний рік
        [TestMethod]
        public void AddDay_Feb28Leap_Feb29()
        {
            // Arrange
            var a = new Date(28,2,2028);
            // Act
            var actual = a.AddDay().ToString();
            // Assert
            Assert.AreEqual("29.02.2028", actual);
        }

        // Рік кратний 4
        [TestMethod]
        public void IsLeapYear_DivisibleBy4_True()
        {
            // Arrange
            var a = new Date(1,1,2024);
            // Act
            var actual = a.IsLeapYear();
            // Assert
            Assert.AreEqual(true, actual);
        }

        // Рік кратний 100
        [TestMethod]
        public void IsLeapYear_Century_False()
        {
            // Arrange
            var a = new Date(1,1,1900);
            // Act
            var actual = a.IsLeapYear();
            // Assert
            Assert.AreEqual(false, actual);
        }

        // Рік кратний 400
        [TestMethod]
        public void IsLeapYear_DivisibleBy400_True()
        {
            // Arrange
            var a = new Date(1,1,2000);
            // Act
            var actual = a.IsLeapYear();
            // Assert
            Assert.AreEqual(true, actual);
        }

        // Однакові дати
        [TestMethod]
        public void Equals_SameDate_True()
        {
            // Arrange
            var a = new Date(5,6,2026);
            // Act
            var actual = a.Equals(new Date(5,6,2026));
            // Assert
            Assert.AreEqual(true, actual);
        }

        // Різні дати
        [TestMethod]
        public void Equals_OtherDay_False()
        {
            // Arrange
            var a = new Date(5,6,2026);
            // Act
            var actual = a.Equals(new Date(6,6,2026));
            // Assert
            Assert.AreEqual(false, actual);
        }

        // Порівняння з null
        [TestMethod]
        public void Equals_Null_False()
        {
            // Arrange
            var a = new Date(5,6,2026);
            // Act
            var actual = a.Equals(null);
            // Assert
            Assert.AreEqual(false, actual);
        }

        // Рання дата менша
        [TestMethod]
        public void CompareTo_EarlierYear_Negative()
        {
            // Arrange
            var a = new Date(31,12,2025);
            // Act
            var actual = a.CompareTo(new Date(1,1,2026)) < 0;
            // Assert
            Assert.AreEqual(true, actual);
        }

        // Хеш однакових дат
        [TestMethod]
        public void GetHashCode_Equal_Same()
        {
            // Arrange
            var a = new Date(5,6,2026);
            // Act
            var actual = a.GetHashCode() == new Date(a).GetHashCode();
            // Assert
            Assert.AreEqual(true, actual);
        }

        // Порівняння з відсутньою датою
        [TestMethod]
        public void CompareTo_Null_Throws()
        {
            // Arrange
            var a = new Date(5,6,2026);
            // Act
            Action act = () => a.CompareTo(null);
            // Assert
            Assert.ThrowsException<ArgumentNullException>(act);
        }

        // Неіснуюча дата
        [TestMethod]
        public void Constructor_InvalidDay_Throws()
        {
            // Arrange
            // Act
            Action act = () => new Date(29,2,2026);
            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(act);
        }
    }
}
