namespace Basics_0.Models;

public class User
{
    private const int _id = 0;
    private const string _name = "Unknown";
    private string _email = "";

    public string GetInfo() => $"User: {_name}, ID: {_id}, Email: {_email}";

    public void SetEmail(string email) => _email = email;
}
