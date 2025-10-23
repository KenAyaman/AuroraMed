using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}

static class UserStore
{
    private static readonly Dictionary<string, string> users = new()
    {
        { "admin", ComputeSha256Hash("password123") },
        { "user", ComputeSha256Hash("user123") }
    };

    public static bool ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        if (!users.TryGetValue(username, out var storedHash))
            return false;

        var hash = ComputeSha256Hash(password);
        return string.Equals(hash, storedHash, StringComparison.OrdinalIgnoreCase);
    }

    private static string ComputeSha256Hash(string raw)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        var sb = new StringBuilder();
        foreach (var b in bytes) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
}

public class LoginForm : Form
{
    private TextBox txtUser;
    private TextBox txtPass;
    private Button btnLogin;
    private Label lblMessage;

    public LoginForm()
    {
        Text = "AuroraMed — Login";
        Width = 360;
        Height = 220;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblUser = new Label { Text = "Username:", Left = 20, Top = 20, Width = 80 };
        txtUser = new TextBox { Left = 110, Top = 18, Width = 200 };

        var lblPass = new Label { Text = "Password:", Left = 20, Top = 60, Width = 80 };
        txtPass = new TextBox { Left = 110, Top = 58, Width = 200, UseSystemPasswordChar = true };

        btnLogin = new Button { Text = "Login", Left = 110, Top = 100, Width = 90 };
        btnLogin.Click += BtnLogin_Click;

        lblMessage = new Label { Left = 110, Top = 140, Width = 220, ForeColor = System.Drawing.Color.DarkRed };

        Controls.Add(lblUser);
        Controls.Add(txtUser);
        Controls.Add(lblPass);
        Controls.Add(txtPass);
        Controls.Add(btnLogin);
        Controls.Add(lblMessage);

        AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblMessage.Text = "";
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;

        if (UserStore.ValidateCredentials(username, password))
        {
            var home = new HomeForm(username);
            home.FormClosed += (s, a) => this.Close();
            home.Show();
            this.Hide();
        }
        else
        {
            lblMessage.Text = "Invalid username or password.";
        }
    }
}

public class HomeForm : Form
{
    private Label lblWelcome;
    private Button btnAnalytics;
    private Button btnInventory;
    private Button btnRecords;
    private Button btnLogout;
    private string _username;

    public HomeForm(string username)
    {
        _username = username;
        Text = "AuroraMed — Home";
        Width = 600;
        Height = 380;
        StartPosition = FormStartPosition.CenterScreen;

        lblWelcome = new Label { Left = 20, Top = 20, Width = 540, Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold) };
        lblWelcome.Text = $"Welcome, {_username}!";

        btnAnalytics = new Button { Text = "Analytics", Left = 20, Top = 60, Width = 160, Height = 60 };
        btnInventory = new Button { Text = "Inventory", Left = 200, Top = 60, Width = 160, Height = 60 };
        btnRecords = new Button { Text = "Records", Left = 380, Top = 60, Width = 160, Height = 60 };

        btnAnalytics.Click += (s, e) => MessageBox.Show("Open Analytics  (To Do)", "Analytics");
        btnInventory.Click += (s, e) => MessageBox.Show("Open Inventory  (To Do)", "Inventory");
        btnRecords.Click += (s, e) => MessageBox.Show("Open Records  (To Do)", "Records");

        btnLogout = new Button { Text = "Logout", Left = 480, Top = 280, Width = 80 };
        btnLogout.Click += (s, e) =>
        {
            var login = new LoginForm();
            login.Show();
            this.Close();
        };

        Controls.Add(lblWelcome);
        Controls.Add(btnAnalytics);
        Controls.Add(btnInventory);
        Controls.Add(btnRecords);
        Controls.Add(btnLogout);
    }
}
