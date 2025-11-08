namespace _7._11._2025_новое_задание.DTO
{
    public class UserDTO
    {
        public string Email { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Position { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }

        public string Phone { get; set; }

        public int Id { get; set; }

        public string Info { get; set; } = null!;
    }
}
