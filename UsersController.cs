public class UsersController
{
    private readonly List<User> users =
    [
        new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
        new User { Id = 2, Name = "Jane Doe", Email = "jane.doe@example.com" },
        new User { Id = 3, Name = "Bob Smith", Email = "bob.smith@example.com" }
    ];

    public List<User> GetUsers()
    {
        return users;
    }

    public List<User> AddUser(User user){
        if (!String.IsNullOrWhiteSpace(user.Email) && !String.IsNullOrWhiteSpace(user.Name))
        {
            users.Add(user);
        }
        return users;
    }

    public List<User> RemoveUser(int id){
        var userToRemove = users.FirstOrDefault(u => u.Id == id);
        if (userToRemove != null)
        {
            users.Remove(userToRemove);
        }
        return users;
    }   

    public List<User> UpdateUser(int id, User updatedUser){
        if(id >= 0 && id < users.Count)
        {
            var userToUpdate = users.FirstOrDefault(u => u.Id == id);
            if (userToUpdate != null)
            {
                userToUpdate.Name = updatedUser.Name;
                userToUpdate.Email = updatedUser.Email;
            }
        }
        
        return users;
    }
}