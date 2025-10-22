using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Cart_T.data;
using Cart_T.model;

namespace Cart_T
{
    public partial class Customercart : Window
    {
        private Context context = new Context();
        private int currentCustomerId;
        private int currentCartId;

        public Customercart(int customerId)
        {
            InitializeComponent();
            currentCustomerId = customerId;
            InitializeCart();
            LoadProducts();
            LoadCartData();
        }

        private void InitializeCart()
        {

            var newCart = new Cart
            {
                ACID = currentCustomerId,
                T_price = 0
            };

            context.Cart.Add(newCart);
            context.SaveChanges();
            currentCartId = newCart.AID;
        }

        private void LoadProducts()
        {
            var products = context.Product.ToList();
            comb.ItemsSource = products;
            comb.DisplayMemberPath = "Pname";
            comb.SelectedValuePath = "PID";
        }

        private void LoadCartData()
        {
            var cartItems = context.Cartitems
                .Where(ci => ci.IAID == currentCartId)
                .Select(ci => new
                {
                    AID = ci.Cart.AID,
                    CID = ci.Cart.ACID,
                    PID = ci.Product.PID,
                    Pname = ci.Product.Pname,
                    Pdescription = ci.Product.Pdescription,
                    Price = ci.Product.Price,
                    Quantity = ci.Qauntity,
                    T_price = ci.Product.Price * ci.Qauntity
                }).ToList();

            data.ItemsSource = cartItems;
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            if (comb.SelectedItem == null || string.IsNullOrWhiteSpace(text1.Text))
            {
                MessageBox.Show("Please select a product and enter quantity");
                return;
            }

            if (!int.TryParse(text1.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity");
                return;
            }

            try
            {
                int productId = (int)comb.SelectedValue;
                var product = context.Product.Find(productId);

                if (product == null)
                {
                    MessageBox.Show("Product not found");
                    return;
                }

                if (quantity > product.InStockQuantity)
                {
                    MessageBox.Show($"Only {product.InStockQuantity} items available in stock");
                    return;
                }

                // التحقق إذا كان المنتج موجود بالفعل في الـ Cart
                var existingItem = context.Cartitems
                    .FirstOrDefault(ci => ci.IAID == currentCartId && ci.IPID == productId);

                if (existingItem != null)
                {
                    // تحديث الكمية إذا كان المنتج موجود
                    existingItem.Qauntity += quantity;
                }
                else
                {
                    // إضافة عنصر جديد
                    var cartItem = new Cartitems
                    {
                        IAID = currentCartId,
                        IPID = productId,
                        Qauntity = quantity
                    };
                    context.Cartitems.Add(cartItem);
                }

                // تحديث إجمالي سعر الـ Cart
                var cart = context.Cart.Find(currentCartId);
                cart.T_price += product.Price * quantity;

                context.SaveChanges();

                // تحديث واجهة المستخدم
                LoadCartData();
                text1.Clear();

                MessageBox.Show("Product added to cart successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void comb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comb.SelectedItem is Product selectedProduct)
            {
                // يمكنك عرض معلومات المنتج إذا أردت
            }
        }

        private void data_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // معالجة اختيار عنصر من الـ DataGrid إذا لزم الأمر
        }

        protected override void OnClosed(EventArgs e)
        {
            context?.Dispose();
            base.OnClosed(e);
        }
    }
}