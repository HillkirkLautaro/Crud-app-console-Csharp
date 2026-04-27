using System;
using System.Collections.Generic;

class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

class Program
{
    static List<User> users = new List<User>();
    static int nextId = 1;

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== USER CRUD ===");
            Console.WriteLine("1. Create User");
            Console.WriteLine("2. List Users");
            Console.WriteLine("3. Update User");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Exit");
            Console.Write("Select option: ");

            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    CreateUser();
                    break;
                case "2":
                    ListUsers();
                    break;
                case "3":
                    UpdateUser();
                    break;
                case "4":
                    DeleteUser();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option");
                    Pause();
                    break;
            }
        }
    }

    static void CreateUser()
    {
        Console.Clear();
        Console.WriteLine("=== CREATE USER ===");

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        User user = new User
        {
            Id = nextId++,
            Name = name,
            Email = email
        };

        users.Add(user);

        Console.WriteLine("User created!");
        Pause();
    }

    static void ListUsers()
    {
        Console.Clear();
        Console.WriteLine("=== USER LIST ===");

        if (users.Count == 0)
        {
            Console.WriteLine("No users found.");
        }
        else
        {
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id} | Name: {user.Name} | Email: {user.Email}");
            }
        }

        Pause();
    }

    static void UpdateUser()
    {
        Console.Clear();
        Console.WriteLine("=== UPDATE USER ===");

        Console.Write("Enter ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID");
            Pause();
            return;
        }

        var user = users.Find(u => u.Id == id);

        if (user == null)
        {
            Console.WriteLine("User not found");
            Pause();
            return;
        }

        Console.Write("New Name: ");
        user.Name = Console.ReadLine();

        Console.Write("New Email: ");
        user.Email = Console.ReadLine();

        Console.WriteLine("User updated!");
        Pause();
    }

    static void DeleteUser()
    {
        Console.Clear();
        Console.WriteLine("=== DELETE USER ===");

        Console.Write("Enter ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID");
            Pause();
            return;
        }

        var user = users.Find(u => u.Id == id);

        if (user == null)
        {
            Console.WriteLine("User not found");
        }
        else
        {
            users.Remove(user);
            Console.WriteLine("User deleted!");
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}