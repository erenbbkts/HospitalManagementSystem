namespace HospitalManagementSystem.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public User(string username, string password, string role = "User")
        {
            Username = username;
            Password = password;
            Role = role;
        }

        public virtual bool Login(string password)
        {
            return Password == password;
        }
    }
}
