//using Microsoft.EntityFrameworkCore;
//using Scaffold.Data;
//using Scaffold.Models;

//namespace Scaffold
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            ApplactionDbContext db = new();


//            #region 1
//            //var Customers = db.Customers.AsQueryable();
//            //Customers = Customers.Select(c => new Customer
//            //{
//            //    FirstName = c.FirstName,
//            //    LastName = c.LastName,
//            //    Email = c.Email
//            //}
//            //);

//            //foreach (var item in Customers)
//            //{
//            //    Console.WriteLine($"Name: {item.FirstName} {item.LastName}, Email: {item.Email}");

//            //}
//            #endregion

//            #region 2
//            //var orders = db.Orders .Where(o => o.StaffId == 3) .Select(o => new
//            //{
//            //o.OrderId,
//            //o.OrderDate,
//            //o.CustomerId,
//            //o.StoreId,
//            //o.StaffId
//            //});

//            //foreach (var order in orders)
//            //{
//            //  Console.WriteLine($"Order ID: {order.OrderId}, Date: {order.OrderDate}, Customer ID: {order.CustomerId}, Store ID: {order.StoreId}, Staff ID: {order.StaffId}");
//            //}
//            #endregion



//            #region 3
//            // var mountainBikes = db.Products.Where(p => p.Category.CategoryName == "Mountain Bikes")
//            //.Select(p => new { p.ProductName });

//            // foreach (var p in mountainBikes)
//            //  Console.WriteLine($"{p.ProductName}");

//            #endregion
//            #region 4
//            //var ordersPerStore = db.Orders
//            //.GroupBy(o => o.StoreId)
//            //.Select(g => new { StoreId = g.Key, Count = g.Count() });

//            //foreach (var s in ordersPerStore)
//            // Console.WriteLine($"Store {s.StoreId} => {s.Count} orders");

//            #endregion
//            #region 5
//            var unshippedOrders = db.Orders
//           .Where(o => o.ShippedDate == null)
//           .Select(o => new { o.OrderId, o.OrderDate });

//            foreach (var o in unshippedOrders)
//                Console.WriteLine($"Unshipped Order: {o.OrderId}");


//            #endregion
//            #region 6
//            var customerOrders = db.Orders
//              .GroupBy(o => o.Customer)
//           .Select(g => new {
//        FullName = g.Key.FirstName + " " + g.Key.LastName,
//         Count = g.Count()
//    });

//            foreach (var c in customerOrders)
//                Console.WriteLine($"{c.FullName} => {c.Count} orders");


//            #endregion
//            #region 7
//            var neverOrdered = db.Products
//    .Where(p => !db.OrderItems.Any(oi => oi.ProductId == p.ProductId));

//            foreach (var p in neverOrdered)
//                Console.WriteLine($"Not ordered: {p.ProductName}");

//            #endregion

//            #region 8
//            var lowStock = db.Stocks
//    .Where(s => s.Quantity < 5)
//    .Select(s => new { s.Product.ProductName, s.Quantity, s.Store.StoreName });

//            foreach (var s in lowStock)
//                Console.WriteLine($"{s.ProductName} in {s.StoreName} => {s.Quantity}");

//            #endregion

//            #region 9
//            var firstProduct = db.Products.FirstOrDefault();
//            Console.WriteLine($"First Product: {firstProduct?.ProductName}");
//            #endregion
//            #region 10

//            int year = 2020;
//            var modelYearProducts = db.Products
//                .Where(p => p.ModelYear == year);

//            foreach (var p in modelYearProducts)
//                Console.WriteLine($"{p.ProductName} - {p.ModelYear}");

//            #endregion
//            #region 11
//            var productOrders = db.OrderItems
//    .GroupBy(oi => oi.Product)
//    .Select(g => new { g.Key.ProductName, Count = g.Count() });

//            foreach (var p in productOrders)
//                Console.WriteLine($"{p.ProductName} ordered {p.Count} times");


//            #endregion
//            #region 12
//            var productOrder = db.OrderItems
//    .GroupBy(oi => oi.Product)
//    .Select(g => new { g.Key.ProductName, Count = g.Count() });

//            foreach (var p in productOrders)
//                Console.WriteLine($"{p.ProductName} ordered {p.Count} times");

//            #endregion
//            #region 13
           
// var avgPrice = db.Products.Average(p => p.ListPrice);
//            Console.WriteLine($"Average price: {avgPrice}");

//            #endregion




//            #region 14
//            int productId = 5;
//            var specificProduct = db.Products.FirstOrDefault(p => p.ProductId == productId);
//            Console.WriteLine($"Product: {specificProduct?.ProductName}");
//            #endregion
//            #region 15
//            var highQtyProducts = db.OrderItems
//    .Where(oi => oi.Quantity > 3)
//    .Select(oi => new { oi.Product.ProductName, oi.Quantity });

//            foreach (var p in highQtyProducts)
//                Console.WriteLine($"{p.ProductName} - Qty: {p.Quantity}");


//            #endregion
//            #region 16
//            var staffWork = db.Orders
//    .GroupBy(o => o.Staff)
//    .Select(g => new {
//        StaffName = g.Key.FirstName + " " + g.Key.LastName,
//        Count = g.Count()
//    });

//            foreach (var s in staffWork)
//                Console.WriteLine($"{s.StaffName}: {s.Count} orders");


//            #endregion
//            #region 17
//            var activeStaff = db.Staffs 
//           .Where(s => s.Active == true)
//           .Select(s => new { s.FirstName, s.LastName, s.Phone });

//            foreach (var s in activeStaff)
//                Console.WriteLine($"{s.FirstName} {s.LastName} - {s.Phone}");

//            #endregion
//            #region 18
//            var productDetails = db.Products
//    .Select(p => new { p.ProductName, p.Brand.BrandName, p.Category.CategoryName });

//            foreach (var p in productDetails)
//                Console.WriteLine($"{p.ProductName} - {p.BrandName} - {p.CategoryName}");

//            #endregion
//            #region 19
//            var completedOrders = db.Orders
//    .Where(o => o.OrderStatus == 4)
//    .Select(o => new { o.OrderId, o.OrderDate });

//            foreach (var o in completedOrders)
//                Console.WriteLine($"Completed Order: {o.OrderId}");

//            #endregion
//            #region 20
//            var totalQtySold = db.OrderItems
//    .GroupBy(oi => oi.Product)
//    .Select(g => new { g.Key.ProductName, TotalQty = g.Sum(x => x.Quantity) });

//            foreach (var p in totalQtySold)
//                Console.WriteLine($"{p.ProductName} => Total sold: {p.TotalQty}");
//            #endregion

//        }
//    }
//}
