namespace SealedClass
{
    interface IEmployee
    {

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Fullname();
        public double Pay();
    }
    class Employee : IEmployee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Employee()
        {
            Id = 0;
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public Employee(int id, string firstName, string lastName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }
        public string Fullname()
        {
            return FirstName + " " + LastName;
        }
        public virtual double Pay()
        {
            double salary;
            Console.WriteLine($"What is {this.Fullname()}'s weekly salary?");
            salary = double.Parse(Console.ReadLine());
            return salary;
        }
        public virtual void Display()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Fullname()}");
        }

    }
    sealed class Executive : Employee
    {
        public string Title { get; set; }
        public double Salary { get; set; }

        public Executive() : base()
        {
            Title = string.Empty;
            Salary = 0;
        }
        public Executive(int id, string firstName, string lastName, string title, double salary) 
            : base(id, firstName, lastName)
        {
            Title = title;
            Salary = salary;
        }
        public override double Pay()
        {
            return Salary;
        }
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Weekly Salary: {Pay():C}");
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee(1, "John", "Pork");
            Console.WriteLine("Employee Details:");
            emp1.Display();
            Console.WriteLine($"Weekly Salary: {emp1.Pay():C}");
            Console.WriteLine();

            Executive exec1 = new Executive(2, "Quandale", "Dingle", "CEO", 5634.65);
            Console.WriteLine("Executive Details:");
            exec1.Display();

            Console.ReadLine();
        }
    }
}
