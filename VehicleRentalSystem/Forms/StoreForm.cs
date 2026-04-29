using System.Data;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystem;

public sealed class StoreForm : Form
{
    private DataGridView storeGridView = null!;
    private ComboBox managerComboBox = null!;
    private TextBox storeIdTextBox = null!;
    private TextBox locationTextBox = null!;
    private TextBox branchNameTextBox = null!;
    private Button addButton = null!;
    private Button updateButton = null!;
    private Button deleteButton = null!;
    private Button clearButton = null!;

    private readonly BindingSource storeBindingSource = new();
    private readonly BindingSource employeeBindingSource = new();

    public StoreForm()
    {
        Text = "StoreForm";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1200, 820);
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(20);

        CyberpunkTheme.ApplyFormStyle(this);
        BackColor = CyberpunkTheme.Background;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(16),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Store Management",
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(BuildGridPanel(), 0, 1);
        layout.Controls.Add(BuildInputPanel(), 0, 2);

        Controls.Add(layout);

        Load += StoreForm_Load;
        addButton.Click += AddButton_Click;
        updateButton.Click += UpdateButton_Click;
        deleteButton.Click += DeleteButton_Click;
        clearButton.Click += ClearButton_Click;
        storeGridView.SelectionChanged += StoreGridView_SelectionChanged;
        storeGridView.CellClick += StoreGridView_CellClick;

        CyberpunkTheme.ApplyModuleFormTheme(this);
    }

    private static DataGridView CreateGridView()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
        };
    }

    private static TextBox CreateTextBox(bool readOnly = false)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = readOnly,
            BackColor = readOnly ? Color.FromArgb(241, 245, 249) : Color.White,
        };
    }

    private static ComboBox CreateComboBox()
    {
        return new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true,
        };
    }

    private static Button CreateActionButton(string text)
    {
        var button = new Button
        {
            AutoSize = true,
            Text = text,
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(0, 0, 8, 0),
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private Control BuildGridPanel()
    {
        storeGridView = CreateGridView();

        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0, 8, 0, 0),
        };
        panel.Controls.Add(storeGridView);
        return panel;
    }

    private Control BuildInputPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Store Details",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 3,
        };

        for (var i = 0; i < 5; i++)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        }

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));

        storeIdTextBox = CreateTextBox(readOnly: true);
        locationTextBox = CreateTextBox();
        branchNameTextBox = CreateTextBox();
        managerComboBox = CreateComboBox();

        layout.Controls.Add(BuildLabeledControl("StoreId", storeIdTextBox), 0, 0);
        layout.Controls.Add(BuildLabeledControl("Location", locationTextBox), 1, 0);
        layout.Controls.Add(BuildLabeledControl("Branch_Name", branchNameTextBox), 2, 0);
        layout.Controls.Add(BuildLabeledControl("ManagerId", managerComboBox), 3, 0);

        addButton = CreateActionButton("Add Store");
        updateButton = CreateActionButton("Update Store");
        deleteButton = CreateActionButton("Delete Store");
        clearButton = CreateActionButton("Clear Fields");

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0),
        };
        buttons.Controls.Add(addButton);
        buttons.Controls.Add(updateButton);
        buttons.Controls.Add(deleteButton);
        buttons.Controls.Add(clearButton);

        layout.SetColumnSpan(buttons, 5);
        layout.Controls.Add(buttons, 0, 2);

        groupBox.Controls.Add(layout);
        return groupBox;
    }

    private static Panel BuildLabeledControl(string labelText, Control control)
    {
        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4) };
        var label = new Label
        {
            Dock = DockStyle.Top,
            Height = 20,
            Text = labelText,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(51, 65, 85),
        };

        control.Dock = DockStyle.Fill;
        container.Controls.Add(control);
        container.Controls.Add(label);
        return container;
    }

    private async void StoreForm_Load(object? sender, EventArgs e)
    {
        await LoadManagersAsync();
        await LoadStoresAsync();
        ClearFields();
    }

    private async Task LoadManagersAsync()
    {
        const string query = @"
            SELECT EmployeeId, Name, CAST(EmployeeId AS NVARCHAR(50)) + ' - ' + Name AS DisplayText
            FROM EMPLOYEE
            ORDER BY Name;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        employeeBindingSource.DataSource = table;
        managerComboBox.DataSource = employeeBindingSource;
        managerComboBox.DisplayMember = "DisplayText";
        managerComboBox.ValueMember = "EmployeeId";
    }

    private async Task LoadStoresAsync()
    {
        const string query = @"
            SELECT
                s.StoreId,
                s.Location,
                s.Branch_Name,
                s.ManagerId,
                e.Name AS ManagerName
            FROM STORE s
            LEFT JOIN EMPLOYEE e ON e.EmployeeId = s.ManagerId
            ORDER BY s.StoreId DESC;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        storeBindingSource.DataSource = table;
        storeGridView.DataSource = storeBindingSource;
    }

    private void StoreGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        PopulateFieldsFromSelectedRow();
    }

    private void StoreGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (storeGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        PopulateFields(rowView.Row);
    }

    private void PopulateFieldsFromSelectedRow()
    {
        if (storeGridView.CurrentRow?.DataBoundItem is DataRowView rowView)
        {
            PopulateFields(rowView.Row);
        }
    }

    private void PopulateFields(DataRow row)
    {
        storeIdTextBox.Text = row["StoreId"]?.ToString();
        locationTextBox.Text = row["Location"]?.ToString();
        branchNameTextBox.Text = row["Branch_Name"]?.ToString();

        if (row["ManagerId"] != DBNull.Value)
        {
            managerComboBox.SelectedValue = row["ManagerId"];
        }

        storeIdTextBox.ReadOnly = true;
    }

    private async void AddButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildStoreValues(out var store, requireStoreId: false))
        {
            return;
        }

        const string query = @"
            INSERT INTO STORE (Location, Branch_Name, ManagerId)
            VALUES (@Location, @Branch_Name, @ManagerId);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(query, connection);
            AddStoreParameters(command, store, includeStoreId: false);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadStoresAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Store Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildStoreValues(out var store, requireStoreId: true))
        {
            return;
        }

        const string query = @"
            UPDATE STORE
            SET Location = @Location,
                Branch_Name = @Branch_Name,
                ManagerId = @ManagerId
            WHERE StoreId = @StoreId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(query, connection);
            AddStoreParameters(command, store, includeStoreId: true);
            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No store record was updated.");
            }

            await LoadStoresAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Update Store Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(storeIdTextBox.Text, out var storeId))
        {
            MessageBox.Show(this, "Select a store first.", "Delete Store", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(this, "Delete the selected store?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        const string query = "DELETE FROM STORE WHERE StoreId = @StoreId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@StoreId", SqlDbType.Int).Value = storeId;
            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No store record was deleted.");
            }

            await LoadStoresAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Store Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
        storeGridView.ClearSelection();
    }

    private void ClearFields()
    {
        storeIdTextBox.Clear();
        locationTextBox.Clear();
        branchNameTextBox.Clear();
        managerComboBox.SelectedIndex = -1;
        storeIdTextBox.ReadOnly = true;
    }

    private bool TryBuildStoreValues(out StoreValues store, bool requireStoreId)
    {
        store = default;

        if (string.IsNullOrWhiteSpace(locationTextBox.Text) ||
            string.IsNullOrWhiteSpace(branchNameTextBox.Text) ||
            managerComboBox.SelectedValue is null)
        {
            MessageBox.Show(this, "Fill in Location, Branch_Name, and ManagerId.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        int? storeId = null;
        if (requireStoreId)
        {
            if (!int.TryParse(storeIdTextBox.Text, out var parsedStoreId))
            {
                MessageBox.Show(this, "Select a store first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            storeId = parsedStoreId;
        }

        store = new StoreValues
        {
            StoreId = storeId,
            Location = locationTextBox.Text.Trim(),
            BranchName = branchNameTextBox.Text.Trim(),
            ManagerId = Convert.ToInt32(managerComboBox.SelectedValue),
        };

        return true;
    }

    private static void AddStoreParameters(SqlCommand command, StoreValues store, bool includeStoreId)
    {
        if (includeStoreId)
        {
            command.Parameters.Add("@StoreId", SqlDbType.Int).Value = store.StoreId!.Value;
        }

        command.Parameters.Add("@Location", SqlDbType.NVarChar, 150).Value = store.Location;
        command.Parameters.Add("@Branch_Name", SqlDbType.NVarChar, 150).Value = store.BranchName;
        command.Parameters.Add("@ManagerId", SqlDbType.Int).Value = store.ManagerId;
    }

    private readonly record struct StoreValues
    {
        public int? StoreId { get; init; }
        public string Location { get; init; }
        public string BranchName { get; init; }
        public int ManagerId { get; init; }
    }
}