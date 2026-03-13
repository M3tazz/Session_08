namespace Session_08
{
    class Program
    {
        static void Main()
        {
            // ===== Point3D Test =====
            Point3D P = new Point3D(10, 10, 10);
            Console.WriteLine(P);

            Point3D P1 = new Point3D(5, 5, 5);
            Point3D P2 = new Point3D(5, 5, 5);

            if (P1 == P2)
                Console.WriteLine("Points are Equal");
            else
                Console.WriteLine("Points are NOT Equal");


            // ===== Maths Test =====
            Console.WriteLine("\nMaths Operations:");

            Console.WriteLine(Maths.Add(10, 5));
            Console.WriteLine(Maths.Subtract(10, 5));
            Console.WriteLine(Maths.Multiply(10, 5));
            Console.WriteLine(Maths.Divide(10, 5));


            // ===== Duration Test =====
            Console.WriteLine("\nDuration Test:");

            Duration D1 = new Duration(1, 10, 15);
            Console.WriteLine(D1.ToString());

            Duration D2 = new Duration(7800);
            Console.WriteLine(D2.ToString());

            Duration D3 = new Duration(666);
            Console.WriteLine(D3.ToString());


            // Operators
            D3 = D1 + D2;
            Console.WriteLine(D3.ToString());

            D3 = D1 + 7800;
            Console.WriteLine(D3.ToString());

            D3 = 666 + D3;
            Console.WriteLine(D3.ToString());
        }
    }
}
