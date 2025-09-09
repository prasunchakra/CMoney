# 💰 CMoney - Personal Finance Management System

[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download)
[![Blazor](https://img.shields.io/badge/Blazor-Server-purple.svg)](https://blazor.net/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15+-blue.svg)](https://www.postgresql.org/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A modern, full-stack personal finance management application built with **Blazor Server** and **ASP.NET Core**. CMoney helps you track income, expenses, budgets, and financial goals with an intuitive web interface.

## ✨ Features

### 🏦 **Account Management**
- Multiple account types (Checking, Savings, Credit Cards, Investments)
- Real-time balance tracking
- Account categorization and organization
- Multi-currency support

### 💳 **Transaction Tracking**
- Income and expense recording
- Transaction categorization
- Transfer between accounts
- Search and filtering capabilities
- Transaction history and analytics

### 📊 **Budget Management**
- Create and manage monthly budgets
- Track spending against budget limits
- Visual budget progress indicators
- Budget alerts and notifications

### 🏷️ **Category System**
- Pre-defined income and expense categories
- Custom category creation
- Category-based reporting
- Color-coded organization

### 📈 **Financial Reports**
- Income vs Expense analysis
- Category-wise spending breakdown
- Monthly and yearly trends
- Net worth tracking
- Export capabilities

### 🔐 **Security & Authentication**
- Secure user authentication
- Password protection
- User data isolation
- Session management

## 🚀 Quick Start

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/cmoney.git
   cd cmoney
   ```

2. **Configure the database**
   
   Create a PostgreSQL database and user:
   ```sql
   CREATE DATABASE cmoney_db;
   CREATE USER cmoney_admin WITH PASSWORD 'admin_pass';
   GRANT ALL PRIVILEGES ON DATABASE cmoney_db TO cmoney_admin;
   ```

3. **Update connection string**
   
   Edit `CMoney/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=cmoney_db;Username=cmoney_admin;Password=admin_pass"
     }
   }
   ```

4. **Run the application**
   ```bash
   cd CMoney
   dotnet restore
   dotnet run
   ```

5. **Access the application**
   
   Open your browser and navigate to `https://localhost:5001`

## 🏗️ Architecture

### Technology Stack

- **Frontend**: Blazor Server with Bootstrap 5
- **Backend**: ASP.NET Core 9.0
- **Database**: PostgreSQL with Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Logging**: Serilog
- **Validation**: FluentValidation
- **Mapping**: AutoMapper

### Project Structure

```
CMoney/
├── Components/           # Blazor components
│   ├── Layout/          # Layout components
│   └── Pages/           # Page components
├── Controllers/         # MVC controllers
├── Data/               # Database context and models
├── Models/             # Domain models
├── Repositories/       # Data access layer
├── Services/           # Business logic layer
├── Areas/             # Identity pages
└── wwwroot/           # Static files
```

### Design Patterns

- **Repository Pattern**: Clean data access abstraction
- **Service Layer**: Business logic encapsulation
- **Dependency Injection**: Loose coupling and testability
- **CQRS**: Command Query Responsibility Segregation

## 📖 Usage Guide

### Getting Started

1. **Register an Account**
   - Click "Register" on the login page
   - Fill in your personal information
   - Create a secure password

2. **Set Up Your Accounts**
   - Navigate to "Accounts" section
   - Add your bank accounts, credit cards, etc.
   - Set initial balances

3. **Create Categories**
   - Go to "Categories" to customize your income/expense categories
   - Use the pre-defined categories or create custom ones

4. **Record Transactions**
   - Use the "Transactions" page to record income and expenses
   - Categorize each transaction appropriately
   - Add notes for better tracking

5. **Set Up Budgets**
   - Create monthly budgets for different categories
   - Monitor your spending against budget limits

6. **View Reports**
   - Access the "Reports" section for financial insights
   - Analyze spending patterns and trends

## 🔧 Configuration

### Database Configuration

The application uses Entity Framework Core with PostgreSQL. The connection string can be configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=cmoney_db;Username=cmoney_admin;Password=admin_pass"
  }
}
```

### Logging Configuration

Serilog is configured for comprehensive logging:

```json
{
  "Serilog": {
    "Using": ["Serilog.Sinks.Console", "Serilog.Sinks.File"],
    "MinimumLevel": "Information",
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": {
          "path": "Logs/log-.txt",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 7
        }
      }
    ]
  }
}
```

## 🧪 Development

### Running in Development Mode

```bash
cd CMoney
dotnet run --environment Development
```

### Database Migrations

```bash
# Add a new migration
dotnet ef migrations add MigrationName

# Update the database
dotnet ef database update
```

### Building for Production

```bash
dotnet publish -c Release -o ./publish
```

## 🤝 Contributing

We welcome contributions! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Development Guidelines

- Follow C# coding conventions
- Write unit tests for new features
- Update documentation as needed
- Ensure all tests pass before submitting PR

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [Blazor](https://blazor.net/) - Web framework
- [Bootstrap](https://getbootstrap.com/) - CSS framework
- [Font Awesome](https://fontawesome.com/) - Icons
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/) - ORM
- [Serilog](https://serilog.net/) - Logging framework

## 📞 Support

If you encounter any issues or have questions:

1. Check the [Issues](https://github.com/yourusername/cmoney/issues) page
2. Create a new issue with detailed information
3. Join our community discussions

## 🗺️ Roadmap

- [ ] Mobile app (Xamarin/MAUI)
- [ ] API for third-party integrations
- [ ] Advanced reporting and analytics
- [ ] Investment tracking
- [ ] Bill reminders and automation
- [ ] Data export/import functionality
- [ ] Multi-language support

---

**Made with ❤️ by the CMoney Team**
