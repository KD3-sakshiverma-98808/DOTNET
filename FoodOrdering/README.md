# Case Study: Online Food Ordering System (Backend API)

**Submitted by:** Shashank
**Roll No:** ____________
**Subject:** ____________

## 1. Introduction
Nowadays most of us order food from our phone. In this case study I have made the backend of a
simple food ordering system. It has no frontend. All the APIs are tested using Postman.

## 2. Problem Statement
A small restaurant takes orders on phone calls. Orders can be written wrongly and there is no
proper history. We need a system where a customer can register, see the menu, place an order
and check old orders.

## 3. Objectives
- To understand how a REST API works
- To connect ASP.NET Core with SQL Server using Entity Framework Core
- To add login using JWT token
- To store passwords safely using BCrypt
- To upload food images

## 4. Technology Used
| Part | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 8) |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Login | JWT |
| Password hashing | BCrypt.Net |
| Testing | Postman |

## 5. Folder Structure
```
FoodOrdering/
├── Controllers/     UserController, FoodController, OrdersController
├── Models/          User, Food, Order, OrderDetail, AppDbContext, ApiResult, ResultHelper
├── DTOs/            SignupDto, SigninDto, UpdateMobileDto, FoodCreateDto, PlaceOrderDto, CartItemDto
├── Properties/      launchSettings.json
├── wwwroot/foodImages/
├── appsettings.json
├── database.sql
└── Program.cs
```
Controllers handle the requests, Models match the database tables, and DTOs carry only the data
that the user is allowed to send.

## 6. Database Design
| Table | Columns |
|---|---|
| Users | Uid (PK), Name, Email (unique), Password, Mobile |
| Food | Fid (PK), Name, Price, Description, ImageFilename |
| Orders | Oid (PK), Uid (FK), TotalAmount, OrderDate |
| OrderDetails | OdId (PK), Oid (FK), Fid (FK), Quantity, Price |

One user can have many orders. One order can have many items.

## 7. How to Run
1. Open `database.sql` in SSMS and execute it.
2. Check the connection string in `appsettings.json`. For SQL Express use `Server=.\\SQLEXPRESS`.
3. Run `dotnet dev-certs https --trust` (only first time).
4. Run `dotnet run`.
5. Open Postman and use `https://localhost:7167`.

The model classes are written by hand to match the tables, so scaffolding is not needed.

## 8. API List
| Method | URL | Login needed | Work |
|---|---|---|---|
| POST | /user/signup | No | Register |
| POST | /user/signin | No | Login, gives token |
| GET | /user | Yes | View profile |
| PUT | /user/mobile | Yes | Change mobile |
| DELETE | /user | Yes | Delete account |
| POST | /food | Yes | Add food with image |
| GET | /food/menu | No | View menu |
| POST | /order | Yes | Place order |
| GET | /order | Yes | My orders |

For protected APIs, send header `Authorization: Bearer <token>`.

## 9. Sample Requests
Signup
```json
{ "name": "Ravi Kumar", "email": "ravi@example.com", "password": "pass123", "mobile": "9876543210" }
```
Signin
```json
{ "email": "ravi@example.com", "password": "pass123" }
```
Add food (form-data): `name`, `price`, `description`, `image`

Place order (use a food id shown in the menu)
```json
{ "cartItems": [ { "fid": 1, "quantity": 2 } ] }
```
Every response has the same format:
```json
{ "status": "success", "data": "Signup successful.", "error": null }
```

## 10. Working
First the user signs up. The password is converted into a hash, so the real password is never saved.
At signin the password is checked and a token is given, which is valid for 2 hours. While placing an
order, the price is taken from the database and the total is calculated by the server, so nobody can
change the price from outside.

## 11. Limitations
- There is no admin role, so any logged in user can add food.
- No online payment and no order status.
- Order history shows only order total and date, not the items.

## 12. Future Scope
Admin login, order tracking, payment and a React frontend.

## 13. Conclusion
From this case study I understood how a request goes from Postman to the controller and then to
the database. I also learned why passwords should be hashed and how a token protects an API.
