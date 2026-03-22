using eCommerce.Core.Entities;

namespace eCommerce.Core.RepositoryContracts
{
    /// <summary>
    /// contract to be implemented by usersrepository that contains data access login
    /// </summary>
    public interface IUsersRepository
    {
        /// <summary>
        /// method to add a user to the data store and return the addeduser
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<ApplicationUser?> AddUser(ApplicationUser user);
        Task<ApplicationUser?> GetUserByEmailAndPassword(string? email,
            string? password);
    }
}
