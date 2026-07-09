using System.Collections.Generic;

namespace ClothingStore.Models
{
    public class AdminUserViewModel
    {
        public string UserId { get; set; }       // maps to ApplicationUser.Id
        public string Email { get; set; }        // maps to ApplicationUser.Email
        public List<string> Roles { get; set; }  // list of roles assigned to this user
    }
}
