namespace HospitalManagementSystem.Models
{
    public class Admin : User
    {
        public Admin(string username, string password) : base(username, password, "Admin")
        {
        }
        public override bool Login(string password)
        {
            return base.Login(password);
        }
    }
}
