# Pharmacy Management System

A Windows Forms desktop app for a small pharmacy: sales at the counter, stock, medicines and staff accounts, backed by SQL Server.

![.NET Framework 4.7.2](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0C54C2)
![SQL Server](https://img.shields.io/badge/SQL%20Server-ADO.NET-CC2927?logo=microsoftsqlserver&logoColor=white)

> An early learning project (2025). My current work uses ASP.NET Core, EF Core and parameterized data access; see [my profile](https://github.com/Ahmed15109).

## Features

- **Two sign-ins:** owner and employee.
- **Sales:** pick a medicine, set the quantity, build the customer's bill, and update stock when the sale is done.
- **Stock:** add quantity to an existing medicine.
- **Medicines:** add new items, update or delete existing ones.
- **Orders:** list of completed sales.
- **Staff:** the owner adds employee accounts.
- **Receipt:** RDLC report for the customer's bill.

## Run

1. Open `WindowsFormsApp36.sln` in Visual Studio (Windows, .NET Framework 4.7.2).
2. Create a local SQL Server database named `Pharmacy` with the `Element`, `orders` and `employee` tables used by the forms.
3. The app connects to `server=localhost;Database=Pharmacy;Integrated Security=true`. Change it in the forms if your instance has another name.
4. Press F5.

## Known limitations

Kept as written at the time, for reference:

- SQL statements are built by joining strings; a production version would use parameterized queries or EF Core.
- Employee passwords are stored as plain text; a production version would hash them (for example with ASP.NET Core Identity's password hasher).
- The connection string is repeated in each form instead of living in `App.config`.
- The database schema script is not included.
