namespace Assignment01_Part_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------------------------------------------------
            // -----------------------{Part 02 }------------------
            // ---------------------------------------------------
            // Question 6

            Employee[] employees = new Employee[3];

            //employees[0] = new Employee(1, "Mahdi", SecurityLevel.Guest, new HiringDate(29, 04, 2003), 3000, 'M');
            //employees[1] = new Employee(2, "Maha", SecurityLevel.DBA, new HiringDate(1, 1, 2010), 10000, 'F');
            //employees[2] = new Employee(3, "Fayez",
            //    SecurityLevel.DBA|SecurityLevel.Secretary|SecurityLevel.Developer|SecurityLevel.Guest,
            //    new HiringDate(1, 1, 2010), 7000, 'M');

            for (int i = 0; i < employees.Length; i++)
            {
                Console.WriteLine($"Dat Of Employee {i+1} : ");
                int id;
                do
                {
                    Console.Write("Id : ");
                }
                while (!int.TryParse(Console.ReadLine(), out id));
                //------
                string name = string.Empty;
                do
                {
                    Console.Write("Name: ");
                    name = Console.ReadLine()!;
                }
                while (name == string.Empty);
                //------
                SecurityLevel securityLevel;
                do
                {
                    Console.Write("Security Level: ");
                }
                while (!Enum.TryParse(Console.ReadLine(), false, out securityLevel));
                //------
                Console.WriteLine("Enter Date: ");
                int day;
                do
                {
                    Console.Write("-------Day : ");
                }
                while (!int.TryParse(Console.ReadLine(), out day) || (day <= 0 || day > 30));
                int month;
                do
                {
                    Console.Write("-------Month : ");
                }
                while (!int.TryParse(Console.ReadLine(), out month) || (month>12 || month < 0));
                int year;
                do
                {
                    Console.Write("-------Year : ");
                }
                while (!int.TryParse(Console.ReadLine(), out year) || (year>DateTime.Now.Year && year < 2000));
                HiringDate hiringDate = new HiringDate(day, month, year);
                //---------
                decimal salary;
                do
                {
                    Console.Write("Salary : ");
                }
                while (!decimal.TryParse(Console.ReadLine(), out salary));
                //----------
                char gender;
                do
                {
                    Console.Write("Gender: ");
                    gender = Console.ReadLine()![0];
                }
                while (gender!='M' && gender!='F');
                //------
                employees[i] = new Employee(id, name, securityLevel, hiringDate, salary, gender);
            }

            // print array
            for (int i = 0; i < employees.Length; i++)
            {
                Console.WriteLine(employees[i]);
            }

        }
    }

    #region Question 1 
    class Employee
    {
        #region Old Way (Setter Getter)
        //private int _id;
        //public int GetId() => _id;
        //public void SetId(int value) => _id = value;


        //private string _name;
        //public string GetName() => _name;
        //public void SetName(string value) => _name = value;


        //private SecurityLevel _securityLevel;
        //public SecurityLevel GetSecurityLevel() => _securityLevel;
        //public void SetSecurityLevele(SecurityLevel value) => _securityLevel = value;


        //private HiringDate _hireDate;
        //public HiringDate GetDate() => _hireDate;
        //public void SetDate(HiringDate value) => _hireDate = value;


        //private decimal _salary;
        //public decimal GetSalary() => _salary;
        //public void SetSalary(decimal value) => _salary = value;


        //private char _gender;
        //public char GetGender() => _gender;
        //public void SetGender(char value)
        //{
        //    if (value == 'M' || value == 'F')
        //    {
        //        _gender = value;
        //    }
        //}


        #endregion

        #region New Way (Setter Getter)
        public int Id { get; set; }
        public string Name { get; set; }
        public SecurityLevel SecurityLevel { get; set; }
        public HiringDate HireDate { get; set; }
        public decimal Salary { get; set; }
        #region Question 3
        /*
         * We need to restrict the Gender field to be only M or F [Male or Female] 
         */
        private char _gender;

        public char Gender
        {
            get { return _gender; }
            set
            {
                if (value == 'M' || value == 'F' || value == 'm' || value == 'f')
                    _gender = value;
                else
                    Console.WriteLine("Option Not valid");
            }
        }
        #endregion
        #endregion

        // Constructor
        public Employee(int id, string name, SecurityLevel securityLevel, HiringDate hireDate, decimal salary, char gender)
        {
            Id = id;
            Name = name;
            SecurityLevel = securityLevel;
            HireDate = hireDate;
            Salary = salary;
            Gender = gender;
        }

        #region Question 5
        /*
         * We want to provide the Employee Class to represent Employee data in a string Form 
         * (override ToString ()), display employee salary in a currency format.
         * [ use String.Format Function]
         */
        public override string ToString()
        {
            return string.Format(
            "Id: {0}, Name: {1}, SecurityLevel: {2}, HireDate: {3}, Salary: {4:C}, Gender: {5}",
            Id, Name, SecurityLevel, HireDate, Salary, Gender);
        }
        #endregion
    }
    #endregion

    #region Question 2
    /*
     * Develop a Class to represent the Hiring Date Data: consisting of fields to hold the day,
     * month and Years.
     */
    class HiringDate
    {
        private int _day;
        private int _month;
        private int _year;

        

        public int Day
        {
            get { return _day; }
            set { _day = value; }
        }
        public int Month
        {
            get { return _month; }
            set { _month = value; }
        }
        public int Year
        {
            get { return _year; }
            set { _year = value; }
        }

        public HiringDate(int day, int month, int year)
        {
            _day = day;
            _month = month;
            _year = year;
        }

        public override string ToString()
        {
            return $"{_day}-{_month}-{_year}";
        }

    }
    #endregion


    #region Question 4
    /*
     * Assign the following security privileges to the employee (guest, Developer, secretary and DBA) 
     * in a form of Enum
     */
    [Flags]
    enum SecurityLevel
    {
        Guest = 1,
        Developer = 2,
        Secretary = 4,
        DBA = 8,
        All = 15,
    }
    #endregion

}
