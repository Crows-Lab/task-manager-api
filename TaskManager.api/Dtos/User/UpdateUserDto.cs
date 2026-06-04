using System.ComponentModel.DataAnnotations;

namespace TaskManager.api.Dtos.User
{
    public record UpdateUserDto(
        [Required][StringLength(50)]string Name
    );
}