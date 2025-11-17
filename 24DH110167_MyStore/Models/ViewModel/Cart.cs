using PagedList;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Web;

namespace _24DH110167_MyStore.Models.ViewModel
{
    public class Cart
    {
        private List<CartItem> items = new List<CartItem>();

        public IEnumerable<CartItem> Items => items;

        //danh sách các sản phẩm trong giỏ hàng đã được nhóm theo Category
        public List<IGrouping<string, CartItem>> GroupedItems => items.GroupBy(i => i.Category).ToList();

        //các thuộc tính hỗ trợ phân trang
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 5; //Mặc định số sản phẩm trên mỗi trang là 5

        //Danh sách các sản phẩm cùng danh mục với các sản phẩm trong giỏ hàng
        public PagedList.IPagedList<Product> SimilarProducts { get; set; }


        //Thêm sản phẩm vào giỏ 
        public void AddItem(int productId, string productImage, string productName, decimal unitPrice, int quantity, string category)
        {
            var existringItem = items.FirstOrDefault(i => i.ProductID == productId);
            if (existringItem == null)
            {
                items.Add(new CartItem { ProductID = productId, ProductImage = productImage, ProductName = productName, Quantity = quantity, UnitPrice = unitPrice });
            }
            else
            {
                existringItem.Quantity += quantity;

            }
        }


        // 3. Xóa sản phẩm khỏi giỏ
        public void RemoveItem(int productId)
        {
            items.RemoveAll(i => i.ProductID == productId);
        }

        //Tính tổng giá trị giỏ hàng
        public decimal TotalValue()
        {
            return items.Sum(i => i.TotalPrice);
        }

        // 4. Làm trống giỏ hàng
        public void Clear()
        {
            items.Clear();
        }
        public void UpdateQuantity(int productId, int quantity)
        {
            var item = Items.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                item.Quantity = quantity;
            }
        }
    }
}