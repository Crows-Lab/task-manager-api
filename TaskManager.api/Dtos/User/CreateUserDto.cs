using System.ComponentModel.DataAnnotations;

namespace TaskManager.api.Dtos.User
{
    public record CreateUserDto(
        [Required][StringLength(50)]string Name
    );
}