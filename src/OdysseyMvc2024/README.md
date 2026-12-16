# Odyssey Registration System

An ASP.NET Core 10.0 MVC application for managing Odyssey of the Mind tournament and judges registrations for regional tournaments.

> [!note]
> The previous ASP.NET MVC 4 application (OdysseyMvc4) also supported **Coaches Training Registration** and **Volunteer Registration**, which may be re-enabled in this project in the future.

## Overview

This system provides multi-page registration workflows for:
- **Tournament Registration**: Teams, coaches, and school information (10-page workflow)
- **Judges Registration**: Judge volunteer information (3-page workflow)

In Judges Registration Page02, scorechecker preference is captured as a required three-way choice and persisted to the `Judge.WillingToBeScorechecker` field:
- `I only want to be a score checker (preference honored when possible).`
- `I am willing to be a score checker.`
- `I am not willing to be a score checker.`

The corresponding `Judges.WillingToBeScorechecker` database column is `nvarchar(100)`, with matching EF Core and model-validation constraints.

The system supports multiple regions (NoVA North and NoVA South) with site-specific branding and configuration.

## Project Structure

### Core Architecture
```
Controllers/         - MVC controllers inheriting from BaseRegistrationController
Models/              - Entity models and repository pattern interfaces
ViewData/            - Strongly-typed view data classes organized by registration type
Views/               - Razor views organized by controller
Migrations/          - Entity Framework Core database migrations
wwwroot/             - Static files (CSS, JavaScript, images)
```

### Key Design Patterns

#### Repository Pattern
All database access goes through the repository pattern:
- **Interface**: `IOdysseyRepository` defines all data access methods
- **Implementation**: `OdysseyRepository` implements the interface
- **Usage**: Controllers access via `Repository` property from `BaseRegistrationController`

**Never access `OdysseyEntities` DbContext directly from controllers.**

#### ViewData Pattern
Each view uses strongly-typed ViewData classes:
- `BaseViewData`: Common properties (Config, RegionName, TournamentInfo, etc.)
- Page-specific classes: `Page01ViewData`, `Page02ViewData`, etc.
- Organized in subfolders: `ViewData/TournamentRegistration/`, `ViewData/JudgesRegistration/`

#### Multi-Page Registration Workflow
- Sequential pages (Page01, Page02, ..., Page10)
- Each page validates specific data before proceeding
- Session/TempData maintains state between pages
- Page number passed to repository Update methods for page-specific handling

### Controllers

#### BaseRegistrationController
Base class for all registration controllers providing:
- Registration state management (Available, Closed, Down, Soon)
- Email sending functionality with retry logic
- Site detection (NovaNorth vs NovaSouth)
- CSS file determination based on site
- Common ViewData population via `SetBaseViewData()`
- Registration type enumeration and state checking

`DetermineSiteCssFile()` selects the stylesheet from `HttpContext.Request.Host.Host`, not from the URL path. A host containing `novasouth` (case-insensitive) uses `~/css/NovaSouth.css`; every other host, including `localhost`, uses `~/css/NovaNorth.css`.

To test the NoVA South stylesheet locally:
1. Start the **OdysseyMvc2024** launch profile.
2. Open `http://novasouth.localhost:5106` for the HTTP Kestrel endpoint or use the profile's configured HTTPS endpoint with `novasouth.localhost` as the hostname.
3. Verify the page loads `NovaSouth.css` in the browser's Network panel.

Modern browsers and Windows often resolve `*.localhost` to the loopback address automatically. If `novasouth.localhost` does not resolve, run Notepad as Administrator and add this entry to `C:\Windows\System32\drivers\etc\hosts`:

```text
127.0.0.1   novasouth.localhost
```

#### Registration Controllers
- `TournamentRegistrationController`: 10-page team registration workflow
- `JudgesRegistrationController`: 3-page judge volunteer workflow
- `HomeController`: Landing page

### Models

#### Entity Models
- `TournamentRegistration`: Team registration data
- `Judge`: Judge volunteer data
- `Event`: Tournament and judges event information
- `Problem`: Odyssey of the Mind problem categories
- `School`: School information
- `Config`: Database-driven configuration key-value pairs
- `ContactUsRecipient`, `ContactUsSenderRole`: Email configuration

#### Repository
- `IOdysseyRepository`: Interface defining all data access methods
- `OdysseyEntities`: EF Core DbContext
- `IOdysseyEntities`: DbContext interface

### Registration State Management

The system enforces registration availability based on:
1. **Open Date/Time**: Configured per registration type
2. **Close Date/Time**: Configured per registration type
3. **Administrative Down Flag**: Manual override per registration type
4. **Time Zone**: All comparisons use Eastern Standard Time

State enum values:
- `Available`: Registration is open and accepting submissions
- `Soon`: Registration opens in the future
- `Closed`: Registration deadline has passed
- `Down`: Administratively disabled

### Email System

Email functionality includes:
- **BuildMessage()**: Constructs MailMessage with to/cc/bcc support
- **SendMessage()**: Sends email with retry logic for transient failures
- **Configuration**: SMTP server, credentials from Config dictionary
- **Error Handling**: ElmahCore logging, SQL connectivity handling, and user-friendly error views
- **Error Views**: BadEmail.cshtml, BadCoachEmail.cshtml, BadAltCoachEmail.cshtml
- **Database Unavailable**: SQL Server connectivity failures return HTTP 503 with a maintenance page stating registration is temporarily down for maintenance

## Technologies

### Backend
- **.NET 10.0**: Latest .NET framework
- **ASP.NET Core MVC**: Web framework
- **Entity Framework Core 8.0.8**: ORM for SQL Server
- **ElmahCore 2.1.2**: Error logging and management
- **System.Web.Adapters**: Compatibility helpers

### Frontend
- **jQuery 3.7.1**: JavaScript library
- **jQuery UI 1.13.2**: UI components
- **Custom CSS**: NovaNorth.css, NovaSouth.css for site-specific branding

### Database
- **SQL Server**: Primary data store
- **Code-First Migrations**: Schema management via EF Core

## Configuration

### Database-Driven Config
All configuration stored in Config table as key-value pairs:
- **Registration Times**: `{Type}RegistrationOpenDateTime`, `{Type}RegistrationCloseDateTime`
- **Admin Flags**: `Is{Type}RegistrationDown`
- **Email Settings**: `EmailServer`, `WebmasterEmail`, `WebmasterEmailPassword`
- **Region Info**: `RegionName`, `RegionNumber`
- **Testing**: `TestGuid` for bypassing state checks

### App Settings
- `appsettings.json`: Base configuration (no secrets)
- `appsettings.Development.json`: Development overrides
- **User Secrets**: Connection strings and sensitive data for development
- **SqlOutageNotification**: SMTP settings used to email `webmaster@novanorth.org` when SQL Server is unavailable

### User Secrets (Development)
The project uses ASP.NET Core User Secrets to store sensitive configuration like connection strings outside the project:

```bash
# Navigate to the project directory
cd src\OdysseyMvc2024

# Initialize User Secrets (already done - UserSecretsId in csproj)
dotnet user-secrets init

# Set the connection string
dotnet user-secrets set "ConnectionStrings:OdysseyConnection" "Server=localhost;Database=DB_12824_registration;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"

# Set the webmaster's email password in order to send registration, etc., emails
dotnet user-secrets set "Config:WebmasterEmailPassword" "WEBMASTER_SMTP_PASSWORD"

# Configure SQL outage email notification SMTP settings
dotnet user-secrets set "SqlOutageNotification:SmtpHost" "mail.novanorth.org"
dotnet user-secrets set "SqlOutageNotification:SmtpPort" "587"
dotnet user-secrets set "SqlOutageNotification:EnableSsl" "true"
dotnet user-secrets set "SqlOutageNotification:Username" "webmaster@novanorth.org"
dotnet user-secrets set "SqlOutageNotification:Password" "WEBMASTER_SMTP_PASSWORD"

# View stored secrets
dotnet user-secrets list

# Clear all secrets
dotnet user-secrets clear
```

User Secrets are stored at: `%APPDATA%\Microsoft\UserSecrets\{UserSecretsId}\secrets.json`

**Note**:
- `ConnectionStrings:OdysseyConnection` must include `Password=` (placeholder value is acceptable).
- At startup, the app reads `protected/sql-pw.txt` and injects that value after `Password=`.
- For local Docker, keep `src/OdysseyMvc2024/protected/sql-pw.txt` aligned with `src/sa_password.txt`.
- In local development only, `dotnet build` creates `protected/sql-pw.txt`; `dotnet clean` removes `protected/sql-pw.txt` and the `protected` directory (this does not apply to staging or production).

### Staging and Production Secrets Management

User Secrets are **only for development**. For staging and production environments, use one of these approaches.

### Required runtime SQL password file (all staging and production options)
1. Deploy the site.
2. Upload `protected/sql-pw.txt` to the site root via FTPS.
3. Put only the SQL password in that file (no extra text).
4. Ensure the configured `ConnectionStrings:OdysseyConnection` still contains a `Password=` segment.

> [!important]
> OdysseyMvc2024 cannot open SQL connections in staging or production until `protected/sql-pw.txt` exists on the server.

#### Option 1: Environment Variables (Recommended for WinHost)
Set environment variables on the hosting server. ASP.NET Core automatically reads them:

```bash
# Windows (PowerShell) - Set at system level
[Environment]::SetEnvironmentVariable("ConnectionStrings__OdysseyConnection", "Server=s06.winhost.com;Database=DB_12824_registration;User Id=DB_12824_registration_user;Password=YOUR_PASSWORD;TrustServerCertificate=True;", "Machine")
```

In WinHost Control Panel:
1. Navigate to **Site Manager** → **IIS Settings** → **Application Settings**
2. Add a new setting with:
   - Name: `ConnectionStrings:OdysseyConnection` (or `ConnectionStrings__OdysseyConnection`)
   - Value: Your full connection string with password

> [!important]
> I did not see anywhere to change IIS Settings in the WinHost Control Panel as of 10/26/2026.

#### Option 2: Azure Key Vault (For Azure Hosting)
For Azure App Service deployments:

1. Create an Azure Key Vault
2. Store the connection string as a secret
3. Configure managed identity for the App Service
4. Add package `Azure.Identity` when enabling this option
5. Add the Key Vault configuration provider:

```csharp
// In Program.cs
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

#### Option 3: Web.config Transforms (Traditional IIS)
Use Web.config transformation for different environments:

1. Create `Web.Release.config` with connection string transform
2. The password is replaced during publish/deploy

```xml
<connectionStrings>
  <add name="OdysseyConnection" 
       connectionString="Server=production;Database=DB;User Id=user;Password=PROD_PASSWORD;"
       xdt:Transform="SetAttributes" xdt:Locator="Match(name)"/>
</connectionStrings>
```

#### Option 4: Separate environment appsettings file
Create an environment-specific config file (keep it out of source control):

1. For production, create `appsettings.Production.json` on the server
2. For staging, create `appsettings.Staging.json` on the server
3. Add environment-specific settings files to `.gitignore`
4. Store only non-secret connection string structure there; keep password in `protected/sql-pw.txt`

**Security Best Practices:**
- Never commit passwords to source control
- Use different passwords for development and production
- Rotate passwords periodically
- Use least-privilege database accounts in production
- Enable TLS/SSL for database connections

## Development Guidelines

### Adding a New Registration Type
1. Add enum value to `BaseRegistrationController.RegistrationType`
2. Create controller inheriting from `BaseRegistrationController`
3. Set `CurrentRegistrationType` in controller
4. Create ViewData folder and classes
5. Create Views folder and Razor files
6. Add Config table entries for open/close dates and down flag
7. Create Event record if needed

### Adding a Page to Existing Registration
1. Create `Page{N}ViewData.cs` in appropriate ViewData subfolder
2. Create `Page{N}.cshtml` in appropriate Views subfolder
3. Add GET and POST action methods to controller
4. Update repository Update method to handle new page number
5. Update previous page to navigate to new page
6. Handle session state for data passed between pages

### Modifying Database Schema
1. Update entity model(s) in Models folder
2. Run: `dotnet ef migrations add MigrationName`
3. Review generated migration in Migrations folder
4. Update repository methods if needed
5. Update ViewData classes with new properties
6. Update views to display/collect new data
7. Run: `dotnet ef database update`

### Working with Repository
```csharp
// Good: Use repository interface
var registration = Repository.GetTournamentRegistrationById(id);
Repository.UpdateTournamentRegistration(id, pageNumber, data);

// Bad: Direct DbContext access
// var registration = context.TournamentRegistrations.Find(id);
```

### Error Handling
```csharp
try
{
    // Your code
}
catch (Exception ex)
{
    // Log with ElmahCore
    ElmahExtensions.RaiseError(ex);
    
    // Return error view or message
    return View("Error");
}
```

## Building and Running

### Prerequisites
- Visual Studio 2026 or later
- .NET 10.0 SDK
- SQL Server (Express or higher)

### Build
```powershell
dotnet build
```

### Run
```powershell
dotnet run
```

Or press F5 in Visual Studio 2026

### Database Migrations
```powershell
# Add new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Rollback
dotnet ef database update PreviousMigrationName

# Remove last migration (if not applied)
dotnet ef migrations remove
```

## Testing

### Test Registration States
1. Modify Config table dates to test Soon/Closed states
2. Toggle `Is{Type}RegistrationDown` flags to test Down state
3. Use TestGuid query parameter to bypass checks (if enabled in code)

### Test Email Flow
1. Configure test SMTP server in Config table
2. Test BuildMessage with invalid addresses
3. Verify retry logic for transient failures
4. Check ElmahCore logs for email errors

## Deployment

### Publish with Visual Studio
1. Right-click project → Publish
2. Configure publish profile
3. Build configuration: Release
4. Deploy to IIS or Azure App Service

### Manual Publish
```powershell
dotnet publish -c Release -o ./publish
```

### Web.config
Included for IIS deployment with ASP.NET Core Module configuration.

## Support

For issues or questions:
- Check ElmahCore logs at `/elmah`
- Review database Config table for configuration issues
- Verify registration state dates and flags
- Check SMTP server connectivity for email issues

## Copyright

Copyright © 2014-2026 Tardis Technologies. All rights reserved.
