namespace Assignment01_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
             * Create an enum called "WeekDays" with the days of the week (Monday to Sunday)
             * as its members. Then, write a C# program that prints out all the days of 
             * the week using this enum.
             */
            //foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine($"{day} - {(int)day}");
            //}
            #endregion

            #region Question 2
            /*
             * 2- Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person"
             * objects and populate it with data. Then, write a C# program to display the details of all 
             * the persons in the array.
             */
            //Person[] persons = new Person[3];
            //persons[0] = new () { Name="Mahdi", Age=22};
            //persons[1] = new () { Name="Ibrahim", Age=57};
            //persons[2] = new () { Name="Amal", Age=17};

            //foreach (Person person in persons)
            //{
            //    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            //}
            #endregion

            #region Question 3
            /*
             * 3- Create an enum called "Season" with the four seasons (Spring, Summer, Autumn, Winter) as 
             * its members. Write a C# program that takes a season name as input from the user and displays
             * the corresponding month range for that season. Note range for seasons ( spring march to may 
             * , summer june to august , autumn September to November , winter December to February)
             */
            //Season season;
            //do
            //{
            //    Console.Write("Enter Season : ");
            //}
            //while (!Enum.TryParse(Console.ReadLine(), out season));

            //string msg = season switch
            //{
            //    Season.Summer => "Range From June to August",
            //    Season.Spring => "Range From March to May",
            //    Season.Autumn => "Range From September to November",
            //    Season.Winter => "Range From December to February",
            //    _ => "No Such Season"
            //};
            //Console.WriteLine(msg);

            #endregion

            #region Question 4
            /*
             * 4- Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.
             * Create Variable from previous Enum to Add and Remove Permission from variable, check 
             * if specific Permission is existed inside variable
             */
            //Permission permission = new Permission();
            //permission |= Permission.Write; // add write
            //Console.WriteLine(permission);
            //permission &= ~Permission.Write; // remove write
            //Console.WriteLine(permission);

            //Console.WriteLine(permission.HasFlag(Permission.Write)); // False (check write)

            #endregion

            #region Question 5
            /*
             * 5. Create an enum called "Colors" with the basic colors (Red, Green, Blue) as its members.
             * Write a C# program that takes a color name as input from the user and displays a message
             * indicating whether the input color is a primary color or not.
             */
            //string color = string.Empty;
            //do
            //{
            //    Console.Write("Enter Color : ");
            //    color = Console.ReadLine();
            //}
            //while (color == string.Empty);

            //if(Enum.TryParse(color, true, out Colors validColor))
            //{
            //    Console.WriteLine($"{validColor} is primary color");
            //} else
            //    Console.WriteLine($"{color} color is not valid color");
            #endregion

            #region Question 6
            /*
             * Create a struct called "Point" to represent a 2D point with properties "X" and "Y". 
             * Write a C# program that takes two points as input from the user and calculates the distance 
             * between them.
             */
            //Point[] points = new Point[2];
            //for (int i = 0; i < points.Length; i++)
            //{
            //    Console.WriteLine($"Data of Point {i+1}");

            //    int x, y;
            //    do
            //    {
            //        Console.Write($"X : ");
            //    }
            //    while (!int.TryParse(Console.ReadLine(), out x));
            //    do
            //    {
            //        Console.Write($"Y : ");
            //    }
            //    while (!int.TryParse(Console.ReadLine(), out y));

            //    points[i] = new() { X = x, Y = y };

            //}

            //double distance = Math.Sqrt(Math.Pow(points[0].X - points[1].X, 2) + Math.Pow(points[0].Y - points[1].Y, 2));

            //Console.WriteLine($"Distance is {distance}");
            #endregion

            #region Question 7
            /*
             * Create a struct called "Person" with properties "Name" and "Age". Write a C# program that 
             * takes details of 3 persons as input from the user and displays the name and age of the
             * oldest person.
             */

            //Person[] people = new Person[3];

            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Enter Data Of Person {i + 1} : ");
            //    string Name = string.Empty;
            //    int Age;
            //    do
            //    {
            //        Console.Write("Name : ");
            //        Name = Console.ReadLine()!;
            //    }
            //    while (Name == string.Empty);

            //    do
            //    {
            //        Console.Write("Age : ");
            //    }
            //    while (!int.TryParse(Console.ReadLine(), out Age));

            //    people[i] = new() { Name = Name, Age=Age };
            //}
            //// get oldest person
            //Person oldest = people[0];
            //for (int i = 0; i < people.Length; i++)
            //{
            //    if (people[i].Age > oldest.Age)
            //        oldest = people[i];
            //}
            //Console.WriteLine(oldest);
            #endregion


        }
    }

    #region Question 1
    internal enum WeekDays
    {
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }
    #endregion

    #region Question 2
    //struct Person
    //{
    //    public string Name { get; set; }
    //    public int Age { get; set; }
    //}
    #endregion

    #region Question 3
    enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }
    #endregion

    #region Question 4
    [Flags]
    enum Permission
    {
        Read = 1,
        Write = 2,
        Delete = 4,
        Execute = 8,
    }
    #endregion

    #region Question 5
    enum Colors
    {
        Red ,
        Green ,
        Blue
    }
    #endregion

    #region Question 6
    struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
    #endregion

    #region Question 7
    struct Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }
    #endregion
}
