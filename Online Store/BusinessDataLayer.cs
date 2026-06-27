using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Online_StoreData;

namespace Online_StoreBus
{

    public class clsBusiness_Buyer
    {
        public static bool AddNewBuyer(string FullName, string Email, string Password, string Phone, string Address)
        {

            return clsDataAccessLayer_Buyer.AddBuyer(FullName, Email, Password, Phone, Address);
        }
        public static DataTable GetBuyer(string Email, string Password)
        {
            return clsDataAccessLayer_Buyer.GetBuyer(Email, Password);
        }
        public static bool IsFound(string Email)
        {
            return clsDataAccessLayer_Buyer.IsFound(Email);
        }
    }
    public class clsBusiness_Seller
    {
        public static bool AddNewSeller(string FullName, string Email, string Password, string Phone, string Address)
        {

            return clsDataAccessLayer_Seller.AddSeller(FullName, Email, Password, Phone, Address);
        }
        public static DataTable GetSeller(string Email, string Password)
        {
            return clsDataAccessLayer_Seller.GetSeller(Email, Password);
        }
        public static int GetSellerIDByProductID(int ProductID) 
        {
            return clsDataAccessLayer_Seller.GetSellerIDByProductID(ProductID);
        }
        public static bool IsFound(string Email)
        {
            return clsDataAccessLayer_Seller.IsFound(Email);
        }
    }
    public class clsBusiness_Product
    {
        public static bool AddNewProduct(string ProductName, string Description, decimal Price, int Stock, string ImagePath, int CategoryID,
            int SellerID, int Sold)
        {
            return clsDataAccessLayer_Product.AddNewProduct(ProductName, Description, Price, Stock, ImagePath, CategoryID, SellerID
                , Sold);
        }
        public static DataTable GetAllProductBySellerID(int ID)
        {
            return clsDataAccessLayer_Product.GetAllProductBySellerID(ID);
        }
        public static int GetTotalProducts(int SellerID)
        {
            return clsDataAccessLayer_Product.GetTotalProducts(SellerID);
        }

        public static DataTable GetAllProductBySellerIDFilter(int SellerID, int Category)
        {
            return clsDataAccessLayer_Product.GetAllProductBySellerIDFilter(SellerID, Category);
        }
        public static bool UpdateProduct(int ProductID, string ProductName, string Description, decimal Price, int Stock, string ImagePath, int CategoryID,
            int SellerID, int Sold)
        {
            return clsDataAccessLayer_Product.UpdateProduct(ProductID, ProductName, Description, Price, Stock, ImagePath, CategoryID, SellerID
                , Sold);
        }
        public static DataTable GetProduct(int ProductID)
        {
            return clsDataAccessLayer_Product.GetProduct(ProductID);
        }
        public static bool DeleteProduct(int ProductID)
        {
            return clsDataAccessLayer_Product.DeleteProduct(ProductID);
        }
        public static DataTable GetAllProduct()
        {
            return clsDataAccessLayer_Product.GetAllProduct();
        }
        public static DataTable GetAllProductByFilter(int CategoryID)
        {
            return clsDataAccessLayer_Product.GetAllProductByFilter(CategoryID);
        }
    }
        public class clsBusiness_Category
        {
            public static int GetCategoryIDByCategoryName(string CategoryName)
            {
                return clsDataAccessLayer_Category.GetCategoryIDByCategoryName(CategoryName);

            }
            public static string GetCategoryNameByCategoryID(int CategoryID)
            {
                return clsDataAccessLayer_Category.GetCategoryNameByCategoryID(CategoryID);
            }

        }
        public class clsBusiness_Coupon
        {
            public static bool AddNewCoupon(string Code, decimal Discount, DateTime date, int SellerID)
            {
                return clsDataAccessLayer_Coupon.AddNewCoupon(Code, Discount, date, SellerID);
            }
            public static DataTable GetCoupon(int SellerID,string Code)
            {
                return clsDataAccessLayer_Coupon.GetCoupon(SellerID, Code);
            }
    
        }
        public class clsBusiness_Order
        {
            public static int GetTotalReveune(int SellerID)
            {
                return clsDataAccessLayer_Order.GetTotalReveune(SellerID);
            }
            public static DataTable GetAllOrders(int SellerID)
            {
               return clsDataAccessLayer_Order.GetAllOrders(SellerID);
            }
        public static DataTable GetAllOrdersByBuyerID(int BuyerID)
        {
            return clsDataAccessLayer_Order.GetAllOrdersByBuyerID(BuyerID);
        }
        public static void AddNewOrder(int BuyerID,DateTime DateNow,int ProductID,int SellerID)
        {
            clsDataAccessLayer_Order.AddNewOrder(BuyerID, DateNow, ProductID, SellerID);
        }
    }
    public class clsBusiness_Card
    {
        public static bool AddNewProduct(int ProductID,int BuyerID)
        {
             return clsDataAccessLayer_Card.AddNewProduct(ProductID,BuyerID);
        }
        public static DataTable GetAllProduct(int BuyerID)
        {
            return clsDataAccessLayer_Card.GetAllProduct(BuyerID);
        }
        public static bool Delete(int ProductID)
        {
            return clsDataAccessLayer_Card.Delete(ProductID);
        }
    }
    public class clsBusiness_Rating
    {
        public static DataTable GetAllRatings(int ProductID)
        {
            return clsDataAccessLayer_Rating.GetAllRatings(ProductID);
        }
        public static void AddNewRating(int BuyerID,int  ProductID,int Star)
        {
             clsDataAccessLayer_Rating.AddNewRating(BuyerID, ProductID, Star);
        }
    }
}
