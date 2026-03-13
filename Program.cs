using day_1;
// ================= TASK 1 - PERSON =================
// Console.Write("Enter your FirstName: ");
// string firstName = Console.ReadLine();
// Console.Write("Enter your LastName: ");
// string lastName = Console.ReadLine();
// Console.Write("Enter your Age: ");
// int age = Convert.ToInt32(Console.ReadLine());

// Person person = new Person(firstName, lastName, age);
// Console.WriteLine(person.GetInfo());

// ================= TASK 2 - POST =================
// Post post = new Post();
// post.SetPost("It is Post");
// post.AddLike();
// post.AddLike();
// post.AddComment("Super");
// post.AddComment("Great");
// Console.WriteLine(post.GetInfo());

// ================= TASK 3 - PLAYER =================
// Console.Write("Enter player's name: ");
// string playerName = Console.ReadLine();
// Console.Write("Enter player's number: ");
// int playerNumber = Convert.ToInt32(Console.ReadLine());
// Console.Write("Enter player's position: ");
// string playerPosition = Console.ReadLine();
// Console.Write("Enter player's team: ");
// string playerTeam = Console.ReadLine();

// Player player = new Player(playerName, playerNumber, playerPosition, playerTeam);
// Console.WriteLine(player.GetInfo());

// player.ScoreGoal();
// player.AssistGoal("Neymar");

// ================= TASK 4 - EMPLOYEE =================
// Console.Write("Enter employee's FirstName: ");
// string empFirstName = Console.ReadLine();
// Console.Write("Enter employee's LastName: ");
// string empLastName = Console.ReadLine();
// Console.Write("Enter employee's Age: ");
// int empAge = Convert.ToInt32(Console.ReadLine());
// Console.Write("Enter employee's Position: ");
// string empPosition = Console.ReadLine();
// Console.Write("Enter employee's Salary: ");
// decimal empSalary = Convert.ToDecimal(Console.ReadLine());

// Employee emp = new Employee(empFirstName, empLastName, empAge, empPosition);
// emp.SetSalary(empSalary);
// Console.WriteLine(emp.GetInfo());

// Console.Write("Set a new Salary: ");
// decimal newSalary = Convert.ToDecimal(Console.ReadLine());
// emp.SetSalary(newSalary);
// Console.WriteLine(emp.GetInfo());


// ================ HOMETASK-1 =============

// ================= TASK 1 - PERSON =================
// Person1 person = new Person1();
// person.FirstName = "Shahrom";
// person.LastName = "Sharipov";
// person.Age = 25;
// person.Address = "Dushanbe";

// Console.WriteLine("My name is " + person.GetFullName());
// Console.WriteLine("My birth year is " + person.GetBirthYear() + ".");
// Console.WriteLine();

// ================= TASK 2 - RECTANGLE =================
// Rectangle rect = new Rectangle();
// rect.Width = 7;
// rect.Height = 5;
// Console.WriteLine("Area = " + rect.GetArea());

// rect.Width = 10;
// rect.Height = 8;
// Console.WriteLine("New Area = " + rect.GetArea());
// Console.WriteLine();

// ================= TASK 3 - STUDENT =================
// Student[] students = new Student[5];

// students[0] = new Student("Shahrom Sharipov", 9, new int[] { 85, 75, 80 });
// students[1] = new Student("Abdulloh Abdulloev", 10, new int[] { 70, 75, 80 });
// students[2] = new Student("Nurullo Sulaymonov", 11, new int[] { 95, 95, 95 });
// students[3] = new Student("Alijoni Zabiri", 12, new int[] { 90, 90, 90 });
// students[4] = new Student("Olimjon Tojiev", 9, new int[] { 85, 85, 85 });

// for (int i = 0; i < students.Length; i++)
// {
//     double avg = students[i].GetAverage();
//     string name = students[i].Name;
//     int grade = students[i].GradeLevel;

//     if (avg > 85)
//     {
//         Console.WriteLine("Congratulations " + name + " on achieving above average scores (" + avg + ") in grade " + grade + "!");
//         Console.WriteLine("Keep up the good work!");
//     }
//     else if (avg < 70)
//     {
//         Console.WriteLine(name + ", if you're having difficulties with your studies, don't hesitate to seek help.");
//         Console.WriteLine("Your current average score is " + avg + " in grade " + grade + ".");
//     }
//     else
//     {
//         Console.WriteLine("Congratulations " + name + " on achieving an average score of " + avg + " in grade " + grade + "!");
//         Console.WriteLine("Keep working hard for even better results!");
//     }
//     Console.WriteLine("------------------------------------------------");
// }
// Console.WriteLine();

// ================= TASK 4 - CAR =================
// Car myCar = new Car("Toyota", "Camry", 2022);

// Console.WriteLine("Make: " + myCar.Make);
// Console.WriteLine("Model: " + myCar.Model);
// Console.WriteLine("Year: " + myCar.Year);
// Console.WriteLine("Mileage: " + myCar.Mileage + " miles");
// Console.WriteLine("Fuel level: " + myCar.Fuel + " gallons");

// myCar.Drive(100);
// myCar.AddFuel(10);

// Console.WriteLine("\nAfter the trip and refueling:");
// Console.WriteLine("Mileage: " + myCar.Mileage + " miles");
// Console.WriteLine("Fuel level: " + myCar.Fuel + " gallons");


