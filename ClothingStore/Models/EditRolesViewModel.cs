using System.Collections.Generic;

namespace ClothingStore.Models
{
    public class EditRolesViewModel
    {
        public string UserId { get; set; }             // Id of the user to edit
        public string Email { get; set; }              // Email of the user (optional display)
        public List<string> AllRoles { get; set; }     // All roles in the system
        public List<string> SelectedRoles { get; set; } // Roles currently assigned to the user
    }
}
