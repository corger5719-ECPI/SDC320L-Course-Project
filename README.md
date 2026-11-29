SDC320 Week 3 - Rolodex Contacts Application
Cora Germany | November 29, 2026

Run dotnet run from the folder containing RolodexContacts.csproj.
The project targets .NET 8.

The console menu supports adding, listing, finding by last-name initial,
viewing by ID, updating, and removing contacts. Four sample contacts
are loaded at startup so you can try each contact type.

Contact is abstract. The derived classes supply their own labels and
details. Each contact contains an Address. The menu receives an
IContactRepository and uses its methods to access the contact list.

Changes last until the application exits. SQLite is planned for Week 4.
