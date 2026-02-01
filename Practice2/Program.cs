var manager = new UserManager();
manager.AddUser("иван петров", "ivan@example.com", "admin");
manager.AddUser("мария сидорова", "maria@example.com", "user");
foreach (var user in manager.GetAllUsers())
{
    Console.WriteLine($"{user.name} - {user.email} - {user.role}");
}
manager.UpdateUser("ivan@example.com", "иван иванов", "user");
manager.RemoveUser("maria@example.com");
Console.WriteLine("\nпосле изменений:");
foreach (var user in manager.GetAllUsers())
{
    Console.WriteLine($"{user.name} - {user.email} - {user.role}");
}
public class User
{
    public string name { get; set; }
    public string email { get; set; }
    public string role { get; set; }
    public User(string name, string email, string role)
    {
        this.name = name;
        this.email = email;
        this.role = role;
    }
}
public class UserManager
{
    private List<User> users;
    public UserManager()
    {
        users = new List<User>();
    }
    public void AddUser(string name, string email, string role)
    {
        users.Add(new User(name, email, role));
    }
    public void RemoveUser(string email)
    {
        users.RemoveAll(u => u.email == email);
    }
    public void UpdateUser(string email, string newName, string newRole)
    {
        var user = users.Find(u => u.email == email);
        if (user != null)
        {
            user.name = newName;
            user.role = newRole;
        }
    }
    public List<User> GetAllUsers()
    {
        return users;
    }
}