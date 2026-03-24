using System.Collections.Generic;
using BusinessEntities;
using Common;

namespace Core.Services.Users
{
    [AutoRegister(AutoRegisterTypes.Singleton)]
    public class UpdateUserService : IUpdateUserService
    {
        public void Update(User user, string name, string email, UserTypes type, decimal? annualSalary, IEnumerable<string> tags)
        {
            user.SetName(name);
            if (email != null) // Postman request "Update User - A" sends "email": null fix
            {
                user.SetEmail(email);
            }
            user.SetType(type);
            user.SetMonthlySalary(annualSalary.HasValue ? annualSalary.Value / 12 : (decimal?)null); // Postman request "Update User - B" sends "annualSalary": null fix
            user.SetTags(tags ?? Enumerable.Empty<string>());
        }
    }
}