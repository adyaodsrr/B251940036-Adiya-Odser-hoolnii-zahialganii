namespace FoodOrderApp;

public class MainForm : Form
{
    private readonly User currentUser;

    private readonly List<FoodItem> menu = new()
    {
        new FoodItem { Name = "Цуйван",     Category = "Үндсэн хоол", Price = 12000 },
        new FoodItem { Name = "Бууз (5)",   Category = "Үндсэн хоол", Price = 8000 },
        new FoodItem { Name = "Хуушуур",    Category = "Үндсэн хоол", Price = 3500 },
        new FoodItem { Name = "Салат",      Category = "Зууш",        Price = 6000 },
        new FoodItem { Name = "Сүүтэй цай", Category = "Ундаа",       Price = 2000 },
        new FoodItem { Name = "Кофе",       Category = "Ундаа",       Price = 5000 },
    };
    private readonly List<CartItem> cart = new();

    private ComboBox cmbCategory = new();
    private DataGridView dgvMenu = new();
    private NumericUpDown nudQty = new();
    private Button btnAdd = new();
    private Button btnRemove = new();
    private Button btnOrder = new();
    private ListBox lstCart = new();
    private Label lblTotal = new();

    public MainForm(User user)
    {
        currentUser = user;

        Text = $"Хоолны захиалга - {user.Username}";
        ClientSize = new Size(900, 500);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var lblCat = new Label { Text = "Ангилал:", AutoSize = true, Location = new Point(15, 17) };
        cmbCategory.Location = new Point(80, 13);
        cmbCategory.Width = 200;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

        dgvMenu.Location = new Point(15, 50);
        dgvMenu.Size = new Size(430, 380);
        dgvMenu.ReadOnly = true;
        dgvMenu.AllowUserToAddRows = false;
        dgvMenu.AllowUserToDeleteRows = false;
        dgvMenu.RowHeadersVisible = false;
        dgvMenu.MultiSelect = false;
        dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var lblQty = new Label { Text = "Тоо:", AutoSize = true, Location = new Point(15, 449) };
        nudQty.Location = new Point(55, 445);
        nudQty.Width = 60;
        nudQty.Minimum = 1;
        nudQty.Maximum = 50;

        btnAdd.Text = "Сагсанд нэмэх";
        btnAdd.Location = new Point(135, 441);
        btnAdd.Size = new Size(150, 32);
        btnAdd.Click += btnAdd_Click;

        var lblCart = new Label
        {
            Text = "Сагс",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(470, 13)
        };

        lstCart.Location = new Point(470, 50);
        lstCart.Size = new Size(415, 300);

        btnRemove.Text = "Сагснаас хасах";
        btnRemove.Location = new Point(470, 360);
        btnRemove.Size = new Size(150, 30);
        btnRemove.Click += btnRemove_Click;

        lblTotal.Text = "Нийт: 0₮";
        lblTotal.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        lblTotal.AutoSize = true;
        lblTotal.Location = new Point(470, 402);

        btnOrder.Text = "Захиалах";
        btnOrder.Location = new Point(470, 440);
        btnOrder.Size = new Size(415, 38);
        btnOrder.Click += btnOrder_Click;

        Controls.AddRange(new Control[]
        {
            lblCat, cmbCategory, dgvMenu, lblQty, nudQty, btnAdd,
            lblCart, lstCart, btnRemove, lblTotal, btnOrder
        });

        cmbCategory.Items.Add("Бүгд");
        cmbCategory.Items.AddRange(menu.Select(m => m.Category).Distinct().ToArray());
        cmbCategory.SelectedIndex = 0;
    }

    private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        var list = cmbCategory.Text == "Бүгд"
            ? menu.ToList()
            : menu.Where(m => m.Category == cmbCategory.Text).ToList();

        dgvMenu.DataSource = list;

        if (dgvMenu.Columns.Count >= 3)
        {
            dgvMenu.Columns["Name"].HeaderText = "Хоол";
            dgvMenu.Columns["Category"].HeaderText = "Ангилал";
            dgvMenu.Columns["Price"].HeaderText = "Үнэ (₮)";
            dgvMenu.Columns["Price"].DefaultCellStyle.Format = "N0";
        }
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (dgvMenu.CurrentRow == null) return;

        var food = (FoodItem)dgvMenu.CurrentRow.DataBoundItem;
        int qty = (int)nudQty.Value;

        var existing = cart.FirstOrDefault(c => c.Food.Name == food.Name);
        if (existing != null) existing.Qty += qty;
        else cart.Add(new CartItem { Food = food, Qty = qty });

        RefreshCart();
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
        if (lstCart.SelectedIndex < 0) return;
        cart.RemoveAt(lstCart.SelectedIndex);
        RefreshCart();
    }

    private void RefreshCart()
    {
        lstCart.Items.Clear();
        foreach (var c in cart) lstCart.Items.Add(c);
        lblTotal.Text = $"Нийт: {cart.Sum(c => c.Total):N0}₮";
    }

    private void InitializeComponent()
    {

    }

    private void btnOrder_Click(object sender, EventArgs e)
    {
        if (cart.Count == 0)
        {
            MessageBox.Show("Сагс хоосон байна!");
            return;
        }

        string text = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {currentUser.Username}\n"
                    + string.Join("\n", cart.Select(c => "  " + c))
                    + $"\n  НИЙТ: {cart.Sum(c => c.Total):N0}₮\n\n";

        File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "orders.txt"), text);

        MessageBox.Show("Захиалга амжилттай!");
        cart.Clear();
        RefreshCart();
    }
}
