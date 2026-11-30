<div align="center">

# NOX

**A simple, dark-themed inventory manager for Windows: products, photos, categories and low-stock alerts.**

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework%204.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![WinForms](https://img.shields.io/badge/WinForms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/winforms/)
[![MS Access](https://img.shields.io/badge/MS%20Access-A4373A?style=for-the-badge&logo=microsoftaccess&logoColor=white)](https://www.microsoft.com/microsoft-365/access)

[![Status](https://img.shields.io/badge/status-in%20development-f2c14e?style=for-the-badge&labelColor=0d1117)]()
[![Platform](https://img.shields.io/badge/platform-Windows-e6e6ea?style=for-the-badge&labelColor=0d1117)]()

</div>

---

> [!NOTE]
> **School project.** NOX (internally called *StockFlow*) is a stock management app built with C#, WinForms and a local Microsoft Access database. It runs fully offline.

## Table of contents

- [About](#about)
- [Screenshots](#screenshots)
- [Features](#features)
- [Tech stack](#tech-stack)
- [Getting started](#getting-started)
- [Database](#database)
- [Project structure](#project-structure)
- [Roadmap](#roadmap)
- [Known limitations](#known-limitations)
- [What I learned](#what-i-learned)

---

## About

NOX helps a small shop or stockroom keep track of its products. You create an account, log in, and manage your inventory from a single screen: add products with a photo, edit them, search as you type and instantly see what's running low.

The interface follows the NOX brand: a black background, silver details and Perpetua Titling titles, with rounded buttons painted at runtime.

## Screenshots

<p align="center">
  <img src="docs/screenshots/login.png" width="49%" alt="Login" />
  <img src="docs/screenshots/register.png" width="49%" alt="Register" />
</p>
<p align="center">
  <img src="docs/screenshots/products.png" width="98%" alt="Products" />
</p>

<!-- To add screenshots: create the folder docs/screenshots, save the images with the names above and push. -->

## Features

| Feature | Description |
|---|---|
| Sign up | Create a user, then fill in your personal data (name, phone, email). |
| Login | Passwords are stored as **PBKDF2 hashes**. Old plain-text passwords are upgraded automatically on the next login. |
| Products | Add, edit and delete products with name, price, quantity, category, minimum stock and a unique product code. |
| Photos | Attach, change, view and delete a photo per product. Files get unique names so they never overwrite each other. |
| Live search | The product list filters while you type. |
| Low stock | One click shows every product at or below its minimum stock. |
| Validation | Clear messages for empty names, invalid prices or quantities, and a confirmation before deleting. |
| Navigation | Moving between screens closes the previous one, and the app exits when the last window closes. |

## Tech stack

| Layer | Technology |
|---|---|
| Language | C# 7.3 |
| Framework | .NET Framework 4.8, Windows Forms |
| Database | Microsoft Access (`.accdb`) via OleDb and the ACE 12.0 provider |
| Security | PBKDF2 password hashing (`Servicos/Senhas.cs`) |
| UI | Design tokens and runtime button painting (`Visual/Tema.cs`, `Visual/Controles.cs`) |

## Getting started

### Requirements

- Windows 10 or 11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload
- [Microsoft Access Database Engine](https://www.microsoft.com/download/details.aspx?id=54920) (ACE OLEDB 12.0). Its bitness (32 or 64-bit) must match the platform you build for.

### Run

1. Clone the repo:

   ```bash
   git clone https://github.com/yeezy3R/NOX.git
   ```

2. Open `StockFlow.slnx` in Visual Studio.
3. Pick the platform that matches your Access Database Engine (`x64` or `x86`).
4. Press **F5**.

The app finds the database by walking up from the `.exe` folder to `StockFlow/Dados/`, so there's only one copy of the data no matter which platform you build.

> [!TIP]
> If you see *"The 'Microsoft.ACE.OLEDB.12.0' provider is not registered"*, install the Access Database Engine or switch the build platform to match the version you have. NOX shows a message explaining which one is missing.

## Database

Stored in `StockFlow/Dados/DB_StockFlow.accdb`, with product photos in `StockFlow/Dados/ImagensProdutos/`.

| Table | Contents |
|---|---|
| `INFOLogin` | Username, password hash, active flag |
| `INFORegistro` | Username and personal data (name, phone, email) |
| `INFOProduto` | Product id, name, price, stock quantity, product code, category, minimum stock, photo, active flag |

## Project structure

```
StockFlow/
├── Program.cs                 # Startup: opens the login screen
├── Login.cs                   # Log in
├── Registro.cs                # Sign up
├── DadosPessoais.cs           # Personal data after sign up
├── AdicionarProduto.cs        # Inventory: products, photos, search, low stock
├── Servicos/
│   ├── BaseDados.cs           # Finds the database and opens connections
│   ├── Navegacao.cs           # Moving between screens
│   └── Senhas.cs              # PBKDF2 password hashing
├── Visual/
│   ├── Tema.cs                # Colours, fonts and styling
│   └── Controles.cs           # Rounded button painting
└── Dados/
    ├── DB_StockFlow.accdb     # Access database
    └── ImagensProdutos/       # Product photos
```

## Roadmap

- [x] Login and sign up with hashed passwords
- [x] Products with photos, categories and minimum stock
- [x] Live search and low-stock filter
- [x] Dark and silver redesign
- [ ] Stock movements history (in and out)
- [ ] Export the inventory to Excel or PDF
- [ ] Move from Access to SQLite so it runs without the Access engine
- [ ] Downloadable release (`.exe`)

## Known limitations

- Windows only, and it needs the Microsoft Access Database Engine.
- Single-user: the database is a local file.
- The database file is in the repository, so the sample data is shared with anyone who clones it.

## What I learned

- Connecting C# to an Access database with OleDb and parameterised queries.
- Why storing passwords in plain text is dangerous, and how to migrate to hashes without breaking existing accounts.
- Organising a WinForms app into screens, services and a visual theme.
- Debugging 32 vs 64-bit provider problems and "missing data" caused by several copies of the same database.

---

<div align="center">

Made by **[Diogo Ferreira](https://github.com/yeezy3R)** · [Portfolio](https://yeezy3R.github.io) · [LinkedIn](https://www.linkedin.com/in/diogo-ferreira-24b298446/)

</div>
