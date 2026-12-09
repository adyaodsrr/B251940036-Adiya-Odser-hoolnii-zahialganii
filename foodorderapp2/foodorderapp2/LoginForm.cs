namespace FoodOrderApp;

public class LoginForm : Form
{
    private TextBox txtUser = new();
    private TextBox txtPass = new();
    private Button btnLogin = new();
    private LinkLabel linkRegister = new();

    public LoginForm()
    {
        Text = "Нэвтрэх";
        ClientSize = new Size(320, 250);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label
        {
            Text = "Хоолны захиалга",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(75, 15)
        };
        var lblUser = new Label { Text = "Нэвтрэх нэр", AutoSize = true, Location = new Point(30, 65) };
        txtUser.Location = new Point(30, 85);
        txtUser.Width = 260;

        var lblPass = new Label { Text = "Нууц үг", AutoSize = true, Location = new Point(30, 120) };
        txtPass.Location = new Point(30, 140);
        txtPass.Width = 260;
        txtPass.UseSystemPasswordChar = true;

        btnLogin.Text = "Нэвтрэх";
        btnLogin.Location = new Point(30, 180);
        btnLogin.Size = new Size(260, 34);
        btnLogin.Click += btnLogin_Click;

        linkRegister.Text = "Бүртгэлгүй юу? Бүртгүүлэх";
        linkRegister.AutoSize = true;
        linkRegister.Location = new Point(30, 222);
        linkRegister.LinkClicked += linkRegister_LinkClicked;

        AcceptButton = btnLogin;
        Controls.AddRange(new Control[] { title, lblUser, txtUser, lblPass, txtPass, btnLogin, linkRegister });
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        var users = UserStore.Load();
        string hash = UserStore.Hash(txtPass.Text);

        var user = users.FirstOrDefault(u =>
            u.Username == txtUser.Text.Trim() && u.Password == hash);

        if (user == null)
        {
            MessageBox.Show("Нэр эсвэл нууц үг буруу байна!");
            return;
        }

        var main = new MainForm(user);
        main.FormClosed += (s, a) => Close();
        Hide();
        main.Show();
    }

    private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var reg = new RegisterForm();
        reg.ShowDialog();
    }
}
