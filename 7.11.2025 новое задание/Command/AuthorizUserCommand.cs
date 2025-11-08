using MyMediator.Interfaces;
using MyMediator.Types;
using _7._11._2025_новое_задание.DTO;
using _7._11._2025_новое_задание.db;
namespace _7._11._2025_новое_задание.Command
{
    public class AuthorizUserCommand
    {
        public required UserDTO User { get; set; }
         public class AuthorizUserCommandg : IRequestHandler<Command.AuthorizUserCommand, Unit>
        {
            private readonly it_company_1135 db;

            public AuthorizUserCommandg(it_company_1135 db)
            {
                this.db = db;

            }
            public async Task<Unit> HandleAsync(Command.AuthorizUserCommand request, CancellationToken ct = default)
            {
                db.Users.Add(new Client()
                {
                    Email = request.User.Email,
                    Login = request.User.Login,
                    PhoneNumber = request.User.Phone,
                    Department = request.User.Department,
                    Position = request.User.Position,
                    FirstName = request.User.FirstName,
                    LastName = request.User.LastName,
                    Password = request.User.Password,
                });
                db.SaveChanges();
                return Unit.Value;
            }
        }
    }
}

