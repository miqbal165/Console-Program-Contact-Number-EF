namespace ContactNumberApp.Dtos;

public record UpdateContactRequest(
        string Name,
        string PhoneNumber,
        string? Email,
        int ContactCategoryId
    );
    