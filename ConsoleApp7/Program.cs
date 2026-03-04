namespace ConsoleApp7
{

    #region p2
    public enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }
    public struct SeatLocation
    {
        public char Row;
        public int Number;

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}{Number}";
        }
    }
    #endregion
    #region classes
    public class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public SeatLocation Seat;
        private double Price;

         
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

       
        public Ticket(string movieName)
            : this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50)
        {
        }

        

        public double CalcTotal(double taxPercent)
        {
            double total = Price + (Price * taxPercent / 100);
            return total;
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;  
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine("----- Ticket Info -----");
            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Seat: {Seat}");
            Console.WriteLine($"Price: {Price}");
        }
    }
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            /*
             * class:
             * -reference type -يتخزن في Heap -ممكن يكون null
             * struct:
             * -value type - يتخزن فى stack - لا يمكن ان يكون null
             */
            #endregion
            #region q2
            /*
            public:متاح من أي مكان
             أي كلاس يقدر يستخدمه
            private:متاح داخل نفس الكلاس فقط
                         مش باين برا الكلاس
            */
            #endregion
            #region q3
            /*
             * File → New → Project
             * Class Library (.NET)
             * create
             * 
             */
            #endregion
            #region q4
            /*  هي مشروع بيحتوي على كود(Classes – Methods – Interfaces)  
             وبيطلع في صورة DLL   
             وبيستخدمه  أكتر من مشروع.
            --------------------------

              إعادة استخدام الكود (Code Reusability)
   تنظيم المشروع
    فصل المسؤوليات (Separation of Concerns)
    تسهيل الصيانة والتعديل
   مشاركة الكود بين أكتر من تطبيق
            */
            #endregion
            #region part2
            Console.Write("Enter Movie Name: ");
            string movie = Console.ReadLine();

            Console.Write("Enter Ticket Type (Standard, VIP, IMAX): ");
            TicketType type = Enum.Parse<TicketType>(Console.ReadLine(), true);

            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Enter Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Ticket ticket = new Ticket(movie, type, new SeatLocation(row, number), price);

            Console.Write("Enter Tax Percent: ");
            double tax = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discount = double.Parse(Console.ReadLine());

            ticket.ApplyDiscount(ref discount);

            double total = ticket.CalcTotal(tax);

            ticket.PrintTicket();

            Console.WriteLine($"Total After Tax: {total}");
            #endregion
        }
    }
}
