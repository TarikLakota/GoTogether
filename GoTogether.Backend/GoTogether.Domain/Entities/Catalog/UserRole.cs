using GoTogether.Domain.Entities.Identity;

namespace GoTogether.Domain.Entities.Catalog;

public class UserRole 
{
    public int UserId {get; set;}
    public UserEntity User {get; set;}
    public int RoleId {get; set;}
    public Role Role {get; set;}
}