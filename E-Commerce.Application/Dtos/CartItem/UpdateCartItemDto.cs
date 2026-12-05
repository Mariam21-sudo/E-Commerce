using System.ComponentModel.DataAnnotations;

namespace Application.Dtos
{
    public class UpdateCartItemDto
    {
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}