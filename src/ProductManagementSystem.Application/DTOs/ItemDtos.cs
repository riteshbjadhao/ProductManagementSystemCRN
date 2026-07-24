namespace ProductManagementSystem.Application.DTOs;

public class ItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class ItemCreateDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class ItemUpdateDto
{
    public int Quantity { get; set; }
}
