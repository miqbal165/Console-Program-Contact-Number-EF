using ContactNumberApp.Common;
using ContactNumberApp.Dtos;
using ContactNumberApp.Models;
using ContactNumberApp.Services.Interfaces;

namespace ContactNumberApp.UI;

public sealed class ConsoleApplication(
    IContactService contactService,
    IContactCategoryService categoryService)
{
    public async Task RunAsync()
    {
        while (true)
        {
            ShowMainMenu();

            Console.Write("Pilih menu: ");
            string? selectedMenu = Console.ReadLine();

            Console.Clear();

            switch (selectedMenu)
            {
                case "1":
                    await AddContactAsync();
                    break;
            
                case "2":
                    await ShowContactsAsync();
                    break;
            
                case "3":
                    await UpdateContactAsync();
                    break;
            
                case "4":
                    await DeleteContactAsync();
                    break;
            
                case "5":
                    await AddCategoryAsync();
                    break;
            
                case "6":
                    await ShowCategoriesAsync();
                    break;
            
                case "7":
                    await UpdateCategoryAsync();
                    break;
            
                case "8":
                    await DeleteCategoryAsync();
                    break;
            
                case "0":
                    Console.WriteLine("Program selesai.");
                    return;
            
                default:
                    Console.WriteLine("Menu tidak tersedia.");
                    break;
            }

            Pause();
        }
    }

    private static void ShowMainMenu()
    {
        Console.WriteLine("================================");
        Console.WriteLine("    CONTACT NUMBER APPLICATION  ");
        Console.WriteLine("================================");
        Console.WriteLine("CONTACT: ");
        Console.WriteLine("1. Tambah contact");
        Console.WriteLine("2. Tampilkan contact");
        Console.WriteLine("3. Update contact");
        Console.WriteLine("4. Hapus contact");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("CATEGORY: ");
        Console.WriteLine("5. Tambah kategori");
        Console.WriteLine("6. Tampilkan kategori");
        Console.WriteLine("7. Update kategori");
        Console.WriteLine("8. Hapus kategori");
        Console.WriteLine("0. Keluar");
        Console.WriteLine("================================");
    }

    private async Task AddContactAsync()
    {
        Console.WriteLine("=== Tambah Contact ===");

        IReadOnlyList<ContactCategory> categories = await ShowCategoryOptionsAsync();

        if (categories.Count == 0)
        {
            Console.WriteLine("Tambahkan kategori terlebih dahulu.");
            return;
        }

        Console.Write("Nama          : ");
        string name = Console.ReadLine() ?? string.Empty;

        Console.Write("Nomor telepon : ");
        string phoneNumber = Console.ReadLine() ?? string.Empty;

        Console.Write("Email         : ");
        string? email = Console.ReadLine();

        int categoryId = ReadInteger("ID kategori   : ");

        CreateContactRequest request = new(
            name,
            phoneNumber,
            email,
            categoryId);

        ServiceResult result = await contactService.CreateAsync(request);

        ShowResult(result);
    }

    private async Task ShowContactsAsync()
    {
        Console.WriteLine("=== Daftar Contact ===");

        IReadOnlyList<Contact> contacts =
            await contactService.GetAllAsync();

        if (contacts.Count == 0)
        {
            Console.WriteLine("Belum ada contact.");
            return;
        }

        Console.WriteLine(
            $"{"ID",-4} " +
            $"{"NAMA",-20} " +
            $"{"PHONE",-16} " +
            $"{"EMAIL",-25} " +
            $"{"CATEGORY",-15}");

        Console.WriteLine(new string('-', 85));

        foreach (Contact contact in contacts)
        {
            Console.WriteLine(
                $"{contact.Id,-4} " +
                $"{contact.Name,-20} " +
                $"{contact.PhoneNumber,-16} " +
                $"{contact.Email ?? "-",-25} " +
                $"{contact.ContactCategory?.Name ?? "-",-15}");
        }
    }

    private async Task UpdateContactAsync()
    {
        Console.WriteLine("=== Update Contact ===");

        await ShowContactsAsync();

        Console.WriteLine();

        int id = ReadInteger("Masukkan ID contact: ");

        Contact? contact =
            await contactService.GetByIdAsync(id);

        if (contact is null)
        {
            Console.WriteLine("Contact tidak ditemukan.");
            return;
        }

        Console.WriteLine("Kosongkan input jika data tidak ingin diubah.");
        Console.WriteLine("Ketik '-' untuk menghapus email.");
        Console.WriteLine();
        Console.Write($"Nama [{contact.Name}]: ");
        string? nameInput = Console.ReadLine();

        Console.Write($"Nomor [{contact.PhoneNumber}]: ");
        string? phoneInput = Console.ReadLine();

        Console.Write($"Email [{contact.Email ?? "-"}]: ");
        string? emailInput = Console.ReadLine();

        await ShowCategoryOptionsAsync();

        Console.Write($"ID kategori [{contact.ContactCategoryId}]: ");

        string? categoryInput = Console.ReadLine();

        string name = string.IsNullOrWhiteSpace(nameInput) ? contact.Name : nameInput;

        string phoneNumber = string.IsNullOrWhiteSpace(phoneInput) ? contact.PhoneNumber : phoneInput;

        string? email = emailInput switch
        {
            "-" => null,
            null or "" => contact.Email,
            _ => emailInput
        };

        int categoryId = int.TryParse(categoryInput, out int parsedCategoryId) ? parsedCategoryId : 
            contact.ContactCategoryId;

        UpdateContactRequest request = new(
            name,
            phoneNumber,
            email,
            categoryId);

        ServiceResult result = await contactService.UpdateAsync(id, request);

        ShowResult(result);
    }

    private async Task DeleteContactAsync()
    {
        Console.WriteLine("=== Hapus Contact ===");

        await ShowContactsAsync();

        Console.WriteLine();

        int id = ReadInteger("Masukkan ID contact: ");

        Contact? contact = await contactService.GetByIdAsync(id);

        if (contact is null)
        {
            Console.WriteLine("Contact tidak ditemukan.");
            return;
        }

        Console.WriteLine($"Nama   : {contact.Name}");
        Console.WriteLine($"Nomor  : {contact.PhoneNumber}");
        Console.WriteLine($"Kategori: {contact.ContactCategory?.Name}");

        Console.Write("Yakin ingin menghapus? (y/n): ");
        string? confirmation = Console.ReadLine();

        if (!string.Equals(confirmation, "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Penghapusan dibatalkan.");
            return;
        }

        ServiceResult result = await contactService.DeleteAsync(id);

        ShowResult(result);
    }

    private async Task AddCategoryAsync()
    {
        Console.WriteLine("=== Tambah Kategori ===");

        Console.Write("Nama kategori: ");
        string name = Console.ReadLine() ?? string.Empty;

        CreateCategoryRequest request = new(name);

        ServiceResult result = await categoryService.CreateAsync(request);

        ShowResult(result);
    }

    private async Task ShowCategoriesAsync()
    {
        Console.WriteLine("=== Daftar Kategori ===");

        IReadOnlyList<ContactCategory> categories = await categoryService.GetAllAsync();

        if (categories.Count == 0)
        {
            Console.WriteLine("Belum ada kategori.");
            return;
        }

        Console.WriteLine(
            $"{"ID",-5} {"CATEGORY",-20} {"TOTAL CONTACT",-15}");

        Console.WriteLine(new string('-', 43));

        foreach (ContactCategory category in categories)
        {
            Console.WriteLine(
                $"{category.Id,-5} " +
                $"{category.Name,-20} " +
                $"{category.Contacts.Count,-15}");
        }
    }

    private async Task UpdateCategoryAsync()
    {
        Console.WriteLine("=== Update Kategori ===");

        await ShowCategoriesAsync();

        Console.WriteLine();

        int id = ReadInteger("Masukkan ID kategori: ");

        ContactCategory? category = await categoryService.GetByIdAsync(id);

        if (category is null)
        {
            Console.WriteLine("Kategori tidak ditemukan.");
            return;
        }

        Console.Write($"Nama baru [{category.Name}]: ");
        string? nameInput = Console.ReadLine();

        string name = string.IsNullOrWhiteSpace(nameInput) ? category.Name : nameInput;

        UpdateCategoryRequest request = new(name);

        ServiceResult result = await categoryService.UpdateAsync(id, request);

        ShowResult(result);
    }

    private async Task DeleteCategoryAsync()
    {
        Console.WriteLine("=== Hapus Kategori ===");

        await ShowCategoriesAsync();

        Console.WriteLine();

        int id = ReadInteger("Masukkan ID kategori: ");

        Console.Write("Yakin ingin menghapus? (y/n): ");
        string? confirmation = Console.ReadLine();

        if (!string.Equals(confirmation, "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Penghapusan dibatalkan.");
            return;
        }

        ServiceResult result = await categoryService.DeleteAsync(id);

        ShowResult(result);
    }

    private async Task<IReadOnlyList<ContactCategory>>
        ShowCategoryOptionsAsync()
    {
        IReadOnlyList<ContactCategory> categories = await categoryService.GetAllAsync();

        Console.WriteLine();
        Console.WriteLine("Daftar kategori:");

        foreach (ContactCategory category in categories)
        {
            Console.WriteLine(
                $"{category.Id}. {category.Name}");
        }

        Console.WriteLine();

        return categories;
    }

    private static int ReadInteger(string message)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        return int.TryParse(input, out int value) ? value : 0;
    }

    private static void ShowResult(ServiceResult result)
    {
        string status = result.IsSuccess ? "BERHASIL" : "GAGAL";

        Console.WriteLine($"[{status}] {result.Message}");
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Tekan Enter untuk kembali ke menu...");

        Console.ReadLine();
        Console.Clear();
    }
}