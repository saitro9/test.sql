using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Uber
{
    public class Driver
    {
        public string name { get; set; }
        public string licence { get; set; }
        public int id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public int yob { get; set; }
        public int trips { get; set; }

        public int earnings { get; set; }
        public List<Rated> rating { get; set; } = new List<Rated>();
        public Vehicle vehicle { get; set; }

    }


    public class Rated
    {
        public int points { get; set; }
        public string Comments { get; set; }
        public string namePassenger { get; set; }
        public DateTime date { get; set; }

    }
    public enum UserRole
    {
        Passenger,
        Driver
    }

    public class Vehicle
    {

        public string carname { get; set; }

        public int model { get; set; }

        public string numberplate { get; set; }
        public string colour { get; set; }
    }

    public class Passenger
    {
        public string name { get; set; }
        public int age { get; set; }
        public int yob { get; set; }
        public int id { get; set; }
        public string guarname { get; set; }
        public string username { get; set; }
        public string password { get; set; }

        public void Age()
        {
            if (age > 0 && age < 18)
            {
                Console.WriteLine("Guardian required.");
                Console.Write("Enter guardian name: ");
                guarname = Console.ReadLine();
            }
        }

        public double Discount()//Getting discount per age
        {
            if (age >= 40 && age < 50)
            {
                return 0.11;
            }
            else if (age >= 50)
            {
                return 0.15;
            }
            else
            {
                return 0;
            }


        }
    }

    public class Transport
    {
        public Passenger Passenger { get; set; }
        public Driver Driver { get; set; }
        public int choice { get; set; }
        public int choice2 { get; set; }
        public string startlocation { get; set; }
        public string finallocation { get; set; }
        public double price { get; set; }
        public double finalprice { get; set; }
        public string paymeth { get; set; }
        public DateTime tripDate { get; set; }
        public double discountamount { get; set; }

        public bool TransportMethod()
        {
            //Handling all pickup locations
            if (choice == choice2)
            {
                Console.WriteLine("You cannot choose the same location twice.");
                return false;
            }
            if (choice == 1)//Umlazi
            {
                switch (choice2)
                {
                    case 2: price = 200; break;
                    case 3: price = 500; break;
                    case 4: price = 150; break;
                    case 5: price = 600; break;
                    case 6: price = 220; break;
                    case 7: price = 170; break;
                    case 8: price = 120; break;
                    case 9: price = 300; break;
                    case 10: price = 100; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Umlazi";
            }
            else if (choice == 2)//Lamontville
            {
                switch (choice2)
                {
                    case 1: price = 200; break;
                    case 3: price = 300; break;
                    case 4: price = 260; break;
                    case 5: price = 400; break;
                    case 6: price = 180; break;
                    case 7: price = 140; break;
                    case 8: price = 170; break;
                    case 9: price = 260; break;
                    case 10: price = 80; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Lamontville";
            }
            else if (choice == 3)//Durban
            {
                switch (choice2)
                {
                    case 1: price = 500; break;
                    case 2: price = 300; break;
                    case 4: price = 160; break;
                    case 5: price = 200; break;
                    case 6: price = 170; break;
                    case 7: price = 270; break;
                    case 8: price = 700; break;
                    case 9: price = 700; break;
                    case 10: price = 80; break;
                    case 99:
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Durban";
            }
            else if (choice == 4)//Wentwoth
            {
                switch (choice2)
                {
                    case 1: price = 150; break;
                    case 2: price = 260; break;
                    case 3: price = 160; break;
                    case 5: price = 300; break;
                    case 6: price = 140; break;
                    case 7: price = 110; break;
                    case 8: price = 150; break;
                    case 9: price = 220; break;
                    case 10: price = 130; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Wentworth";
            }
            else if (choice == 5)//Gateway
            {
                switch (choice2)
                {
                    case 1: price = 600; break;
                    case 2: price = 400; break;
                    case 3: price = 200; break;
                    case 4: price = 300; break;
                    case 6: price = 150; break;
                    case 7: price = 170; break;
                    case 8: price = 900; break;
                    case 9: price = 230; break;
                    case 10: price = 700; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Gateway";
            }
            else if (choice == 6)//KwaMashu
            {
                switch (choice2)
                {
                    case 1: price = 220; break;
                    case 2: price = 180; break;
                    case 3: price = 170; break;
                    case 4: price = 140; break;
                    case 5: price = 150; break;
                    case 7: price = 80; break;
                    case 8: price = 500; break;
                    case 9: price = 300; break;
                    case 10: price = 450; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "KwaMashu";
            }
            else if (choice == 7)//Nanda
            {
                switch (choice2)
                {
                    case 1: price = 170; break;
                    case 2: price = 140; break;
                    case 3: price = 270; break;
                    case 4: price = 110; break;
                    case 5: price = 170; break;
                    case 6: price = 80; break;
                    case 8: price = 450; break;
                    case 9: price = 350; break;
                    case 10: price = 400; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Nanda";
            }
            else if (choice == 8)//Amanzimtoti
            {
                switch (choice2)
                {
                    case 1: price = 120; break;
                    case 2: price = 170; break;
                    case 3: price = 260; break;
                    case 4: price = 150; break;
                    case 5: price = 900; break;
                    case 6: price = 500; break;
                    case 7: price = 450; break;
                    case 9: price = 500; break;
                    case 10: price = 80; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Amanzimtoti";
            }
            else if (choice == 9)//Umhlanga Rocks
            {
                switch (choice2)
                {
                    case 1: price = 500; break;
                    case 2: price = 260; break;
                    case 3: price = 700; break;
                    case 4: price = 220; break;
                    case 5: price = 230; break;
                    case 6: price = 300; break;
                    case 7: price = 350; break;
                    case 8: price = 500; break;
                    case 10: price = 450; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Umhlanga Rocks";
            }
            else if (choice == 10)//Isiphingo
            {
                switch (choice2)
                {
                    case 1: price = 100; break;
                    case 2: price = 120; break;
                    case 3: price = 170; break;
                    case 4: price = 130; break;
                    case 5: price = 100; break;
                    case 6: price = 450; break;
                    case 7: price = 400; break;
                    case 8: price = 80; break;
                    case 9: price = 450; break;
                    default: Console.WriteLine("Invalid destination selection"); return false;
                }
                startlocation = "Isiphingo";
            }

            switch (choice2)//Using switch statement to handle final destination
            {
                case 1: finallocation = "Umlazi"; break;
                case 2: finallocation = "Lamontville"; break;
                case 3: finallocation = "Durban"; break;
                case 4: finallocation = "Wentworth"; break;
                case 5: finallocation = "Gateway"; break;
                case 6: finallocation = "KwaMashu"; break;
                case 7: finallocation = "Nanda"; break;
                case 8: finallocation = "Amanzimtoti"; break;
                case 9: finallocation = "Umhlanga Rocks"; break;
                case 10: finallocation = "Isiphingo"; break;
            }

            discountamount = price * Passenger.Discount();//Getting the discounted price
            finalprice = price - discountamount; //Calculating the price after discount
            tripDate = DateTime.Now;
            return true;
        }

        public void Display()//Method for displaying the details
        {
            Console.Clear();
            Console.WriteLine("Ride details");
            Console.WriteLine($"Name                         : " + Passenger.name);
            Console.WriteLine($"Age                          : " + Passenger.age);

            if (Passenger.age < 18)
            {
                Console.WriteLine($"Guardian Name               : " + Passenger.guarname);
            }

            Console.WriteLine($"From                         : " + startlocation);
            Console.WriteLine($"To                           : " + finallocation);
            Console.WriteLine($"Total Price                  : R" + price);
            Console.WriteLine($"Discount                     : R" + discountamount);
            Console.WriteLine($"Final Price                  : R" + finalprice);

            if (Driver != null && Driver.vehicle != null)
            {
                Console.WriteLine($"******************************************************************");
                Console.WriteLine("*                         Your driver                             *");
                Console.WriteLine($"Name                                 : " + Driver.name);
                Console.WriteLine($"Vehicle Name                         : " + Driver.vehicle.carname);
                Console.WriteLine($"Colour                               : " + Driver.vehicle.colour);
                Console.WriteLine($"Number Plate                         : " + Driver.vehicle.numberplate);

            }

        }

        public void Payment()//Method for handling the payment method
        {
            Console.Clear();
            Console.Write("Enter payment method(card/cash): ");
            paymeth = Console.ReadLine().ToLower();

            switch (paymeth)
            {
                case "card":
                    int cvc;
                    int cardno;
                    Console.Write("Enter Card number: ");
                    string d = Console.ReadLine();
                    if (!int.TryParse(d, out cardno) && (d.Length == 13))
                    {
                        Console.WriteLine("Card number should have 13 digits.");
                        Console.Write("Enter Card number: ");
                        cardno = Convert.ToInt32(Console.ReadLine());
                    }

                    Console.Write("Enter CVC number: ");
                    string c = Console.ReadLine();
                    if (int.TryParse(c, out cvc) && (c.Length == 3))
                    {
                        Console.WriteLine("Payment processed successfully");
                    }
                    else
                    {
                        Console.WriteLine("Wrong cvc number. Please enter a 3 digit cvc.");
                        Console.Write("Enter CVC number: ");
                        cvc = Convert.ToInt32(Console.ReadLine());
                    }
                    break;
                case "cash":
                    Console.WriteLine("Please have cash ready for the driver");
                    break;
                default:
                    Console.WriteLine("Invalid payment method");
                    break;
            }
        }
    }




    public class Rates //Class for rating the driver
    {
        public Transport Transport;
        public int rate { get; set; }
        public string comments { get; set; }
        public string result { get; set; }

        public void RateDriver()
        {
            Console.Clear();
            Console.WriteLine("Ratings Section");
            Console.Write("Enter rating(1 - 5): ");
            rate = Convert.ToInt32(Console.ReadLine());

            switch (rate)
            {
                case 1:
                    result = "Horrible";
                    break;
                case 2:
                    result = "Bad";
                    break;
                case 3:
                    result = "Okay";
                    break;
                case 4:
                    result = "Good";
                    break;
                case 5:
                    result = "Excellent";
                    break;
                default:
                    Console.WriteLine("Invalid input.");
                    return;
            }

            Console.WriteLine($"Rating: " + result);
            Console.Write("Share comments about your trip: ");
            comments = Console.ReadLine();

            if (Transport?.Driver != null && Transport.Passenger != null)//Coming back
            {
                // Add to DB rated table
                try
                {
                    using (var conn = new MySqlConnection(Program.connectionString))
                    {
                        conn.Open();
                        string insert = @"INSERT INTO Rated (driverId, passengerName, points, comments, date)
                                          VALUES (@driverId, @pname, @points, @comments, @date)";
                        using (var cmd = new MySqlCommand(insert, conn))
                        {
                            cmd.Parameters.AddWithValue("@driverId", Transport.Driver.id);
                            cmd.Parameters.AddWithValue("@pname", Transport.Passenger.name);
                            cmd.Parameters.AddWithValue("@points", rate);
                            cmd.Parameters.AddWithValue("@comments", comments);
                            cmd.Parameters.AddWithValue("@date", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error saving rating: " + ex.Message);
                }

                // Also update driver object's rating list for current session
                Transport.Driver.rating.Add(new Rated
                {
                    points = rate,
                    Comments = comments,
                    namePassenger = Transport.Passenger.name,
                    date = DateTime.Now,
                });
            }

            Console.WriteLine("Thank you for your feedback!");
        }
    }



    class Program
    {
        // Update this connection string to match your DB (username/password/database)
        public static string connectionString = "Server=localhost;Database=My.app;Uid=root;Pwd=ObtainPower000.;";

        // we no longer use list storage as permanent source of truth,
        // but we keep temporary local variables similar to your original program:
        Passenger log = null;
        Driver driver = null;

        // helper: get passenger by username/password
        private Passenger GetPassengerByUsernamePassword(string username, string password)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT COUNT(*) FROM Passenger WHERE username=@u";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Passenger
                            {
                                id = reader.GetInt32("id"),
                                name = reader.GetString("name"),
                                age = reader.GetInt32("age"),
                                yob = reader.GetInt32("yob"),
                                guarname = reader.IsDBNull(reader.GetOrdinal("guarname")) ? null : reader.GetString("guarname"),
                                username = reader.GetString("username"),
                                password = reader.GetString("password")
                            };
                        }
                    }
                }
            }
            return null;
        }


        // helper: get driver by username/password (including vehicle and ratings)
        private Driver GetDriverByUsernamePassword(string username, string password)
        {
            Driver d = null;
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT id, name, licence, username, password, yob, trips, earnings FROM Driver WHERE username=@u AND password=@p";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            d = new Driver
                            {
                                id = reader.GetInt32("id"),
                                name = reader.GetString("name"),
                                licence = reader.IsDBNull(reader.GetOrdinal("licence")) ? null : reader.GetString("licence"),
                                username = reader.GetString("username"),
                                password = reader.GetString("password"),
                                yob = reader.GetInt32("yob"),
                                trips = reader.GetInt32("trips"),
                                earnings = reader.GetInt32("earnings"),
                                rating = new List<Rated>()
                            };
                        }
                    }
                }

                if (d != null)
                {
                    // load vehicle if exists
                    string vq = "SELECT carname, model, numberplate, colour FROM Vehicle WHERE driverId=@did LIMIT 1";
                    using (var vcmd = new MySqlCommand(vq, conn))
                    {
                        vcmd.Parameters.AddWithValue("@did", d.id);
                        using (var vreader = vcmd.ExecuteReader())
                        {
                            if (vreader.Read())
                            {
                                d.vehicle = new Vehicle
                                {
                                    carname = vreader.IsDBNull(vreader.GetOrdinal("carname")) ? null : vreader.GetString("carname"),
                                    model = vreader.IsDBNull(vreader.GetOrdinal("model")) ? 0 : vreader.GetInt32("model"),
                                    numberplate = vreader.IsDBNull(vreader.GetOrdinal("numberplate")) ? null : vreader.GetString("numberplate"),
                                    colour = vreader.IsDBNull(vreader.GetOrdinal("colour")) ? null : vreader.GetString("colour")
                                };
                            }
                        }
                    }

                    // load ratings
                    string rq = "SELECT passengerName, points, comments, date FROM Rated WHERE driverId=@did ORDER BY date DESC";
                    using (var rc = new MySqlCommand(rq, conn))
                    {
                        rc.Parameters.AddWithValue("@did", d.id);
                        using (var rreader = rc.ExecuteReader())
                        {
                            while (rreader.Read())
                            {
                                d.rating.Add(new Rated
                                {
                                    namePassenger = rreader.IsDBNull(rreader.GetOrdinal("passengerName")) ? null : rreader.GetString("passengerName"),
                                    points = rreader.IsDBNull(rreader.GetOrdinal("points")) ? 0 : rreader.GetInt32("points"),
                                    Comments = rreader.IsDBNull(rreader.GetOrdinal("comments")) ? null : rreader.GetString("comments"),
                                    date = rreader.IsDBNull(rreader.GetOrdinal("date")) ? DateTime.MinValue : rreader.GetDateTime("date")
                                });
                            }
                        }
                    }
                }
            }
            return d;
        }

        // helper: check username exists
        private bool UsernameExists(string username)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT COUNT(*) FROM (" +
                           "SELECT username FROM Passenger WHERE username=@u " +
                           "UNION ALL " +
                           "SELECT username FROM Driver WHERE username=@u) x";
                using (var cmd = new MySqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    var count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        static void Main(string[] args)
        {
            Program program = new Program();
            program.Dashboard();

            Console.ReadKey();

        }

        public void Dashboard()
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("*");
                Console.WriteLine("* Welcome to Gcaba Brother's Uber ride      *");
                Console.WriteLine("*");
                Console.WriteLine("*                                           *");
                Console.WriteLine("* 1- SignUp             2- LogIn            *");
                Console.WriteLine("*                                           *");
                Console.WriteLine("*");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                // guard parse
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        signup();
                        break;
                    case 2:
                        login();
                        if (log != null)
                        {
                            DashboardPassenger();
                        }
                        else if (driver != null)
                        {
                            DashboardDriver();
                        }
                        break;
                    case 3:
                        Console.WriteLine("Thank you for using our service. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();

            } while (choice != 3);
        }
        void login()
        {
            Console.Clear();

            Console.WriteLine("*");
            Console.WriteLine("* LOGIN                                                *");
            Console.WriteLine("*");
            Console.WriteLine("(Type 'back' to return): ");

            Console.Write("Enter username: ");
            string username = Console.ReadLine();
            if (username.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            // Try passenger
            var p = GetPassengerByUsernamePassword(username, password);
            if (p != null)
            {
                log = p;
                Console.WriteLine("Successful passenger login.");
                return;
            }

            // Try driver
            var d = GetDriverByUsernamePassword(username, password);
            if (d != null)
            {
                driver = d;
                Console.WriteLine("Successful driver login.");
                return;
            }

            Console.WriteLine("Invalid login.");
        }
        void signup()
        {
            Console.Clear();
            Console.WriteLine("*");
            Console.WriteLine("* SIGN UP                                   *");
            Console.WriteLine("*");
            Console.WriteLine("Type 'B' at any prompt to go back to menu");
            Console.WriteLine("");

            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            if (name.Equals("b", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Console.Write("Enter ID: ");
            string idStr = Console.ReadLine();
            if (idStr.Equals("b", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            int id = int.TryParse(idStr, out var parsedId) ? parsedId : 0;

            Console.Write("Enter Year of Birth: ");
            if (!int.TryParse(Console.ReadLine(), out int yob))
            {
                Console.WriteLine("Invalid year.");
                return;
            }
            int age = 2025 - yob;

            string username;
            while (true)
            {
                Console.Write("Enter Username: ");
                username = Console.ReadLine();
                if (username.Equals("b", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
                // Check username in DB
                if (UsernameExists(username))
                {
                    Console.WriteLine("Username already exists. Please choose a different one.");
                }
                else
                {
                    break;
                }
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine();
            if (password.Equals("b", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Determine role: Passenger or Driver
            UserRole newRole = UserRole.Passenger;
            string license = string.Empty;
            bool roleIsValid = false;
            do
            {
                Console.Write("Are you a (P)assenger or (D)river? ");
                string roleChoice = Console.ReadLine();
                if (roleChoice.Equals("P", StringComparison.OrdinalIgnoreCase) || roleChoice.Equals("Passenger", StringComparison.OrdinalIgnoreCase))
                {
                    newRole = UserRole.Passenger;
                    roleIsValid = true;
                }
                else if (roleChoice.Equals("D", StringComparison.OrdinalIgnoreCase) || roleChoice.Equals("Driver", StringComparison.OrdinalIgnoreCase))
                {
                    newRole = UserRole.Driver;
                    Console.Write("Enter your driver's license number: ");
                    license = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(license))
                    {
                        Console.WriteLine("Invalid license number. You cannot register as a driver without a license.");
                        roleIsValid = false;
                    }
                    else
                    {
                        roleIsValid = true;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid role. Please enter 'P' or 'D'.");
                    roleIsValid = false;
                }
            } while (!roleIsValid);

            // Create user based on selected role and save to DB
            if (newRole == UserRole.Driver)
            {
                try
                {
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string q = "INSERT INTO Driver (id, name, licence, username, password, yob, trips, earnings) " +
                                   "VALUES (@id, @name, @licence, @username, @password, @yob, 0, 0)";
                        using (var cmd = new MySqlCommand(q, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@licence", license);
                            cmd.Parameters.AddWithValue("@username", username);
                            cmd.Parameters.AddWithValue("@password", password);
                            cmd.Parameters.AddWithValue("@yob", yob);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    // populate driver object for session
                    driver = new Driver { id = id, name = name, licence = license, username = username, password = password, yob = yob, trips = 0, earnings = 0 };
                    Console.WriteLine("Driver registration successful.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error registering driver: " + ex.Message);
                }
            }
            else
            {
                try
                {
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string q = "INSERT INTO Passenger (id, name, age, yob, guarname, username, password) " +
                                   "VALUES (@id, @name, @age, @yob, @guarname, @username, @password)";
                        using (var cmd = new MySqlCommand(q, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@age", age);
                            cmd.Parameters.AddWithValue("@yob", yob);
                            cmd.Parameters.AddWithValue("@guarname", (string)null); // default null
                            cmd.Parameters.AddWithValue("@username", username);
                            cmd.Parameters.AddWithValue("@password", password);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    Passenger passenger = new Passenger();
                    passenger.name = name;
                    passenger.username = username;
                    passenger.password = password;
                    passenger.age = age;
                    passenger.yob = yob;
                    passenger.id = id;
                    passenger.Age(); // will prompt for guardian if needed; update DB if guardian provided
                    if (!string.IsNullOrWhiteSpace(passenger.guarname))
                    {
                        using (var conn = new MySqlConnection(connectionString))
                        {
                            conn.Open();
                            string uq = "UPDATE Passenger SET guarname=@g WHERE id=@id";
                            using (var cmd = new MySqlCommand(uq, conn))
                            {
                                cmd.Parameters.AddWithValue("@g", passenger.guarname);
                                cmd.Parameters.AddWithValue("@id", passenger.id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    log = passenger;
                    Console.WriteLine("Passenger registration successful.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error registering passenger: " + ex.Message);
                }
            }
        }

        void DashboardPassenger()
        {
            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("");
                Console.WriteLine("* Welcome to Passenger's Dashboard                                   *");
                Console.WriteLine("");
                Console.WriteLine("*                                                                    *");
                Console.WriteLine("*     1- Request a Ride              2- Rate Trip                    *");
                Console.WriteLine("*                                                                    *");
                Console.WriteLine("*     3- Show Ride Details           4- Back to Main Menu            *");
                Console.WriteLine("*                                                                    *");
                Console.WriteLine("");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Ride();
                        break;
                    case 2:
                        show();
                        break;
                    case 3:
                        rating();
                        break;
                    case 4:
                        Console.WriteLine("Thank you for using our service. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();

            } while (choice != 4);
        }
        void show()
        {
            // Show rides for logged-in passenger - read from DB
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"SELECT t.id, t.startlocation, t.finallocation, t.price, t.finalprice, t.paymeth, t.tripDate, d.id as driverId, d.name as driverName, v.carname, v.colour, v.numberplate
                                 FROM Transport t
                                 LEFT JOIN Driver d ON t.driverId = d.id
                                 LEFT JOIN Vehicle v ON v.driverId = d.id
                                 WHERE t.passengerId = @pid
                                 ORDER BY t.tripDate DESC";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", log.id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine("Ride details");
                                Console.WriteLine($"From: {reader.GetString("startlocation")} To: {reader.GetString("finallocation")}");
                                Console.WriteLine($"Total Price: R{reader.GetDouble("price")}");
                                Console.WriteLine($"Final Price: R{reader.GetDouble("finalprice")}");
                                Console.WriteLine($"Payment Method: {reader.GetString("paymeth")}");
                                Console.WriteLine($"Date: {reader.GetDateTime("tripDate")}");
                                if (!reader.IsDBNull(reader.GetOrdinal("driverName")))
                                {
                                    Console.WriteLine("Driver: " + reader.GetString("driverName"));
                                    Console.WriteLine("Vehicle: " + reader.GetString("carname") + " " + reader.GetString("colour"));
                                    Console.WriteLine("Number plate: " + reader.GetString("numberplate"));
                                }
                                Console.WriteLine("--------------------------------------------------");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error showing rides: " + ex.Message);
            }
        }

        void Locations(Transport transport)
        {
            Console.Clear();
            int choice, choice2;
            Console.WriteLine("Pickup Location");
            Console.WriteLine("1. Umlazi");
            Console.WriteLine("2. Lamontville");
            Console.WriteLine("3. Durban");
            Console.WriteLine("4. Wentworth");
            Console.WriteLine("5. Gateway");
            Console.WriteLine("6. KwaMashu");
            Console.WriteLine("7. Nanda");
            Console.WriteLine("8. Amanzimtoti");
            Console.WriteLine("9. Mhlanga Rocks");
            Console.WriteLine("10. Isiphingo");
            Console.WriteLine("99. Back");

            Console.Write("Select pickup location: ");
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            transport.choice = choice;
            if (transport.choice == 99)
            {
                return;
            }
            Console.WriteLine("Dropoff Location");
            Console.WriteLine("1. Umlazi");
            Console.WriteLine("2. Lamontville");
            Console.WriteLine("3. Durban");
            Console.WriteLine("4. Wentworth");
            Console.WriteLine("5. Gateway");
            Console.WriteLine("6. KwaMashu");
            Console.WriteLine("7. Nanda");
            Console.WriteLine("8. Amanzimtoti");
            Console.WriteLine("9. Mhlanga Rocks");
            Console.WriteLine("10. Isiphingo");
            Console.WriteLine("99. Back");

            Console.Write("Select dropoff location: ");
            if (!int.TryParse(Console.ReadLine(), out choice2))
            {
                Console.WriteLine("Invalid selection.");
                return;
            }
            transport.choice2 = choice2;
            if (transport.choice2 == 99)
            {
                return;
            }
        }
        void Ride()
        {
            Transport transport = new Transport { Passenger = log };
            Locations(transport);

            if (transport.choice == 99 || transport.choice2 == 99) return;

            if (transport.TransportMethod())
            {
                // Find a driver with a registered vehicle (first available). Query DB
                try
                {
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string q = @"SELECT d.id, d.name, d.licence, d.username, d.password, d.yob, d.trips, d.earnings,
                                            v.carname, v.model, v.numberplate, v.colour
                                     FROM Driver d
                                     INNER JOIN Vehicle v ON v.driverId = d.id
                                     LIMIT 1";
                        using (var cmd = new MySqlCommand(q, conn))
                        {
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    Driver assigned = new Driver
                                    {
                                        id = reader.GetInt32("id"),
                                        name = reader.GetString("name"),
                                        licence = reader.IsDBNull(reader.GetOrdinal("licence")) ? null : reader.GetString("licence"),
                                        username = reader.GetString("username"),
                                        password = reader.GetString("password"),
                                        yob = reader.GetInt32("yob"),
                                        trips = reader.GetInt32("trips"),
                                        earnings = reader.GetInt32("earnings"),
                                        vehicle = new Vehicle
                                        {
                                            carname = reader.IsDBNull(reader.GetOrdinal("carname")) ? null : reader.GetString("carname"),
                                            model = reader.IsDBNull(reader.GetOrdinal("model")) ? 0 : reader.GetInt32("model"),
                                            numberplate = reader.IsDBNull(reader.GetOrdinal("numberplate")) ? null : reader.GetString("numberplate"),
                                            colour = reader.IsDBNull(reader.GetOrdinal("colour")) ? null : reader.GetString("colour")
                                        }
                                    };
                                    transport.Driver = assigned;

                                    // update driver's trips and earnings in DB and locally
                                    int newTrips = assigned.trips + 1;
                                    int newEarnings = assigned.earnings + (int)transport.finalprice;

                                    reader.Close();
                                    string upd = "UPDATE Driver SET trips=@trips, earnings=@earn WHERE id=@id";
                                    using (var ucmd = new MySqlCommand(upd, conn))
                                    {
                                        ucmd.Parameters.AddWithValue("@trips", newTrips);
                                        ucmd.Parameters.AddWithValue("@earn", newEarnings);
                                        ucmd.Parameters.AddWithValue("@id", assigned.id);
                                        ucmd.ExecuteNonQuery();
                                    }

                                    transport.Driver.trips = newTrips;
                                    transport.Driver.earnings = newEarnings;

                                    Console.WriteLine("Your Driver: " + transport.Driver.name);
                                    Console.WriteLine("Vehicle: " + transport.Driver.vehicle.colour + " " + transport.Driver.vehicle.carname);
                                    Console.WriteLine("Number plate: " + transport.Driver.vehicle.numberplate);
                                }
                                else
                                {
                                    Console.WriteLine("No available drivers with vehicles.");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error assigning driver: " + ex.Message);
                }

                transport.Payment();

                // Save transport in DB
                try
                {
                    using (var conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string insert = @"INSERT INTO Transport (passengerId, driverId, choice, choice2, startlocation, finallocation, price, finalprice, paymeth, tripDate, discountamount)
                                          VALUES (@pid, @did, @choice, @choice2, @start, @final, @price, @finalprice, @paymeth, @tripDate, @discount)";
                        using (var cmd = new MySqlCommand(insert, conn))
                        {
                            cmd.Parameters.AddWithValue("@pid", transport.Passenger.id);
                            cmd.Parameters.AddWithValue("@did", transport.Driver != null ? (object)transport.Driver.id : DBNull.Value);
                            cmd.Parameters.AddWithValue("@choice", transport.choice);
                            cmd.Parameters.AddWithValue("@choice2", transport.choice2);
                            cmd.Parameters.AddWithValue("@start", transport.startlocation);
                            cmd.Parameters.AddWithValue("@final", transport.finallocation);
                            cmd.Parameters.AddWithValue("@price", transport.price);
                            cmd.Parameters.AddWithValue("@finalprice", transport.finalprice);
                            cmd.Parameters.AddWithValue("@paymeth", transport.paymeth ?? "cash");
                            cmd.Parameters.AddWithValue("@tripDate", transport.tripDate);
                            cmd.Parameters.AddWithValue("@discount", transport.discountamount);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error saving transport: " + ex.Message);
                }
            }

        }
        void rating()
        {
            // Get completed trips for this passenger that have a driver
            List<Transport> completed = new List<Transport>();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"SELECT t.id, t.startlocation, t.finallocation, t.price, t.finalprice, t.paymeth, t.tripDate,
                                        d.id as driverId, d.name as driverName
                                 FROM Transport t
                                 LEFT JOIN Driver d ON t.driverId = d.id
                                 WHERE t.passengerId = @pid AND t.driverId IS NOT NULL
                                 ORDER BY t.tripDate DESC";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", log.id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Transport t = new Transport
                                {
                                    Passenger = log,
                                    Driver = new Driver
                                    {
                                        id = reader.IsDBNull(reader.GetOrdinal("driverId")) ? 0 : reader.GetInt32("driverId"),
                                        name = reader.IsDBNull(reader.GetOrdinal("driverName")) ? null : reader.GetString("driverName")
                                    },
                                    startlocation = reader.GetString("startlocation"),
                                    finallocation = reader.GetString("finallocation"),
                                    price = reader.GetDouble("price"),
                                    finalprice = reader.GetDouble("finalprice"),
                                    paymeth = reader.GetString("paymeth"),
                                    tripDate = reader.GetDateTime("tripDate")
                                };
                                completed.Add(t);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching completed trips: " + ex.Message);
                return;
            }

            if (completed.Count == 0)
            {
                Console.WriteLine("No completed trips to rate.");
                return;
            }

            Console.WriteLine("Select a trip to rate:");
            for (int i = 0; i < completed.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {completed[i].Driver.name} | {completed[i].startlocation} -> {completed[i].finallocation}");
            }

            int choice;
            Console.Write("Trip number: ");
            if (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > completed.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            Transport trip = completed[choice - 1];

            int rate;
            Console.Write("Rating (1-5): ");
            if (!int.TryParse(Console.ReadLine(), out rate) || rate < 1 || rate > 5)
            {
                Console.WriteLine("Invalid rating.");
                return;
            }

            Console.Write("Comment: ");
            string comment = Console.ReadLine();

            // Insert rating into DB
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string insert = "INSERT INTO Rated (driverId, passengerName, points, comments, date) VALUES (@did, @pname, @points, @comments, @date)";
                    using (var cmd = new MySqlCommand(insert, conn))
                    {
                        cmd.Parameters.AddWithValue("@did", trip.Driver.id);
                        cmd.Parameters.AddWithValue("@pname", trip.Passenger.name);
                        cmd.Parameters.AddWithValue("@points", rate);
                        cmd.Parameters.AddWithValue("@comments", comment);
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving rating: " + ex.Message);
                return;
            }

            Console.WriteLine("Thank you! Rating submitted.");
        }





        void DashboardDriver()
        {
            int choice;

            do
            {
                Console.Clear();
                Console.WriteLine("");
                Console.WriteLine(" Welcome to Driver's Dashboard " + driver?.name + "                   " + "*");
                Console.WriteLine("");
                Console.WriteLine("*                                                                  *");
                Console.WriteLine("* 1- Register A Car     2- Show Ratings                            *");
                Console.WriteLine("* 3- Daily Cashup       4- Back to Main Menu                       *");
                Console.WriteLine("*                                                                  *");
                Console.WriteLine("");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        registerCar();
                        break;
                    case 2:
                        showratings();
                        break;
                    case 3:
                        cashup();
                        break;
                    case 4:
                        Console.WriteLine("Thank you for using our service. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();

            } while (choice != 4);
        }
        void registerCar()
        {
            string name, numberplate, colour;
            int model;
            // check if driver has vehicle in DB
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string ccheck = "SELECT COUNT(*) FROM Vehicle WHERE driverId=@did";
                    using (var cmd = new MySqlCommand(ccheck, conn))
                    {
                        cmd.Parameters.AddWithValue("@did", driver.id);
                        var count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            Console.WriteLine("Vehicle exists.");
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking vehicle: " + ex.Message);
                return;
            }

            Console.Write("Enter Vehicle name: ");
            name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Vehicle name cannot be empty.");
                Console.Write("Enter Vehicle name: ");
                name = Console.ReadLine();
            }

            Console.Write("Enter Vehicle colour: ");
            colour = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(colour))
            {
                Console.WriteLine("Colour cannot be empty.");
                Console.Write("Enter Vehicle Colour(eg. Blue/Black/Red): ");
                colour = Console.ReadLine();
            }

            Console.Write("Enter Number plate: ");
            numberplate = Console.ReadLine().Trim().ToUpper();

            // ensure uniqueness in DB
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string q = "SELECT COUNT(*) FROM Vehicle WHERE UPPER(TRIM(numberplate)) = @np";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@np", numberplate);
                        var exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                        if (exists)
                        {
                            Console.WriteLine("Numberplate exists.");
                            Console.Write("Enter Number plate: ");
                            numberplate = Console.ReadLine().Trim().ToUpper();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking numberplate: " + ex.Message);
                return;
            }

            Console.Write("Enter Model: ");
            if (!int.TryParse(Console.ReadLine(), out model))
            {
                Console.WriteLine("Invalid model number. Using 0.");
                model = 0;
            }
            Console.WriteLine("Car registered.");

            // Insert vehicle into DB
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string insert = "INSERT INTO Vehicle (driverId, carname, model, numberplate, colour) VALUES (@did, @carname, @model, @numberplate, @colour)";
                    using (var cmd = new MySqlCommand(insert, conn))
                    {
                        cmd.Parameters.AddWithValue("@did", driver.id);
                        cmd.Parameters.AddWithValue("@carname", name);
                        cmd.Parameters.AddWithValue("@model", model);
                        cmd.Parameters.AddWithValue("@numberplate", numberplate);
                        cmd.Parameters.AddWithValue("@colour", colour);
                        cmd.ExecuteNonQuery();
                    }
                }
                // update in-session driver.vehicle
                driver.vehicle = new Vehicle { carname = name, model = model, numberplate = numberplate, colour = colour };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error registering vehicle: " + ex.Message);
            }
        }

        void showratings()
        {
            Console.WriteLine("Your ratings");
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string q = "SELECT date, passengerName, points, comments FROM Rated WHERE driverId=@did ORDER BY date DESC";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@did", driver.id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine("Date: " + reader.GetDateTime("date"));
                                Console.WriteLine("Passenger: " + reader.GetString("passengerName"));
                                Console.WriteLine("Points: " + reader.GetInt32("points"));
                                Console.WriteLine("Passenger: " + (reader.IsDBNull(reader.GetOrdinal("comments")) ? "" : reader.GetString("comments")));
                                Console.WriteLine("--------------------------------------");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching ratings: " + ex.Message);
            }
        }

        void cashup()
        {
            DateTime today = DateTime.Today;

            List<Transport> todayTransports = new List<Transport>();

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string q = @"SELECT t.startlocation, t.finallocation, t.finalprice, t.paymeth, t.tripDate, p.name as passengerName
                                 FROM Transport t
                                 LEFT JOIN Passenger p ON p.id = t.passengerId
                                 WHERE t.driverId = @did AND DATE(t.tripDate) = @date";
                    using (var cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@did", driver.id);
                        cmd.Parameters.AddWithValue("@date", today.ToString("yyyy-MM-dd"));
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Transport t = new Transport
                                {
                                    Passenger = new Passenger { name = reader.IsDBNull(reader.GetOrdinal("passengerName")) ? null : reader.GetString("passengerName") },
                                    startlocation = reader.GetString("startlocation"),
                                    finallocation = reader.GetString("finallocation"),
                                    finalprice = reader.GetDouble("finalprice"),
                                    paymeth = reader.GetString("paymeth"),
                                    tripDate = reader.GetDateTime("tripDate")
                                };
                                todayTransports.Add(t);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching today's transports: " + ex.Message);
                return;
            }

            double cash = todayTransports
                .Where(t => string.Equals(t.paymeth, "cash", StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.finalprice);

            double card = todayTransports
                .Where(t => string.Equals(t.paymeth, "card", StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.finalprice);

            double total = card + cash;

            Console.WriteLine("Cashup for the day " + today.ToShortDateString());
            Console.WriteLine("Total Trips: " + todayTransports.Count);
            Console.WriteLine("Cash Total: " + cash);
            Console.WriteLine("Card Total: " + card);
            Console.WriteLine("Today's Cashup: " + total);

            if (todayTransports.Count > 0)
            {
                Console.WriteLine("***********************Trip Details*************************");
                Console.WriteLine("************************************************************");
                foreach (var trip in todayTransports)
                {
                    Console.WriteLine("Passenger            : " + trip.Passenger?.name);
                    Console.WriteLine("Time                 : " + trip.tripDate);
                    Console.WriteLine("From                 : " + trip.startlocation + " -> " + trip.finallocation);
                    Console.WriteLine("Fee                  : " + trip.finalprice);
                    Console.WriteLine("Payment Method       : " + trip.paymeth);
                    Console.WriteLine("------------------------------------------------------------");
                }
            }

        }
    }
}
