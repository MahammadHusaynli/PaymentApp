namespace PaymentApp
{
    internal class Program
    {
        public delegate int Payment(int a);
        static void Main(string[] args)
        {
            Payment payment = null;

            Random rand = new Random();
            int amount = rand.Next(1, 1000);
            Console.WriteLine($"Amount to be paid: {amount}");

            Console.WriteLine("Select Payment Method: 1. Card 2. Cheque 3. Crypto 4. Cash");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Total Amount:");
                    payment = WithCard;

                    break;
                case 2:
                    Console.WriteLine("Total Amount:");
                    payment = WithCheque;
                    break;
                case 3:
                    Console.WriteLine("Total Amount:");
                    payment = WithCrypto;
                    break;
                case 4:
                    Console.WriteLine("Total Amount:");
                    payment = Cash;
                    return;
                default:
                    Console.WriteLine("Invalid Choice. Try Again.");
                    break;

            }
            int response = payment(amount);
            Console.WriteLine(response);
        }

        static int Cash(int a)
        {
            int amount = a;
            return amount;
        }

        static int WithCard(int a)
        {
            int amount = a;
            double returnAmount = amount * 0.5 / 100;
            double totalAmount = amount - returnAmount;
            return (int)totalAmount;
        }
        static int WithCheque(int a)
        {
            int amount = a;
            double returnAmount = amount * 1.5 / 100;
            double totalAmount = amount - returnAmount;
            return (int)totalAmount;
        }
        static int WithCrypto(int a)
        {
            int amount = a;
            double returnAmount = amount * 4.5 / 100;
            double totalAmount = amount - returnAmount;
            return (int)totalAmount;
        }
    }
}