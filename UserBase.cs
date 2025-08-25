
namespace OOP_Project
{
    public abstract class UserBase
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserBase(string Name, string email)
        {
            Id = Guid.NewGuid();
            FullName = Name;
            Email = email;
        }

    }
}
