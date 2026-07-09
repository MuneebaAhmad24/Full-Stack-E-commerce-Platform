#  Role-Based Clothing Store Management System

## Overview

The Role-Based Clothing Store Management System is a full-stack e-commerce web application developed using ASP.NET MVC and Entity Framework (Database-First). It enables customers to browse products, manage shopping carts, place orders, and track purchases while allowing administrators to manage products, inventory, and customer orders through a secure role-based system.

---

##  Features

### Customer

- Register and login securely
- Browse clothing products
- View product details
- Add products to cart
- Update cart quantity
- Remove items from cart
- Checkout
- Place orders
- View order confirmation
- View order history
- Cancel eligible orders

### Shopping Cart

- Dynamic shopping cart
- Quantity updates
- Stock validation
- Automatic subtotal calculation
- Cart summary
- Remove individual items
- Clear cart

### Order Management

- Secure checkout
- Shipping information
- Payment method selection
- Order confirmation
- Order history
- Order cancellation
- Automatic inventory update

### Admin

- Add products
- Update products
- Delete products
- Manage inventory
- Manage product availability

---

##  Technologies Used

- ASP.NET MVC 5 (.NET Framework)
- C#
- Entity Framework (Database-First)
- SQL Server
- ASP.NET Identity
- Razor Views
- Bootstrap
- HTML
- CSS
- JavaScript
- jQuery

---
## project video

https://drive.google.com/file/d/1_HkD6K0j-U0-y7fnefErfQMkgyBbtxtH/view?usp=drivesdk

##  Database

Main Tables

- AspNetUsers
- AspNetRoles
- Products
- Cart
- CartItems
- Orders
- OrderDetails

---

## Security Features

- ASP.NET Identity Authentication
- Role-Based Authorization
- Anti-Forgery Token Validation
- Model Validation
- User-Specific Order Access
- Stock Validation

---
##  Installation

1. Clone the repository.

```bash
git clone https://github.com/MuneebaAhmad24/Full-Stack-E-commerce-Platform
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

4. Import the SQL database.

5. Update the connection string inside `Web.config`.

6. Build and run the project.


##  Developer

Developed by **Muneeba Ahmad**