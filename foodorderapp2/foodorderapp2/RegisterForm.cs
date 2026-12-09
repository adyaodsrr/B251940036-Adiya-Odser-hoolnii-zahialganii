namespace FoodOrderApp;

public class RegisterForm : Form
{
    private TextBox txtUser = new();
    private TextBox txtPass = new();
    private TextBox txtPass2 = new();
    private Button btnRegister = new();
    private Button btnBack = new();

    public RegisterForm()
    {
        Text = "Бүртгүүлэх";
        ClientSize = new Size(320, 320);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = "Шинэ хэрэглэгч",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(80, 15)
        };

        var lblUser = new Label { Text = "Нэвтрэх нэр", AutoSize = true, Location = new Point(30, 65) };
        txtUser.Location = new Point(30, 85);
        txtUser.Width = 260;

        var lblPass = new Label { Text = "Нууц үг", AutoSize = true, Location = new Point(30, 120) };
        txtPass.Location = new Point(30, 140);
        txtPass.Width = 260;
        txtPass.UseSystemPasswordChar = true;

        var lblPass2 = new Label { Text = "Нууц үг давтах", AutoSize = true, Location = new Point(30, 175) };
        txtPass2.Location = new Point(30, 195);
        txtPass2.Width = 260;
        txtPass2.UseSystemPasswordChar = true;

        btnRegister.Text = "Бүртгүүлэх";
        btnRegister.Location = new Point(30, 238);
        btnRegister.Size = new Size(260, 34);
        btnRegister.Click += btnRegister_Click;

        btnBack.Text = "Буцах";
        btnBack.Location = new Point(30, 278);
        btnBack.Size = new Size(260, 30);
        btnBack.Click += (s, e) => Close();

        AcceptButton = btnRegister;
        Controls.AddRange(new Control[]
        {
            title, lblUser, txtUser, lblPass, txtPass, lblPass2, txtPass2, btnRegister, btnBack
        });
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        string name = txtUser.Text.Trim();

        if (name.Length < 3)
        {
            MessageBox.Show("Нэр хамгийн багадаа 3 тэмдэгттэй байх ёстой!");
            return;
        }
        if (txtPass.Text.Length < 4)
        {
            MessageBox.Show("Нууц үг хамгийн багадаа 4 тэмдэгттэй байх ёстой!");
            return;
        }
        if (txtPass.Text != txtPass2.Text)
        {
            MessageBox.Show("Нууц үг таарахгүй байна!");
            return;
        }

        var users = UserStore.Load();
        if (users.Any(u => u.Username.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Энэ нэр аль хэдийн бүртгэлтэй байна!");
            return;
        }

        users.Add(new User { Username = name, Password = UserStore.Hash(txtPass.Text) });
        UserStore.Save(users);

        MessageBox.Show("Амжилттай бүртгэгдлээ! Одоо нэвтэрч орно уу.");
        Close();
    }
}
