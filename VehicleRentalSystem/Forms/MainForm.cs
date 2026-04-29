namespace VehicleRentalSystem;

public class MainForm : Form
{
    private readonly System.Windows.Forms.Timer clockTimer = new();
    private readonly Dictionary<Button, Func<Form>> navigationMap = new();
    private Button? activeButton;
    private Form? activeChildForm;

    public MainForm()
    {
        InvokeDesignerInitializeIfPresent();

        CyberpunkTheme.ApplyFormStyle(this);
        BackColor = CyberpunkTheme.Background;
        ForeColor = CyberpunkTheme.TextPrimary;
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(20);

        ConfigureDesignerControls();
        WireNavigation();
        ConfigureClock();
        SetActiveButton(GetRequiredControl<Button>("btnVehicles"));
        ShowWelcomeState();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        clockTimer.Stop();
        clockTimer.Dispose();
        activeChildForm?.Dispose();
        base.OnFormClosed(e);
    }

    private void InvokeDesignerInitializeIfPresent()
    {
        System.Reflection.MethodInfo? initializeComponent = GetType().GetMethod(
            "InitializeComponent",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        initializeComponent?.Invoke(this, null);
    }

    private void ConfigureDesignerControls()
    {
        Panel pnlTopBar = GetRequiredControl<Panel>("pnlTopBar");
        Panel pnlSidebar = GetRequiredControl<Panel>("pnlSidebar");
        Panel pnlContent = GetRequiredControl<Panel>("pnlContent");
        Panel pnlDivider = GetRequiredControl<Panel>("pnlDivider");
        Panel pnlActiveBorder = GetRequiredControl<Panel>("pnlActiveBorder");
        Label lblTitle = GetRequiredControl<Label>("lblTitle");
        Label lblClock = GetRequiredControl<Label>("lblClock");
        Label lblLogo = GetRequiredControl<Label>("lblLogo");
        Label lblWelcome = GetRequiredControl<Label>("lblWelcome");
        Label lblWelcomeSub = GetRequiredControl<Label>("lblWelcomeSub");

        pnlTopBar.BackColor = CyberpunkTheme.Surface;
        pnlSidebar.BackColor = CyberpunkTheme.Surface;
        pnlContent.BackColor = CyberpunkTheme.Background;
        pnlDivider.BackColor = CyberpunkTheme.BorderColor;
        pnlActiveBorder.BackColor = CyberpunkTheme.ActiveBorder;
        pnlActiveBorder.Visible = false;

        lblTitle.Text = "⚡ VEHICLE RENTAL SYSTEM";
        lblTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        lblTitle.ForeColor = CyberpunkTheme.Primary;
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblClock.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
        lblClock.ForeColor = CyberpunkTheme.TextSecondary;
        lblClock.TextAlign = ContentAlignment.MiddleRight;

        lblLogo.Text = "VRS";
        lblLogo.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
        lblLogo.ForeColor = CyberpunkTheme.Primary;
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;
        lblLogo.Padding = new Padding(0, 16, 0, 0);

        lblWelcome.Text = "Welcome Back 👋";
        lblWelcome.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
        lblWelcome.ForeColor = CyberpunkTheme.Primary;
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter;

        lblWelcomeSub.Text = "Select a module from the sidebar to get started.";
        lblWelcomeSub.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        lblWelcomeSub.ForeColor = CyberpunkTheme.TextSecondary;
        lblWelcomeSub.TextAlign = ContentAlignment.TopCenter;

        CyberpunkTheme.StyleLabel(lblTitle, "title");
        CyberpunkTheme.StyleLabel(lblLogo, "title");
    }

    private void WireNavigation()
    {
        Button btnVehicles = GetRequiredControl<Button>("btnVehicles");
        Button btnCustomers = GetRequiredControl<Button>("btnCustomers");
        Button btnRentals = GetRequiredControl<Button>("btnRentals");
        Button btnEmployees = GetRequiredControl<Button>("btnEmployees");
        Button btnStores = GetRequiredControl<Button>("btnStores");
        Button btnSuppliers = GetRequiredControl<Button>("btnSuppliers");
        Button btnExit = GetRequiredControl<Button>("btnExit");

        navigationMap[btnVehicles] = () => new VehicleForm();
        navigationMap[btnCustomers] = () => new CustomerForm();
        navigationMap[btnRentals] = () => new RentalForm();
        navigationMap[btnEmployees] = () => new EmployeeForm();
        navigationMap[btnStores] = () => new StoreForm();
        navigationMap[btnSuppliers] = () => new SupplierForm();

        foreach (Button button in navigationMap.Keys.Append(btnExit))
        {
            StyleNavigationButton(button, button == btnExit);
            button.Click -= NavButton_Click;
            button.Click += NavButton_Click;
            button.MouseEnter -= NavButton_MouseEnter;
            button.MouseEnter += NavButton_MouseEnter;
            button.MouseLeave -= NavButton_MouseLeave;
            button.MouseLeave += NavButton_MouseLeave;
        }
    }

    private void ConfigureClock()
    {
        UpdateClock();
        clockTimer.Interval = 1000;
        clockTimer.Tick -= ClockTimer_Tick;
        clockTimer.Tick += ClockTimer_Tick;
        clockTimer.Start();
    }

    private void ClockTimer_Tick(object? sender, EventArgs e)
    {
        UpdateClock();
    }

    private void UpdateClock()
    {
        GetRequiredControl<Label>("lblClock").Text = DateTime.Now.ToString("HH:mm:ss  dd MMM yyyy");
    }

    private void NavButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button button || !navigationMap.TryGetValue(button, out Func<Form>? action))
        {
            if (sender is Button exitButton && exitButton.Name == "btnExit")
            {
                Close();
            }

            return;
        }

        SetActiveButton(button);
        ShowModule(action());
    }

    private void NavButton_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        if (button.Name == "btnExit")
        {
            button.ForeColor = CyberpunkTheme.Danger;
            return;
        }

        button.ForeColor = CyberpunkTheme.TextPrimary;
    }

    private void NavButton_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        if (button == activeButton)
        {
            button.ForeColor = CyberpunkTheme.Primary;
            return;
        }

        button.ForeColor = button.Name == "btnExit" ? CyberpunkTheme.TextSecondary : CyberpunkTheme.TextSecondary;
    }

    private void StyleNavigationButton(Button button, bool isExit)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = Color.Transparent;
        button.ForeColor = isExit ? CyberpunkTheme.TextSecondary : CyberpunkTheme.TextSecondary;
        button.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        button.Height = 52;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(20, 0, 0, 0);
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    private void SetActiveButton(Button selectedButton)
    {
        Panel pnlSidebar = GetRequiredControl<Panel>("pnlSidebar");
        Panel pnlActiveBorder = GetRequiredControl<Panel>("pnlActiveBorder");

        foreach (Button button in navigationMap.Keys)
        {
            if (button.Name == "btnExit")
            {
                continue;
            }

            bool isActive = button == selectedButton;
            button.BackColor = isActive ? Color.FromArgb(0x18, 0xA0, 0xC4, 0xFF) : Color.Transparent;
            button.ForeColor = isActive ? CyberpunkTheme.Primary : CyberpunkTheme.TextSecondary;
        }

        activeButton = selectedButton;
        pnlActiveBorder.Parent = pnlSidebar;
        pnlActiveBorder.Visible = true;
        pnlActiveBorder.Width = 3;
        pnlActiveBorder.Height = selectedButton.Height;
        pnlActiveBorder.Left = 0;
        pnlActiveBorder.Top = selectedButton.Top;
        pnlActiveBorder.BringToFront();
    }

    private void ShowModule(Form form)
    {
        Panel pnlContent = GetRequiredControl<Panel>("pnlContent");
        Label lblWelcome = GetRequiredControl<Label>("lblWelcome");
        Label lblWelcomeSub = GetRequiredControl<Label>("lblWelcomeSub");

        activeChildForm?.Close();
        activeChildForm?.Dispose();

        pnlContent.Controls.Clear();
        lblWelcome.Visible = false;
        lblWelcomeSub.Visible = false;

        form.TopLevel = false;
        form.Dock = DockStyle.Fill;
        form.FormBorderStyle = FormBorderStyle.None;
        pnlContent.Controls.Add(form);
        form.Show();

        activeChildForm = form;
    }

    private void ShowWelcomeState()
    {
        Panel pnlContent = GetRequiredControl<Panel>("pnlContent");
        Label lblWelcome = GetRequiredControl<Label>("lblWelcome");
        Label lblWelcomeSub = GetRequiredControl<Label>("lblWelcomeSub");

        activeChildForm?.Close();
        activeChildForm?.Dispose();
        activeChildForm = null;

        pnlContent.Controls.Clear();
        lblWelcome.Visible = true;
        lblWelcomeSub.Visible = true;
        pnlContent.Controls.Add(lblWelcome);
        pnlContent.Controls.Add(lblWelcomeSub);
        lblWelcome.BringToFront();
        lblWelcomeSub.BringToFront();
    }

    private T GetRequiredControl<T>(string controlName) where T : Control
    {
        Control? control = Controls.Find(controlName, true).FirstOrDefault();
        if (control is T typedControl)
        {
            return typedControl;
        }

        throw new InvalidOperationException($"Required control '{controlName}' was not found.");
    }
}