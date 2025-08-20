using System.ComponentModel.DataAnnotations;

namespace DecorVista.Models.Enums
{
    public enum AppointmentStatus
    {
        [Display(Name = "Pending Approval")]
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Completed = 3
    }

    public enum UserRole
    {
        Admin = 1,
        Designer = 2,
        Client = 3
    }
}
