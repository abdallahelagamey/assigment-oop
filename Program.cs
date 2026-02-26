using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace assigment_oop
{
    internal class Program
    {
        #region part02
        /*  enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }
    struct Seat
    {
        public char Row;
        public int Number;

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}{Number}";
        }
    }
    class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;
        private double Price;


        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            Initialize(movieName, type, seat, price);
        }


        public Ticket(string movieName)
        {
            Initialize(movieName, TicketType.Standard, new Seat('A', 1), 50);
        }


        private void Initialize(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }


        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100);
        }


        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }


        public void PrintTicket(double taxPercent)
        {
            Console.WriteLine($"Movie    : {MovieName}");
            Console.WriteLine($"Type     : {Type}");
            Console.WriteLine($"Seat     : {Seat}");
            Console.WriteLine($"Price    : {Price:F2}");
            Console.WriteLine($"Total ({taxPercent}% tax) : {CalcTotal(taxPercent):F2}");
        }
    } */
        #endregion

        static void Main(string[] args)
        {
            #region part1
            #region Question01
            /*class type is a reference type,stored in heap memory and support inheritance and allowed constractor
             struct type is a value type,stored in stack memory and not support inheritance and not allowed constractor

            //example;

             //Class 
            Person p1 = new Person();
            p1.Name = "Ali";

            Person p2 = p1;
            p2.Name = "Omar";

            Console.WriteLine(p1.Name); 

            // emaple;

            // Struct 
            Point pt1;
            pt1.X = 5;
            pt1.Y = 10;

            Point pt2 = pt1;
            pt2.X = 20;

            Console.WriteLine(pt1.X);


             */

            #endregion
            #region Question 02
            /*
             private  accessible only within the class or struct in which it is declared.
            public accessible from any where in the program.

            // example;

            class Student
            {
            public string Name;    
            private double Grade;   

            public void SetGrade(double g)
            {
            Grade = g;
            }

            public void Print()
            {
            Console.WriteLine($"Name: {Name}, Grade: {Grade}");
            }
            }

            class Program
            {
            static void Main()
            {
            Student s = new Student();
            s.Name = "Ahmed";   // Allowed
            // s.Grade = 90;    // ERROR (private)

            s.SetGrade(90);
            s.Print();
            }
            }
             */
            #endregion
            #region Question 03
            /* how to create class library project in visual studio
            click create new project
            choose class library(.NET)
            write name of the  project
            click create 
            how to use class library project in visual studio
            click on the project that you want to use the class library in
            click add > project reference
            check the box next to the class library project you want to reference

             */
            #endregion
            #region Question 04
            /*
             class library is classes, methods, and functions compiled into a DLL file.

             we use class library to make the code reuse  organize 
            */
            #endregion

            #endregion

            #region part2
            /*
            Console.Write("Enter Movie Name: ");
            string movie = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            TicketType type = (TicketType)int.Parse(Console.ReadLine());

            Console.Write("Enter Seat Row : ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Enter Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discount = double.Parse(Console.ReadLine());

            Seat seat = new Seat(row, number);
            Ticket ticket = new Ticket(movie, type, seat, price);

            Console.WriteLine("\n===== Ticket Info =====");
            ticket.PrintTicket(14);

            Console.WriteLine("\n===== After Discount =====");
            Console.WriteLine($"Discount Before : {discount:F2}");

            ticket.ApplyDiscount(ref discount);

            Console.WriteLine($"Discount After  : {discount:F2}");
            ticket.PrintTicket(14);*/
            #endregion


        }
}
}
