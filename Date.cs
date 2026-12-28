using System;

namespace DateLib
{
    public sealed class Date
    {
        public int Day { get; private set; }
        public int Month { get; private set; }
        public int Year { get; private set; }

        public Date() : this(1, 1, 2000) { }

        public Date(int day, int month, int year)
        {
            if (year < 1 || month < 1 || month > 12 ||
                day < 1 || day > DaysInMonth(month, year))
                throw new ArgumentOutOfRangeException("day", "Некоректна дата");
            Day = day;
            Month = month;
            Year = year;
        }

        public Date(Date other)
        {
            if (other == null) throw new ArgumentNullException("other");
            Day = other.Day;
            Month = other.Month;
            Year = other.Year;
        }

        private static bool Leap(int year)
        {
            return year % 400 == 0 || (year % 4 == 0 && year % 100 != 0);
        }

        private static int DaysInMonth(int month, int year)
        {
            int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            return month == 2 && Leap(year) ? 29 : days[month - 1];
        }

        public bool IsLeapYear()
        {
            return Leap(Year);
        }

        public Date AddDay()
        {
            if (Day < DaysInMonth(Month, Year)) return new Date(Day + 1, Month, Year);
            if (Month < 12) return new Date(1, Month + 1, Year);
            return new Date(1, 1, Year + 1);
        }

        public int CompareTo(Date other)
        {
            if (other == null) throw new ArgumentNullException("other");
            if (Year != other.Year) return Year.CompareTo(other.Year);
            if (Month != other.Month) return Month.CompareTo(other.Month);
            return Day.CompareTo(other.Day);
        }

        public override bool Equals(object obj)
        {
            Date d = obj as Date;
            return d != null && CompareTo(d) == 0;
        }

        public override int GetHashCode()
        {
            return Year * 10000 + Month * 100 + Day;
        }

        public override string ToString()
        {
            return string.Format("{0:00}.{1:00}.{2:0000}", Day, Month, Year);
        }
    }
}
