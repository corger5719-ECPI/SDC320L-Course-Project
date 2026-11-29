/*
Cora Germany
November 29, 2026
SDC320 - Course Project Week 3: Rolodex Contacts Application
Purpose: Reads menu choices and displays or changes contacts through the repository.
*/
using System.Globalization;

namespace RolodexContacts;

internal class RolodexMenu
{
    private readonly IContactRepository repository;

    public RolodexMenu(IContactRepository repository)
    {
        this.repository = repository;
    }

    public void Run()
    {
        Console.WriteLine("Cora Germany - Week 3 Course Project - Rolodex Contacts Application");
        Console.WriteLine("Welcome to your Rolodex! Enter a menu number to manage your contacts.");
        Console.WriteLine("Changes are kept until you exit.");

        try
        {
            while (true)
            {
                Console.WriteLine("\n1. Add contact\n2. View all contacts\n3. Find by last-name initial");
                Console.WriteLine("4. View contact by ID\n5. Update contact\n6. Remove contact\n0. Exit");
                switch (ReadInput("Choice"))
                {
                    case "1": AddContact(); break;
                    case "2": PrintTable(repository.GetAll()); break;
                    case "3": FindByInitial(); break;
                    case "4": ViewContact(); break;
                    case "5": UpdateContact(); break;
                    case "6": RemoveContact(); break;
                    case "0": return;
                    default: Console.WriteLine("Please choose a number from the menu."); break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            // Closing the input ends the program without saving a partial edit.
        }
    }

    private void AddContact()
    {
        string type = ReadInput("Type (1 Business, 2 Family, 3 Friend, 4 Medical)") switch
        {
            "1" => "Business",
            "2" => "Family",
            "3" => "Friend",
            "4" => "Medical",
            _ => ""
        };

        if (type == "")
        {
            Console.WriteLine("Please choose one of the four contact types.");
            return;
        }

        long id = repository.Add(ReadContact(type));
        Console.WriteLine($"Contact {id} added.");
    }

    private void FindByInitial()
    {
        string initial = ReadInput("First letter of the last name");
        if (initial.Length != 1 || !char.IsLetter(initial[0]))
        {
            Console.WriteLine("Enter one letter.");
            return;
        }

        PrintTable(repository.FindByInitial(initial[0]));
    }

    private void ViewContact()
    {
        Contact contact = SelectContact();
        if (contact != null)
        {
            Console.WriteLine(contact);
        }
    }

    private void UpdateContact()
    {
        Contact contact = SelectContact();
        if (contact == null)
        {
            return;
        }

        Console.WriteLine("Press Enter to keep a value. Type - to clear an optional value.");
        Contact updatedContact = ReadContact(contact.TypeName, contact);
        updatedContact.ContactId = contact.ContactId;
        Console.WriteLine(repository.Update(updatedContact) ? "Contact updated." : "Contact not found.");
    }

    private void RemoveContact()
    {
        Contact contact = SelectContact();
        if (contact == null)
        {
            return;
        }

        Console.WriteLine(contact);
        if (ReadInput("Remove this contact? (y/N)").Equals("y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine(repository.Delete(contact.ContactId) ? "Contact removed." : "Contact not found.");
        }
    }

    private Contact SelectContact()
    {
        if (!long.TryParse(ReadInput("Contact ID"), out long id) || id < 1)
        {
            Console.WriteLine("Enter a positive whole number.");
            return null;
        }

        Contact contact = repository.GetById(id);
        if (contact == null)
        {
            Console.WriteLine("Contact not found.");
        }

        return contact;
    }

    private static Contact ReadContact(string type, Contact current = null)
    {
        string firstName = ReadField("First name", current?.FirstName, required: true);
        string lastName = ReadField("Last name", current?.LastName, required: true);
        string phone = ReadField("Phone", current?.Phone);
        string email = ReadField("Email", current?.Email);
        var oldAddress = current?.MailingAddress;
        var address = new Address(
            ReadField("Street", oldAddress?.Street),
            ReadField("City", oldAddress?.City),
            ReadField("State", oldAddress?.State),
            ReadField("ZIP code", oldAddress?.ZipCode));

        // Create a replacement of the same type after all input is collected.
        return type switch
        {
            "Business" => new BusinessContact(firstName, lastName, phone, email, address,
                ReadField("Company", (current as BusinessContact)?.CompanyName),
                ReadField("Business relationship", (current as BusinessContact)?.BusinessRelationship)),
            "Family" => new FamilyContact(firstName, lastName, phone, email, address,
                ReadBirthday((current as FamilyContact)?.Birthday)),
            "Friend" => new FriendContact(firstName, lastName, phone, email, address,
                ReadBirthday((current as FriendContact)?.Birthday)),
            "Medical" => new MedicalContact(firstName, lastName, phone, email, address,
                specialty: ReadField("Specialty", (current as MedicalContact)?.Specialty),
                title: ReadField("Title", (current as MedicalContact)?.Title),
                companyName: ReadField("Company", (current as MedicalContact)?.CompanyName)),
            _ => throw new ArgumentException("Unknown contact type.", nameof(type))
        };
    }

    private static DateTime? ReadBirthday(DateTime? current)
    {
        while (true)
        {
            string value = ReadField("Birthday (YYYY-MM-DD)",
                current?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (value == "")
            {
                return null;
            }

            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime birthday))
            {
                return birthday;
            }

            Console.WriteLine("Enter a valid date in YYYY-MM-DD format.");
        }
    }

    private static string ReadField(string label, string current, bool required = false)
    {
        while (true)
        {
            string prompt = string.IsNullOrEmpty(current) ? label : $"{label} [{current}]";
            string value = ReadInput(prompt);
            if (value == "")
            {
                value = current ?? "";
            }
            else if (value == "-")
            {
                value = "";
            }

            if (!required || value != "")
            {
                return value;
            }

            Console.WriteLine($"{label} is required.");
        }
    }

    private static string ReadInput(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private static void PrintTable(List<Contact> contacts)
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts matched.");
            return;
        }

        string[] headers = { "ID", "Name", "Type", "Phone", "Email", "Details" };
        var rows = new List<string[]> { headers };
        foreach (Contact contact in contacts)
        {
            // Each derived contact supplies its own details.
            rows.Add(new[]
            {
                contact.ContactId.ToString(), $"{contact.LastName}, {contact.FirstName}",
                contact.TypeName, contact.Phone, contact.Email, contact.GetAdditionalDetails()
            });
        }

        int[] widths = headers.Select((_, index) => rows.Max(row => row[index].Length)).ToArray();
        foreach (string[] row in rows)
        {
            Console.WriteLine(string.Join("  ", row.Select((value, index) =>
                index == row.Length - 1 ? value : value.PadRight(widths[index]))));
        }
    }
}
