# Restaurant Reservation System with MongoDB

A modern web application for managing restaurant reservations using MongoDB as the database backend. This ASP.NET Core application provides a complete solution for restaurant management including restaurant CRUD operations and reservation booking system.

## 🍽️ Features

### Restaurant Management
- **Add Restaurants**: Create new restaurant entries with name, cuisine type, and location
- **View Restaurants**: Browse all available restaurants with filtering capabilities
- **Edit Restaurants**: Update restaurant information as needed
- **Delete Restaurants**: Remove restaurants from the system

### Reservation System
- **Book Reservations**: Create reservations for specific restaurants and dates
- **View Reservations**: Browse all reservations with restaurant details
- **Edit Reservations**: Modify existing reservation dates and times
- **Cancel Reservations**: Remove reservations from the system

### Key Capabilities
- **MongoDB Integration**: Native MongoDB support with Entity Framework Core
- **Multi-Database Support**: Can connect to both local MongoDB and MongoDB Atlas
- **Data Validation**: Comprehensive input validation and error handling
- **User-Friendly Interface**: Clean, responsive web interface
- **RESTful API**: RESTful controller patterns for scalable architecture

## 🛠️ Technology Stack

### Backend Technologies
- **ASP.NET Core 9.0** - Web framework and runtime
- **Entity Framework Core** - Object-relational mapping
- **MongoDB.EntityFrameworkCore** - MongoDB provider for EF Core
- **C# 12**

### Database
- **MongoDB** - NoSQL document database
- **MongoDB Atlas** - Cloud-hosted MongoDB (optional)
- **Local MongoDB** - Development and testing support

### Frontend Technologies
- **Razor Pages** - Server-side rendering
- **HTML5/CSS3** - Modern web standards
- **Bootstrap** - Responsive UI framework
- **JavaScript** - Client-side interactivity

## 📋 System Requirements

### Development Environment
- **.NET 9.0 SDK** or later
- **Visual Studio 2022** or VS Code with C# extension
- **MongoDB** (local installation or Atlas account)

### Runtime Requirements
- **.NET 9.0 Runtime** (for deployment)
- **MongoDB connection** (local or cloud)

## 🚀 Installation & Setup

### 1. Prerequisites

#### Install .NET 9.0
Download and install from [Microsoft's official site](https://dotnet.microsoft.com/download/dotnet/9.0)

#### Install MongoDB
**Option A: Local MongoDB**
```bash
# Windows (using Chocolatey)
choco install mongodb

# macOS (using Homebrew)
brew install mongodb/brew/mongodb-community

# Linux (Ubuntu/Debian)
sudo apt-get install mongodb
```

**Option B: MongoDB Atlas (Cloud)**
1. Sign up at [MongoDB Atlas](https://www.mongodb.com/atlas)
2. Create a free cluster
3. Get connection string from Atlas dashboard

### 2. Clone and Setup

```bash
# Clone the repository
git clone https://github.com/yourusername/restaurant-reservation-system.git
cd restaurant-reservation-system

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build
```

### 3. Database Configuration

#### Option A: Local MongoDB
1. Start MongoDB service:
```bash
# Windows
net start MongoDB

# macOS
brew services start mongodb/brew/mongodb-community

# Linux
sudo systemctl start mongodb
```

2. Update `appsettings.json`:
```json
{
  "MongoDBSettings": {
    "AtlasURI": "",
    "DatabaseName": "restaurant_reservations",
    "LocalURI": "mongodb://localhost:27017",
    "UseLocalMongoDB": true
  }
}
```

#### Option B: MongoDB Atlas
1. Get your connection string from Atlas dashboard
2. Update `appsettings.json`:
```json
{
  "MongoDBSettings": {
    "AtlasURI": "mongodb+srv://username:password@cluster0.mongodb.net/restaurant_reservations?retryWrites=true&w=majority",
    "DatabaseName": "restaurant_reservations",
    "LocalURI": "",
    "UseLocalMongoDB": false
  }
}
```

### 4. Security Configuration

#### Environment Variables (Recommended)
Create a `.env` file or use environment variables to store sensitive data:

```bash
# For local development
export MONGODB_ATLAS_URI="mongodb+srv://username:password@cluster0.mongodb.net"
export MONGODB_DATABASE_NAME="restaurant_reservations"
```

#### Application Settings
Update `appsettings.Development.json` for development:
```json
{
  "MongoDBSettings": {
    "AtlasURI": "",
    "DatabaseName": "restaurant_reservations_dev",
    "LocalURI": "mongodb://localhost:27017",
    "UseLocalMongoDB": true
  }
}
```

### 5. Run the Application

```bash
# Development mode
dotnet run

# Or using Visual Studio
# Press F5 or click "Start Debugging"
```

The application will start on `https://localhost:5001` (or similar port).

## 📖 Usage Guide

### Restaurant Management

1. **Add a Restaurant**
   - Navigate to "Restaurants" → "Add Restaurant"
   - Fill in restaurant details (name, cuisine, borough)
   - Click "Save" to create the restaurant

2. **View Restaurants**
   - Visit the "Restaurants" page to see all available restaurants
   - Use browser search or implement filtering as needed

3. **Edit Restaurant**
   - Click "Edit" on any restaurant
   - Modify the information
   - Save changes

4. **Delete Restaurant**
   - Click "Delete" on any restaurant
   - Confirm deletion in the confirmation dialog

### Reservation System

1. **Make a Reservation**
   - Go to the "Restaurants" page
   - Click "Reserve" on your desired restaurant
   - Select date and time
   - Confirm reservation

2. **View Reservations**
   - Navigate to "Reservations" page
   - See all current reservations with restaurant details

3. **Edit Reservation**
   - Click "Edit" on any reservation
   - Modify date/time as needed
   - Save changes

4. **Cancel Reservation**
   - Click "Delete" on any reservation
   - Confirm cancellation

## 🗄️ Database Schema

### Restaurant Collection
```javascript
{
  "_id": ObjectId("..."),
  "name": "Restaurant Name",
  "cuisine": "Cuisine Type",
  "borough": "Location/Borough"
}
```

### Reservation Collection
```javascript
{
  "_id": ObjectId("..."),
  "RestaurantId": ObjectId("..."),
  "RestaurantName": "Restaurant Name",
  "date": ISODate("2024-01-15T18:00:00Z")
}
```

## 🔒 Security Considerations

### Data Protection
- **Connection String Security**: Never commit connection strings to version control
- **Environment Variables**: Use environment variables for sensitive configuration
- **Input Validation**: All user inputs are validated on both client and server sides
- **Error Handling**: Generic error messages to prevent information disclosure

### MongoDB Security
- **Authentication**: Always use authenticated MongoDB connections
- **Network Security**: Use VPN or private networks for production deployments
- **Database Permissions**: Limit database user permissions to minimum required
- **SSL/TLS**: Enable SSL/TLS for all MongoDB connections

### Best Practices
```csharp
// Example: Secure connection string handling
public class MongoDBSettings
{
    public string AtlasURI { get; set; }
    public string DatabaseName { get; set; }
    public string LocalURI { get; set; }
    public bool UseLocalMongoDB { get; set; }

    // Never expose connection strings in logs or responses
    public string ConnectionString => UseLocalMongoDB ? LocalURI : AtlasURI;
}
```

## 🐛 Troubleshooting

### Common Issues

**MongoDB Connection Failed**
```bash
# Check if MongoDB is running
netstat -an | grep 27017

# Verify connection string format
mongodb://username:password@localhost:27017/database

# Check firewall settings
```

**Application Won't Start**
```bash
# Check .NET version
dotnet --version

# Verify dependencies
dotnet restore

# Check for compilation errors
dotnet build
```

**Database Operations Fail**
```bash
# Verify MongoDB service is running
# Check connection string in appsettings.json
# Ensure database user has proper permissions
# Check MongoDB logs for specific errors
```

### Debug Mode
Enable detailed logging in `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft": "Warning"
    }
  }
}
```

## 🚀 Deployment

### Production Deployment

1. **Prepare Production Environment**
   ```bash
   # Build for production
   dotnet publish -c Release -o ./publish
   
   # Set production environment
   export ASPNETCORE_ENVIRONMENT=Production
   ```

2. **Configure Production Database**
   - Use MongoDB Atlas for production
   - Set up proper user permissions
   - Enable SSL/TLS connections

3. **Deploy Application**
   ```bash
   # Copy published files to server
   # Configure web server (IIS, Nginx, etc.)
   # Set up SSL certificates
   ```

### Docker Deployment (Optional)
Create `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MongoDb.dll"]
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.