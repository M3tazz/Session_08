using System;
using System.Collections.Generic;
using System.Text;

namespace Session_08
{
    public class Point3D : IComparable<Point3D>, ICloneable
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        // Default Constructor
        public Point3D() : this(0, 0, 0)
        {
        }

        // Constructor with X,Y
        public Point3D(int x, int y) : this(x, y, 0)
        {
        }

        // Main Constructor
        public Point3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        // Compare for Sorting
        public int CompareTo(Point3D other)
        {
            if (other == null) return 1;

            int result = X.CompareTo(other.X);
            if (result == 0)
                result = Y.CompareTo(other.Y);

            return result;
        }

        // Clone
        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }

        // Override Equals
        public override bool Equals(object obj)
        {
            if (obj is Point3D p)
                return X == p.X && Y == p.Y && Z == p.Z;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        // Operator ==
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, p2))
                return true;

            if (p1 is null || p2 is null)
                return false;

            return p1.Equals(p2);
        }

        // Operator !=
        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }
    }
}
