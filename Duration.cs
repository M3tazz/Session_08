using System;
using System.Collections.Generic;
using System.Text;

namespace Session_08
{
    public class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Duration(int h, int m, int s)
        {
            Hours = h;
            Minutes = m;
            Seconds = s;
        }

        public Duration(int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            totalSeconds %= 3600;

            Minutes = totalSeconds / 60;
            Seconds = totalSeconds % 60;
        }

        public override string ToString()
        {
            return $"Hours: {Hours}, Minutes :{Minutes}, Seconds :{Seconds}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Duration d)
                return Hours == d.Hours &&
                       Minutes == d.Minutes &&
                       Seconds == d.Seconds;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Hours, Minutes, Seconds);
        }
        public static Duration operator +(Duration d1, Duration d2)
        {
            int total =
                d1.ToSeconds() + d2.ToSeconds();

            return new Duration(total);
        }

        public static Duration operator +(Duration d1, int seconds)
        {
            return new Duration(d1.ToSeconds() + seconds);
        }

        public static Duration operator +(int seconds, Duration d1)
        {
            return new Duration(d1.ToSeconds() + seconds);
        }

        public static Duration operator -(Duration d1, Duration d2)
        {
            return new Duration(d1.ToSeconds() - d2.ToSeconds());
        }

        public static Duration operator ++(Duration d)
        {
            return new Duration(d.ToSeconds() + 60);
        }

        public static Duration operator --(Duration d)
        {
            return new Duration(d.ToSeconds() - 60);
        }

        public static bool operator >(Duration d1, Duration d2)
        {
            return d1.ToSeconds() > d2.ToSeconds();
        }

        public static bool operator <(Duration d1, Duration d2)
        {
            return d1.ToSeconds() < d2.ToSeconds();
        }

        public static bool operator >=(Duration d1, Duration d2)
        {
            return d1.ToSeconds() >= d2.ToSeconds();
        }

        public static bool operator <=(Duration d1, Duration d2)
        {
            return d1.ToSeconds() <= d2.ToSeconds();
        }

        public static implicit operator bool(Duration d)
        {
            return d.ToSeconds() > 0;
        }

        public static explicit operator DateTime(Duration d)
        {
            return new DateTime().AddSeconds(d.ToSeconds());
        }

        private int ToSeconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }
    }
}

