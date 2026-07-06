namespace ContactNumberApp.Models;

public class Contact
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public int ContactCategoryId { get; set; }
    public ContactCategory? ContactCategory { get; set; }
}