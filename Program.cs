/*
Cora Germany
November 29, 2026
SDC320 - Course Project Week 3: Rolodex Contacts Application
Purpose: Starts the Rolodex console menu and loads four sample contacts.
*/
namespace RolodexContacts;

internal static class Program
{
    public static void Main()
    {
        IContactRepository repository = new InMemoryContactRepository();
        repository.Initialize();

        // Each contact has its own Address object.
        repository.Add(new BusinessContact("Alan", "Brooks", "757-555-0101",
            "alan@example.com", new Address("100 Harbor Way", "Newport News", "VA", "23601"),
            "Harbor Logistics", "Vendor"));
        repository.Add(new FamilyContact("Maria", "Davis", "757-555-0102",
            "maria@example.com", new Address("28 Oak Lane", "Hampton", "VA", "23666")));
        repository.Add(new FriendContact("Janet", "Lewis", "757-555-0103",
            "janet@example.com", new Address("17 Pine Street", "Williamsburg", "VA", "23185"),
            new DateTime(1990, 6, 12)));
        repository.Add(new MedicalContact("Priya", "Patel", "757-555-0104",
            "priya@example.com", new Address("55 Wellness Drive", "Newport News", "VA", "23606"),
            "Family Medicine"));

        new RolodexMenu(repository).Run();
    }
}
