AgriConnect4 - README
📌 Project Overview
AgriConnect4 is a web-based agricultural platform that enables farmers to list and manage products while employees monitor and filter product listings. The system offers authentication, role-based access control, and data management.

This README provides a thorough explanation of the application, including setup instructions, system functionalities, and usage guidelines.

⚙️ Setup Instructions
Prerequisites
Before setting up the project, ensure you have the following installed: ✅ .NET 6 SDK ✅ Visual Studio 2022 or Visual Studio Code ✅ SQL Server ✅ Git

1️⃣ Clone the Repository
Open a terminal and run:

sh
git clone https://github.com/YOUR_GITHUB_USERNAME/AgriConnect4.git
cd AgriConnect4
2️⃣ Configure the Database
Open appsettings.json.

Update the connection string to match your SQL Server setup:

json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=AgriConnect4DB;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
}
Apply migrations:

sh
dotnet ef database update
3️⃣ Build the Project
Run:

sh
dotnet build
4️⃣ Run the Application
Start the application with:

sh
dotnet run
Then open http://localhost:5000 in your browser to interact with the platform.

🚀 System Functionalities & User Roles
👨‍🌾 Farmer Role
Can add products to the system.

👨‍💼 Employee Role
Can view all products.

Can filter products by category or farmer ID.

Cannot modify farmer records.

📌 Authentication & Access Control
Farmers can only access their own products.

Employees have broader access but cannot change farmer records.

Unauthorized users are redirected to a custom access denied page.

🎯 How to Use Filtering
Filter Products by Category & Farmer ID
Navigate to the Products List (http://localhost:5000/Products).

Use the filter form at the top of the page.

Enter a category name or Farmer ID.

Click the Filter button, and results will update dynamically.

📌 Debugging & Troubleshooting
✅ If authentication issues occur, ensure farmers and employees have assigned roles in the database. ✅ If migrations need reapplying:

sh
dotnet ef migrations add InitialCreate
dotnet ef database update
✅ Use Ctrl + F5 in Visual Studio to start without debugging.

🔗 Additional Resources
✔ .NET Core Docs ✔ Entity Framework Docs ✔ ASP.NET Identity Guide

🚀 Ready to Launch?
Once set up, navigate to http://localhost:5000, log in, and start managing products! 🎉
