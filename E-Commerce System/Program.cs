using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using E_Commerce_System.Models;

namespace E_Commerce_System
{
    internal class Program
    {
        public static ECommerceContext context = new ECommerceContext();

        
        // 01. Register a New User 
        static void RegisterNewUser()
        {
            Console.WriteLine("\n=== Register a New User ===");

            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Password Hash: ");
            string passwordHash = Console.ReadLine();

            Console.Write("Enter Full Name: ");
            string fullName = Console.ReadLine();

            User newUser = new User
            {
                username = username,
                email = email,
                passwordHash = passwordHash,
                fullName = fullName,
                registrationDate = DateTime.Now,
                isActive = true
            };

            context.Users.Add(newUser);
            context.SaveChanges();
            Console.WriteLine("New user ID: " + newUser.userId);
        }


        // 02. Add a New Product to a Category
        static void AddNewProduct()
        {
            Console.WriteLine("\n=== Add a New Product ===");

            var categories = context.Categories.ToList();

            if (!categories.Any())
            {
                Console.WriteLine("No categories available. Please add categories first.");
                return;
            }

            Console.WriteLine("Available Categories:");
            foreach (var category in categories)
            {
                Console.WriteLine(category.categoryId + " - " + category.categoryName);
            }

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Product Description: ");
            string description = Console.ReadLine();

            Console.Write("Enter Product Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Enter Stock Quantity: ");
            int stock = int.Parse(Console.ReadLine());

            Console.Write("Enter Category ID: ");
            int categoryId = int.Parse(Console.ReadLine());
            bool categoryExists = context.Categories.Any(c => c.categoryId == categoryId);
            if (!categoryExists)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            Product newProduct = new Product
            {
                productName = name,
                description = description,
                price = price,
                stockQuantity = stock,
                categoryId = categoryId,
                createdAt = DateTime.Now,
                isAvailable = true
            };
            context.Products.Add(newProduct);
            context.SaveChanges();

            Console.WriteLine("Product added successfully.");
            Console.WriteLine("New Product ID: " + newProduct.productId);
        }

        // 03. Place an Order 
        static void PlaceOrder()
        {
            Console.WriteLine("\n=== Place an Order ===");

            Console.Write("Enter User ID: ");
            int userId = int.Parse(Console.ReadLine());

            var user = context.Users.FirstOrDefault(u => u.userId == userId);

            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }


            Console.Write("Enter Shipping Address: ");
            string address = Console.ReadLine();

            Console.Write("Enter Payment Method: ");
            string payment = Console.ReadLine();


            Order newOrder = new Order
            {
                userId = userId,
                orderDate = DateTime.Now,
                status = "Pending",
                totalAmount = 0,
                shippingAddress = address,
                paymentMethod = payment
            };


            // Create Order first to get orderId
            context.Orders.Add(newOrder);
            context.SaveChanges();


            decimal totalAmount = 0;

            string choice = "y";


            while (choice.ToLower() == "y")
            {
                Console.WriteLine("\nAvailable Products:");

                var products = context.Products
                    .Where(p => p.stockQuantity > 0)
                    .ToList();

                foreach (var p in products)
                {
                    Console.WriteLine(p.productId + " - " + p.productName + " - Price: " + p.price);
                }


                Console.Write("\nEnter Product ID: ");
                int productId = int.Parse(Console.ReadLine());


                var product = context.Products
                    .FirstOrDefault(p => p.productId == productId);


                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                    continue;
                }


                Console.Write("Enter Quantity: ");
                int quantity = int.Parse(Console.ReadLine());


                if (product.stockQuantity < quantity)
                {
                    Console.WriteLine("Not enough stock.");
                    continue;
                }


                OrderProduct orderProduct = new OrderProduct
                {
                    orderId = newOrder.orderId,
                    productId = productId,
                    quantity = quantity,
                    unitPrice = product.price
                };


                context.OrderProducts.Add(orderProduct);


                // Reduce stock
                product.stockQuantity -= quantity;


                // Calculate total amount
                totalAmount += product.price * quantity;


                Console.Write("\nAdd another product? (y/n): ");
                choice = Console.ReadLine();
            }


            newOrder.totalAmount = totalAmount;


            context.SaveChanges();


            Console.WriteLine("Order placed successfully. Order ID: " + newOrder.orderId);
        }

        // 04. Write a Product Review 
        static void WriteProductReview()
        {
            Console.WriteLine("\n=== Write a Product Review ===");
            Console.WriteLine("\nAvailable Users:");

            var users = context.Users.ToList();

            foreach (var user in users)
            {
                Console.WriteLine(user.userId + " - " + user.fullName);
            }
            Console.Write("\nEnter User ID: ");
            int userId = int.Parse(Console.ReadLine());
            var selectedUser = context.Users.FirstOrDefault(u => u.userId == userId);
            if (selectedUser == null)
            {
                Console.WriteLine("User not found.");
                return;
            }
            Console.WriteLine("\nAvailable Products:");

            var products = context.Products.ToList();

            foreach (var product in products)
            {
                Console.WriteLine(product.productId + " - " + product.productName);
            }

            Console.Write("\nEnter Product ID: ");
            int productId = int.Parse(Console.ReadLine());
            var selectedProduct = context.Products .FirstOrDefault(p => p.productId == productId);
            if (selectedProduct == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            Console.Write("Enter Rating (1 to 5): ");
            int rating = int.Parse(Console.ReadLine());
            Console.Write("Enter Comment: ");
            string comment = Console.ReadLine();
            Review newReview = new Review
            {
                userId = userId,
                productId = productId,
                rating = rating,
                comment = comment,
                reviewDate = DateTime.Now
            };


            context.Reviews.Add(newReview);
            context.SaveChanges();

            Console.WriteLine("Review added successfully.");
        }


        // 05. Update Product Price and Availability 
        static void UpdateProductPriceAndAvailability()
        {
            Console.WriteLine("\n=== update Product Price and Availability ===");

            Console.Write("Enter Product ID: ");
            int id = int.Parse(Console.ReadLine());
            var product = context.Products.FirstOrDefault(p => p.productId == id);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            Console.Write("Enter New Price: ");
            decimal newPrice = decimal.Parse(Console.ReadLine());


            Console.Write("Enter Availability (true/false): ");
            bool isAvailable = bool.Parse(Console.ReadLine());


            product.price = newPrice;
            product.isAvailable = isAvailable;

            context.SaveChanges();
            Console.WriteLine("Product updated successfully.");
        }



        // 06. Cancel an Order 
        static void CancelOrder()
        {
            Console.WriteLine("\n=== Cancel an Order ===");
            Console.Write("Enter Order ID to cancel: ");
            int id = int.Parse(Console.ReadLine());
            // Get order
            var order = context.Orders
                .FirstOrDefault(o => o.orderId == id);
            if (order == null)
            {
                Console.WriteLine("Order not found.");
                return;
            }

            // Get products inside this order
            var orderProducts = context.OrderProducts
                .Where(op => op.orderId == id)
                .ToList();
            foreach (var item in orderProducts)
            {
                var product = context.Products
                    .FirstOrDefault(p => p.productId == item.productId);


                if (product != null)
                {
                    // Restore product stock
                    product.stockQuantity += item.quantity;
                }
            }
            // Update order status
            order.status = "Cancelled";


            context.SaveChanges();


            Console.WriteLine("Order cancelled successfully and stock restored.");
        }


        // 07. Delete a Review 
        static void DeleteReview()
        {
            Console.WriteLine("\n=== Delete a Review ===");
            Console.Write("Enter Review ID to delete: ");
            int id = int.Parse(Console.ReadLine());
            var review = context.Reviews.FirstOrDefault(r => r.reviewId == id);
            if (review == null)
            {
                Console.WriteLine("Review not found.");
                return;
            }
            context.Reviews.Remove(review);
            context.SaveChanges();
            Console.WriteLine("Review deleted successfully.");
        }


        // 08. View All Products 
        static void ViewAllProducts()
        {
            Console.WriteLine("\n=== View all Products ===");
            var products = context.Products.ToList();

            foreach (var p in products)
            {
                Console.WriteLine($"Product: {p.productName} | Price: {p.price} | Stock: {p.stockQuantity} | Available: {p.isAvailable}");
               
            }
        }

        // 09. Filter Products by Category and Price Range 
        static void FilterProducts()
        {
            Console.WriteLine("\n=== Filter Products ===");


            Console.Write("Enter Category ID: ");
            int catId = int.Parse(Console.ReadLine());


            Console.Write("Enter Minimum Price: ");
            decimal minPrice = decimal.Parse(Console.ReadLine());


            Console.Write("Enter Maximum Price: ");
            decimal maxPrice = decimal.Parse(Console.ReadLine());



            var products = context.Products
                .Where(p => p.categoryId == catId &&
                            p.price >= minPrice &&
                            p.price <= maxPrice)
                .OrderBy(p => p.price)
                .ToList();



            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine("Product: " + p.productName + " | Price: " + p.price + " | Stock: " + p.stockQuantity);
            }
        }


        // 10. Get Category with All Its Products 

        // (category and product)لأننا نريد جلب بيانات من جدولين مرتبطين include في هذا السؤال استخدمنا 
        // وليس بيانات الكاتوجري الواحد 
        // Include is used to load related data (Category with Products) in the same query.
        // لو لم نستخدم Include فإن EF Core سيجلب  Category فقط 
       

        static void GetCategoryWithProducts()
        {
            Console.WriteLine("\n=== Get Category with All Products ===");
            Console.Write("Enter Category ID: ");
            int id = int.Parse(Console.ReadLine());
            var category = context.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.categoryId == id);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }
            Console.WriteLine("\nCategory Name: " + category.categoryName);
            Console.WriteLine("Description: " + category.description);


            Console.WriteLine("\nProducts in this category:");

            foreach (var p in category.Products)
            {
                Console.WriteLine("Product: " + p.productName + " | Price: " + p.price);
            }
        }





        // 11. View Order History with Full Details 

        //ThenInclude هو متابعة تحميل العلاقات لمستوى أعمق 
        // include bring first realationship only 
        //ThenInclude تكمل حتى تصل للبيانات المطلوبه فاستطعنا تحميل  المستخدم والطلبات وعناصر الطلب  والمنتجات في كيوري واحد
       
        static void ViewOrderHistory()
        {
            Console.WriteLine("\n=== View Order History ===");
            Console.Write("Enter User ID: ");
            int id = int.Parse(Console.ReadLine());
            var user = context.Users
                .Include(u => u.Orders)
                .ThenInclude(o => o.OrderProducts)
                .ThenInclude(op => op.Product)
                .FirstOrDefault(u => u.userId == id);
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            foreach (var order in user.Orders)
            {
                Console.WriteLine("\n-------------------------");
                Console.WriteLine("Order ID: " + order.orderId);
                Console.WriteLine("Date: " + order.orderDate);
                Console.WriteLine("Status: " + order.status);
                Console.WriteLine("Total Amount: " + order.totalAmount);
                Console.WriteLine("Products:");

                foreach (var item in order.OrderProducts)
                {
                    Console.WriteLine(item.Product.productName + " | Quantity: " + item.quantity + " | Unit Price: " + item.unitPrice);
                }
            }
        }



        // 12. Product Summary Report

        // Lazy Loading: Related data is not loaded immediately.
        //EF Core sends another query when the navigation property is accessed.

        static void ProductSummaryReport()
        {
            Console.WriteLine("\n=== Product Summary Report ===");

            var report = context.Products
                .Select(p => new
                {
                    ProductName = p.productName,

                    CategoryName = p.Category.categoryName,

                    Stock = p.stockQuantity,

                    ReviewCount = p.Reviews.Count(),

                    AverageRating = p.Reviews.Average(r => (double?)r.rating) ?? 0
                })
                .ToList();
            foreach (var p in report)
            {
                Console.WriteLine(p.ProductName + " [" + p.CategoryName + "] Stock: " + p.Stock + " | " + p.AverageRating + " (" + p.ReviewCount + " reviews)");
            }


            // Lazy Loading 
            var product = context.Products.FirstOrDefault();


            if (product != null)
            {
                var reviews = product.Reviews;

                // EF Core sends another query here to load Reviews
            }
        }
        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("==========================================");
                Console.WriteLine("         E-Commerce System");
                Console.WriteLine("==========================================");
                Console.WriteLine("1  - Register New User");
                Console.WriteLine("2  - Add New Product");
                Console.WriteLine("3  - Place Order");
                Console.WriteLine("4  - Write Product Review");
                Console.WriteLine("5  - Update Product Price and Availability");
                Console.WriteLine("6  - Cancel Order");
                Console.WriteLine("7  - Delete Review");
                Console.WriteLine("8  - View All Products");
                Console.WriteLine("9  - Filter Products");
                Console.WriteLine("10 - Get Category With Products");
                Console.WriteLine("11 - View Order History");
                Console.WriteLine("12 - Product Summary Report");
                Console.WriteLine("0  - Exit");
                Console.WriteLine("==========================================");
                Console.Write("Enter your choice: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        RegisterNewUser();
                        break;

                    case 2:
                        AddNewProduct();
                        break;

                    case 3:
                        PlaceOrder();
                        break;

                    case 4:
                        WriteProductReview();
                        break;

                    case 5:
                        UpdateProductPriceAndAvailability();
                        break;

                    case 6:
                        CancelOrder();
                        break;

                    case 7:
                        DeleteReview();
                        break;

                    case 8:
                        ViewAllProducts();
                        break;

                    case 9:
                        FilterProducts();
                        break;

                    case 10:
                        GetCategoryWithProducts();
                        break;

                    case 11:
                        ViewOrderHistory();
                        break;

                    case 12:
                        ProductSummaryReport();
                        break;

                    case 0:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();


                }
            }

            Console.WriteLine("Good Bye...");
        }
    }
}
