using System.ComponentModel.DataAnnotations;

namespace EcommerceBasic.DOMAIN;

public class Categoria
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
