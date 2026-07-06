namespace ContactNumberApp.Dtos;

public record CreateContactRequest(
        string Name,
        string PhoneNumber,
        string? Email,
        int ContactCategoryId
    );
    