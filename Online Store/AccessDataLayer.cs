using Online_StoreData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_StoreData
{
    public class clsDataAccessSettings
    {
        public static string ConnectionSetting = "Server=.;Database=OnlineStoreDB;Integrated Security=True;";
    }
    public class clsDataAccessLayer_Buyer
    {
        public static bool AddBuyer(string FullName, string Email, string Password, string Phone, string Address)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Buyers(FullName,Email,Password,Phone,Address)
                Values(@FullName,@Email,@Password,@Phone,@Address);";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@FullName", FullName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Password", Password);
            bool IsAddendum = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                if (row > 0)
                {
                    IsAddendum = true;
                }
                else
                {
                    IsAddendum = false;
                }

            }
            catch (Exception ex)
            {
                IsAddendum = false;
            }
            finally
            {
                connection.Close();
            }
            return IsAddendum;
        }


        public static DataTable GetBuyer(string Email, string Password)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BuyerID");
            dt.Columns.Add("FullName");
            dt.Columns.Add("Email");
            dt.Columns.Add("Password");
            dt.Columns.Add("Phone");
            dt.Columns.Add("Address");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Buyers where Email = @Email and Password = @Password ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool IsFound(string Email)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"select f =1 from Buyers where Email = @Email;";
            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@Email", Email);

            bool IsFound = false;
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)
                    IsFound = true;
                else
                    IsFound = false;

            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

    }

    public class clsDataAccessLayer_Seller
    {
        public static bool AddSeller(string FullName, string Email, string Password, string Phone, string Address)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Sellers(FullName,Email,Password,Phone,Address)
                Values(@FullName,@Email,@Password,@Phone,@Address);";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@FullName", FullName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Password", Password);
            bool IsAddendum = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                if (row > 0)
                {
                    IsAddendum = true;
                }
                else
                {
                    IsAddendum = false;
                }

            }
            catch (Exception ex)
            {
                IsAddendum = false;
            }
            finally
            {
                connection.Close();
            }
            return IsAddendum;
        }
        public static DataTable GetSeller(string Email, string Password)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SellerID");
            dt.Columns.Add("FullName");
            dt.Columns.Add("Email");
            dt.Columns.Add("Password");
            dt.Columns.Add("Phone");
            dt.Columns.Add("Address");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Sellers where Email = @Email and Password = @Password";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Email", Email);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);
                }
                else
                    dt = null;
            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static int GetSellerIDByProductID(int ProductID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"select SellerID from Products where ProductID = @ProductID ;";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            int ID = 0;
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }

            }
            catch (Exception ex)
            {
                ID = 0;
            }
            finally
            {
                connection.Close();
            }
            return ID;
        }
        public static bool IsFound(string Email)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"select f =1 from Sellers where Email = @Email;";
            SqlCommand command = new SqlCommand(quere, connection);
 
            command.Parameters.AddWithValue("@Email", Email);
            
            bool IsFound = false;
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result!=null)
                    IsFound = true;
                else
                    IsFound = false;

            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
    }

    public class clsDataAccessLayer_Product
    {
        public static bool AddNewProduct(string ProductName, string Description, decimal Price, int Stock, string ImagePath, int CategoryID,
            int SellerID, int Sold)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Products(ProductName,Description,Price,Stock,ImagePath,CategoryID,SellerID,Sold)
                Values(@ProductName,@Description,@Price,@Stock,@ImagePath,@CategoryID,@SellerID,@Sold);";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@ProductName", ProductName);
            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@Price", Price);
            command.Parameters.AddWithValue("@Stock", Stock);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@SellerID", SellerID);
            command.Parameters.AddWithValue("@Sold", Sold);

            bool IsAddendum = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                if (row > 0)
                {
                    IsAddendum = true;
                }
                else
                {
                    IsAddendum = false;
                }

            }
            catch (Exception ex)
            {
                 
                IsAddendum = false;
            }
            finally
            {
                connection.Close();
            }
            return IsAddendum;
        }
        public static DataTable GetAllProductBySellerID(int ID)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID");
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Description");
            dt.Columns.Add("Price");
            dt.Columns.Add("Stock");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("CategoryID");
            dt.Columns.Add("SellerID");
            dt.Columns.Add("Sold");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Products where SellerID = @ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5], reader[6], reader[7], reader[8]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static int GetTotalProducts(int SellerID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select Count(*) from Products where SellerID = @SellerID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SellerID", SellerID);
            int Count = 0;
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    Count = insertedID;
                }
                else
                    Count = 0;

            }
            catch (Exception ex)
            {
                Count = 0;
            }
            finally
            {
                connection.Close();
            }
            return Count;
        }
        public static DataTable GetAllProductBySellerIDFilter(int SellerID,int CategoryID) 
        {

            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID");
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Description");
            dt.Columns.Add("Price");
            dt.Columns.Add("Stock");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("CategoryID");
            dt.Columns.Add("SellerID");
            dt.Columns.Add("Sold");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Products where SellerID = @SellerID and CategoryID=@CategoryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SellerID", SellerID);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5], reader[6], reader[7], reader[8]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool UpdateProduct(int ProductID,string ProductName, string Description, decimal Price,
            int Stock, string ImagePath, int CategoryID,
            int SellerID, int Sold)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"UPDATE Products
                 SET ProductName = @ProductName,
                     Description = @Description,
                     Price = @Price,
                     Stock = @Stock,
                     ImagePath = @ImagePath,
                     CategoryID = @CategoryID,
                     SellerID = @SellerID,
                     Sold = @Sold
                 WHERE ProductID = @ProductID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            command.Parameters.AddWithValue("@ProductName", ProductName);
            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@Price", Price);
            command.Parameters.AddWithValue("@Stock", Stock);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@SellerID", SellerID);
            command.Parameters.AddWithValue("@Sold", Sold);

            bool IsEditendum = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                if (row > 0)
                {
                    IsEditendum = true;
                }
                else
                {
                    IsEditendum = false;
                }

            }
            catch (Exception ex)
            {
                 
                IsEditendum = false;
            }
            finally
            {
                connection.Close();
            }
            return IsEditendum;
        }
        public static DataTable GetProduct(int ProductID)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID");
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Description");
            dt.Columns.Add("Price");
            dt.Columns.Add("Stock");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("CategoryID");
            dt.Columns.Add("SellerID");
            dt.Columns.Add("Sold");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Products where ProductID = @ProductID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", ProductID);
           
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5], reader[6], reader[7], reader[8]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool DeleteProduct(int ProductID) 
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"Delete Products WHERE ProductID = @ProductID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", ProductID);
           
            bool IsDeleteendum = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                if (row > 0)
                {
                    IsDeleteendum = true;
                }
                else
                {
                    IsDeleteendum = false;
                }

            }
            catch (Exception ex)
            {

                IsDeleteendum = false;
            }
            finally
            {
                connection.Close();
            }
            return IsDeleteendum;
        }
        public static DataTable GetAllProduct()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID");
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Description");
            dt.Columns.Add("Price");
            dt.Columns.Add("Stock");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("CategoryID");
            dt.Columns.Add("SellerID");
            dt.Columns.Add("Sold");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Products";
            SqlCommand command = new SqlCommand(query, connection);
    
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5], reader[6], reader[7], reader[8]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllProductByFilter(int CategoryID)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID");
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Description");
            dt.Columns.Add("Price");
            dt.Columns.Add("Stock");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("CategoryID");
            dt.Columns.Add("SellerID");
            dt.Columns.Add("Sold");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Products where  CategoryID=@CategoryID";
            SqlCommand command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                    dt.Rows.Add(reader[0], reader[1], reader[2], reader[3], reader[4], reader[5], reader[6], reader[7], reader[8]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static void UpdateStockANdSold(int Quantity,int ProductID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"UPDATE Products
                 SET 
                     
                     Stock = Stock-@Quantity,
                     
                     Sold = Sold + @Quantity
                 WHERE ProductID = @ProductID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            command.Parameters.AddWithValue("@Quantity", Quantity);
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                

            }
            catch (Exception ex)
            {

               
            }
            finally
            {
                connection.Close();
            }
            
        }
    }

    public class clsDataAccessLayer_Category
    {
        public static int GetCategoryIDByCategoryName(string CategoryName)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select CategoryID from Categories where CategoryName = @CategoryName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CategoryName", CategoryName);
            int ID = 0;
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return ID;
        }
        public static string GetCategoryNameByCategoryID(int CategoryID) 
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select CategoryName from Categories where CategoryID = @CategoryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            string CategoryName = "";
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    CategoryName = result.ToString();
                }
                else
                    CategoryName = null;

            }
            catch (Exception ex)
            {
                CategoryName = null;
            }
            finally
            {
                connection.Close();
            }
            return CategoryName;
        
        }

    }
    public class clsDataAccessLayer_Coupon
    {
        public static bool AddNewCoupon(string Code, decimal Discount, DateTime ExpiryDate, int SellerID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Coupons(Code,Discount,ExpiryDate,SellerID)
                Values(@Code,@Discount,@ExpiryDate,@SellerID);";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("@Discount", Discount);
            command.Parameters.AddWithValue("@ExpiryDate", ExpiryDate);
            command.Parameters.AddWithValue("@SellerID", SellerID);

            bool IsAddendum = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

                if (row > 0)
                {
                    IsAddendum = true;
                }
                else
                {
                    IsAddendum = false;
                }

            }
            catch (Exception ex)
            {
                 
                IsAddendum = false;
            }
            finally
            {
                connection.Close();
            }
            return IsAddendum;
        }
        public static DataTable GetCoupon(int SellerID,string Code)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CouponID");
            dt.Columns.Add("Discount");
           

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select * from Coupons where  SellerID=@SellerID and Code = @Code";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SellerID", SellerID);
            command.Parameters.AddWithValue("@Code", Code);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                    dt.Rows.Add(reader["CouponID"], reader["Discount"]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
    }
    public class clsDataAccessLayer_Order
    {
        public static int GetTotalReveune(int SellerID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = "Select Count(*) from Orders where SellerID = @SellerID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SellerID", SellerID);
            int Count = 0;
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    Count = insertedID;
                }
                else
                    Count = 0;

            }
            catch (Exception ex)
            {
                Count = 0;
            }
            finally
            {
                connection.Close();
            }
            return Count;
        }
        public static DataTable GetAllOrders(int SellerID)
        {
            DataTable dt = new DataTable();
            
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Date");
            dt.Columns.Add("Price");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("BuyerFullName");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"SELECT Products.ImagePath, Products.ProductName, Products.Price, 
                Orders.OrderDate, Buyers.FullName FROM Buyers INNER JOIN
                Orders ON Buyers.BuyerID = Orders.BuyerID INNER JOIN Products ON Orders.ProductID = Products.ProductID 
                where Orders.SellerID = @SellerID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@SellerID", SellerID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                    dt.Rows.Add(reader["ProductName"], reader["OrderDate"], reader["Price"], reader["ImagePath"], reader["FullName"]);

            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static DataTable GetAllOrdersByBuyerID(int BuyerID)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ProductName");
            dt.Columns.Add("Date");
            dt.Columns.Add("Price");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("BuyerFullName");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"SELECT Products.ImagePath, Products.ProductName, Products.Price, 
                Orders.OrderDate, Buyers.FullName FROM Buyers INNER JOIN
                Orders ON Buyers.BuyerID = Orders.BuyerID INNER JOIN Products ON Orders.ProductID = Products.ProductID 
                where Orders.BuyerID = @BuyerID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BuyerID", BuyerID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                   
                    dt.Rows.Add(reader["ProductName"], reader["OrderDate"], reader["Price"], reader["ImagePath"], reader["FullName"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static void AddNewOrder(int BuyerID, DateTime DateNow, int ProductID, int SellerID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Orders(BuyerID,OrderDate,ProductID,SellerID)
                Values(@BuyerID,@OrderDate,@ProductID,@SellerID);";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@BuyerID", BuyerID);
            command.Parameters.AddWithValue("@OrderDate", DateNow);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            command.Parameters.AddWithValue("@SellerID", SellerID);

            
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

               MessageBox.Show(ex.Message);
            
            }
            finally
            {
                connection.Close();
            }
           
        }
    }
    public class clsDataAccessLayer_Card
    {
        public static bool AddNewProduct(int ProductID,int BuyerID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Cart(BuyerID,ProductID)
                Values(@BuyerID,@ProductID);";
            SqlCommand command = new SqlCommand(quere, connection);
            command.Parameters.AddWithValue("@BuyerID", BuyerID);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            bool Success = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();
                if (row>0)
                    Success = true;
                else
                    Success = false;
            }
            catch (Exception ex)
            {
                
                Success = false;
            }
            finally
            {
                connection.Close();
            }
            return Success;
        }
        public static DataTable GetAllProduct(int BuyerID)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ProductID");
            dt.Columns.Add("ImagePath");
            dt.Columns.Add("ProductName");
            dt.Columns.Add("Price");

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"SELECT Products.ProductID,
       Products.ImagePath,
       Products.ProductName,
       Products.Price FROM Buyers
          INNER JOIN Cart ON Buyers.BuyerID = Cart.BuyerID
        INNER JOIN Products ON Cart.ProductID = Products.ProductID
         WHERE Cart.BuyerID = @BuyerID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BuyerID", BuyerID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {

                    dt.Rows.Add(reader["ProductID"],reader["ImagePath"],reader["ProductName"],reader["Price"]);
                }
            }
            catch (Exception ex)
            {
              
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool Delete(int ProductID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"delete Cart where ProductID = @ProductID;";

            SqlCommand command = new SqlCommand(quere, connection);
           
            command.Parameters.AddWithValue("@ProductID", ProductID);
            bool Success = false;
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();
                if (row > 0)
                    Success = true;
                else
                    Success = false;
            }
            catch (Exception ex)
            {

                Success = false;
            }
            finally
            {
                connection.Close();
            }
            return Success;
        }
    }
    public class clsDataAccessLayer_Rating
    {
        public static DataTable GetAllRatings(int ProductID)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("RatingID");
            dt.Columns.Add("BuyerID");
            dt.Columns.Add("ProductID");
            dt.Columns.Add("Star");
            dt.Columns.Add("FullName");
          
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string query = @"SELECT        Ratings.RatingID, Ratings.BuyerID, Ratings.ProductID, Ratings.Star, Buyers.FullName
FROM            Buyers INNER JOIN
                         Ratings ON Buyers.BuyerID = Ratings.BuyerID where Ratings.ProductID = @ProductID ";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", ProductID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {

                    dt.Rows.Add(reader["RatingID"], reader["BuyerID"],reader["ProductID"], reader["Star"], reader["FullName"]);
                }
            }
            catch (Exception ex)
            {

                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static void AddNewRating(int BuyerID,int ProductID,int Star)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionSetting);
            string quere = @"insert into Ratings(BuyerID,ProductID,Star)
                Values(@BuyerID,@ProductID,@Star);";
            SqlCommand command = new SqlCommand(quere, connection);

            command.Parameters.AddWithValue("@BuyerID", BuyerID);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            command.Parameters.AddWithValue("@Star", Star);
           
            try
            {
                connection.Open();
                int row = command.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                
            }
            finally
            {
                connection.Close();
            }
           
        }
    }
}

