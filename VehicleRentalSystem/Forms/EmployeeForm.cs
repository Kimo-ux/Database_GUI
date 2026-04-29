using System.Data;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystem;

public sealed class EmployeeForm : Form
{
    private DataGridView employeeGridView = null!;
    private DataGridView rentsOutGridView = null!;
    private ComboBox searchModeComboBox = null!;
    private TextBox searchTextBox = null!;
    private TextBox employeeIdTextBox = null!;
    private TextBox positionTextBox = null!;
    private TextBox nameTextBox = null!;
    private DateTimePicker birthDatePicker = null!;
    private ComboBox genderComboBox = null!;
    private TextBox salaryTextBox = null!;
    private ComboBox workingStoreComboBox = null!;
    private TextBox houseNumberTextBox = null!;
    private TextBox streetTextBox = null!;
    private TextBox districtTextBox = null!;
    private TextBox cityTextBox = null!;
    private ComboBox vehicleComboBox = null!;
    private Button addEmployeeButton = null!;
    private Button updateEmployeeButton = null!;
    private Button deleteEmployeeButton = null!;
    private Button clearFieldsButton = null!;
    private Button searchButton = null!;
    private Button addRentOutButton = null!;
    private Button deleteRentOutButton = null!;

    private readonly BindingSource employeeBindingSource = new();
    private readonly BindingSource storeBindingSource = new();
    private readonly BindingSource vehicleBindingSource = new();
    private readonly BindingSource rentOutBindingSource = new();

    public EmployeeForm()
    {
        Text = "EmployeeForm";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1360, 950);
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(20);

        CyberpunkTheme.ApplyFormStyle(this);
        BackColor = CyberpunkTheme.Background;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(16),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Employee Management",
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(BuildSearchPanel(), 0, 1);
        layout.Controls.Add(BuildEmployeeGridPanel(), 0, 2);
        layout.Controls.Add(BuildEmployeeInputPanel(), 0, 3);
        layout.Controls.Add(BuildRentOutPanel(), 0, 4);

        Controls.Add(layout);

        Load += EmployeeForm_Load;
        searchButton.Click += SearchButton_Click;
        employeeGridView.SelectionChanged += EmployeeGridView_SelectionChanged;
        employeeGridView.CellClick += EmployeeGridView_CellClick;
        addEmployeeButton.Click += AddEmployeeButton_Click;
        updateEmployeeButton.Click += UpdateEmployeeButton_Click;
        deleteEmployeeButton.Click += DeleteEmployeeButton_Click;
        clearFieldsButton.Click += ClearFieldsButton_Click;
        addRentOutButton.Click += AddRentOutButton_Click;
        deleteRentOutButton.Click += DeleteRentOutButton_Click;

        CyberpunkTheme.ApplyModuleFormTheme(this, searchTextBox, employeeGridView);
        searchTextBox.BorderStyle = BorderStyle.None;
        searchTextBox.BackColor = CyberpunkTheme.Surface;
        birthDatePicker.BackColor = CyberpunkTheme.Surface;
        birthDatePicker.ForeColor = CyberpunkTheme.TextPrimary;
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

    private static ComboBox CreateComboBox(IEnumerable<string>? items = null)
    {
        var comboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true,
        };

        if (items is not null)
        {
            foreach (var item in items)
            {
                comboBox.Items.Add(item);
            }
        }

        return comboBox;
    }

    private static DateTimePicker CreateDatePicker()
    {
        return new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Width = 160,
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

    private Control BuildSearchPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
        };

        searchModeComboBox = CreateComboBox(new[] { "Name", "EmployeeId" });
        searchModeComboBox.Width = 130;
        searchModeComboBox.SelectedIndex = 0;

        searchTextBox = CreateTextBox();
        searchTextBox.PlaceholderText = "Search employees";
        searchTextBox.Dock = DockStyle.Fill;

        searchButton = CreateActionButton("Search");
        searchButton.Dock = DockStyle.Right;
        searchButton.Width = 120;

        var label = new Label
        {
            Dock = DockStyle.Left,
            Width = 120,
            Text = "Search By",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(51, 65, 85),
        };

        var comboWrapper = new Panel { Dock = DockStyle.Left, Width = 150, Padding = new Padding(0, 0, 8, 0) };
        comboWrapper.Controls.Add(searchModeComboBox);
        searchModeComboBox.Dock = DockStyle.Fill;

        panel.Controls.Add(searchTextBox);
        panel.Controls.Add(searchButton);
        panel.Controls.Add(comboWrapper);
        panel.Controls.Add(label);
        return panel;
    }

    private Control BuildEmployeeGridPanel()
    {
        employeeGridView = CreateGridView();

        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0, 8, 0, 0),
        };
        panel.Controls.Add(employeeGridView);
        return panel;
    }

    private Control BuildEmployeeInputPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Employee Details",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 4,
        };

        for (var i = 0; i < 6; i++)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));
        }

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));

        employeeIdTextBox = CreateTextBox(readOnly: true);
        positionTextBox = CreateTextBox();
        nameTextBox = CreateTextBox();
        birthDatePicker = CreateDatePicker();
        genderComboBox = CreateComboBox(new[] { "Male", "Female", "Other" });
        salaryTextBox = CreateTextBox();
        workingStoreComboBox = CreateComboBox();
        houseNumberTextBox = CreateTextBox();
        streetTextBox = CreateTextBox();
        districtTextBox = CreateTextBox();
        cityTextBox = CreateTextBox();

        layout.Controls.Add(BuildLabeledControl("EmployeeId", employeeIdTextBox), 0, 0);
        layout.Controls.Add(BuildLabeledControl("Position", positionTextBox), 1, 0);
        layout.Controls.Add(BuildLabeledControl("Name", nameTextBox), 2, 0);
        layout.Controls.Add(BuildLabeledControl("Birth_date", birthDatePicker), 3, 0);
        layout.Controls.Add(BuildLabeledControl("Gender", genderComboBox), 4, 0);
        layout.Controls.Add(BuildLabeledControl("Salary", salaryTextBox), 5, 0);

        layout.Controls.Add(BuildLabeledControl("Working_StoreId", workingStoreComboBox), 0, 1);
        layout.Controls.Add(BuildLabeledControl("House_number", houseNumberTextBox), 1, 1);
        layout.Controls.Add(BuildLabeledControl("Street", streetTextBox), 2, 1);
        layout.Controls.Add(BuildLabeledControl("District", districtTextBox), 3, 1);
        layout.Controls.Add(BuildLabeledControl("City", cityTextBox), 4, 1);

        addEmployeeButton = CreateActionButton("Add Employee");
        updateEmployeeButton = CreateActionButton("Update Employee");
        deleteEmployeeButton = CreateActionButton("Delete Employee");
        clearFieldsButton = CreateActionButton("Clear Fields");

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0),
        };
        buttons.Controls.Add(addEmployeeButton);
        buttons.Controls.Add(updateEmployeeButton);
        buttons.Controls.Add(deleteEmployeeButton);
        buttons.Controls.Add(clearFieldsButton);

        layout.SetColumnSpan(buttons, 6);
        layout.Controls.Add(buttons, 0, 3);

        groupBox.Controls.Add(layout);
        return groupBox;
    }

    private Control BuildRentOutPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "RENTS_OUT",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

        rentsOutGridView = CreateGridView();
        rentsOutGridView.SelectionChanged += RentsOutGridView_SelectionChanged;

        var gridPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 0, 8, 0) };
        gridPanel.Controls.Add(rentsOutGridView);

        var controlsPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8, 0, 0, 0) };
        controlsPanel.Controls.Add(BuildRentOutControls());

        layout.Controls.Add(gridPanel, 0, 0);
        layout.Controls.Add(controlsPanel, 1, 0);

        groupBox.Controls.Add(layout);
        return groupBox;
    }

    private Control BuildRentOutControls()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));

        vehicleComboBox = CreateComboBox();
        addRentOutButton = CreateActionButton("Add");
        deleteRentOutButton = CreateActionButton("Delete");

        layout.Controls.Add(BuildLabeledControl("VehicleId", vehicleComboBox), 0, 0);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0),
        };
        buttons.Controls.Add(addRentOutButton);
        buttons.Controls.Add(deleteRentOutButton);

        layout.Controls.Add(buttons, 0, 1);
        return layout;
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

    private async void EmployeeForm_Load(object? sender, EventArgs e)
    {
        await LoadStoresAsync();
        await LoadVehiclesAsync();
        await LoadEmployeesAsync();
        ClearFields();
    }

    private async Task LoadStoresAsync()
    {
        const string query = @"
            SELECT StoreId, Branch_Name, CAST(StoreId AS NVARCHAR(50)) + ' - ' + Branch_Name AS DisplayText
            FROM STORE
            ORDER BY Branch_Name;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        storeBindingSource.DataSource = table;
        workingStoreComboBox.DataSource = storeBindingSource;
        workingStoreComboBox.DisplayMember = "DisplayText";
        workingStoreComboBox.ValueMember = "StoreId";
    }

    private async Task LoadVehiclesAsync()
    {
        const string query = @"
            SELECT VehicleId, CAST(VehicleId AS NVARCHAR(50)) + ' - ' + COALESCE(LicensePlate, '') AS DisplayText
            FROM VEHICLE
            ORDER BY VehicleId;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        vehicleBindingSource.DataSource = table;
        vehicleComboBox.DataSource = vehicleBindingSource;
        vehicleComboBox.DisplayMember = "DisplayText";
        vehicleComboBox.ValueMember = "VehicleId";
    }

    private async Task LoadEmployeesAsync(string? searchTerm = null, bool searchById = false)
    {
        var table = new DataTable();

        var query = @"
            SELECT
                e.EmployeeId,
                e.Position,
                e.Name,
                e.Birth_date,
                e.Gender,
                e.Salary,
                e.Working_StoreId,
                s.Branch_Name AS StoreName,
                e.House_number,
                e.Street,
                e.District,
                e.City
            FROM EMPLOYEE e
            LEFT JOIN STORE s ON s.StoreId = e.Working_StoreId";

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query += searchById
                ? @" WHERE CAST(e.EmployeeId AS NVARCHAR(50)) LIKE @Search"
                : @" WHERE e.Name LIKE @Search";
        }

        query += " ORDER BY e.EmployeeId DESC;";

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = $"%{searchTerm.Trim()}%";
        }

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        employeeBindingSource.DataSource = table;
        employeeGridView.DataSource = employeeBindingSource;
    }

    private async Task LoadRentOutAsync(int employeeId)
    {
        const string query = @"
            SELECT r.EmployeeId, r.VehicleId, v.LicensePlate
            FROM RENTS_OUT r
            LEFT JOIN VEHICLE v ON v.VehicleId = r.VehicleId
            WHERE r.EmployeeId = @EmployeeId
            ORDER BY r.VehicleId;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        rentOutBindingSource.DataSource = table;
        rentsOutGridView.DataSource = rentOutBindingSource;
    }

    private async void SearchButton_Click(object? sender, EventArgs e)
    {
        await LoadEmployeesAsync(searchTextBox.Text, searchById: searchModeComboBox.SelectedItem?.ToString() == "EmployeeId");
        ClearFields();
    }

    private void EmployeeGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        PopulateFieldsFromSelectedRow();
    }

    private async void EmployeeGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (employeeGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        PopulateFields(rowView.Row);
        if (int.TryParse(employeeIdTextBox.Text, out var employeeId))
        {
            await LoadRentOutAsync(employeeId);
        }
    }

    private void RentsOutGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (rentsOutGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        if (rowView["VehicleId"] != DBNull.Value)
        {
            vehicleComboBox.SelectedValue = rowView["VehicleId"];
        }
    }

    private void PopulateFieldsFromSelectedRow()
    {
        if (employeeGridView.CurrentRow?.DataBoundItem is DataRowView rowView)
        {
            PopulateFields(rowView.Row);
        }
    }

    private void PopulateFields(DataRow row)
    {
        employeeIdTextBox.Text = row["EmployeeId"]?.ToString();
        positionTextBox.Text = row["Position"]?.ToString();
        nameTextBox.Text = row["Name"]?.ToString();

        if (row["Birth_date"] != DBNull.Value)
        {
            birthDatePicker.Value = Convert.ToDateTime(row["Birth_date"]);
        }

        var gender = row["Gender"]?.ToString();
        if (!string.IsNullOrWhiteSpace(gender))
        {
            genderComboBox.SelectedItem = gender;
        }

        salaryTextBox.Text = row["Salary"]?.ToString();

        if (row["Working_StoreId"] != DBNull.Value)
        {
            workingStoreComboBox.SelectedValue = row["Working_StoreId"];
        }

        houseNumberTextBox.Text = row["House_number"]?.ToString();
        streetTextBox.Text = row["Street"]?.ToString();
        districtTextBox.Text = row["District"]?.ToString();
        cityTextBox.Text = row["City"]?.ToString();

        employeeIdTextBox.ReadOnly = true;
    }

    private async void AddEmployeeButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildEmployeeValues(out var employee, requireEmployeeId: false))
        {
            return;
        }

        const string insertEmployeeSql = @"
            INSERT INTO EMPLOYEE
            (Position, Name, Birth_date, Gender, Salary, Working_StoreId, House_number, Street, District, City)
            VALUES
            (@Position, @Name, @Birth_date, @Gender, @Salary, @Working_StoreId, @House_number, @Street, @District, @City);

            SELECT CAST(SCOPE_IDENTITY() AS int);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                int employeeId;

                await using (var command = new SqlCommand(insertEmployeeSql, connection, (SqlTransaction)transaction))
                {
                    AddEmployeeParameters(command, employee, includeEmployeeId: false);
                    employeeId = Convert.ToInt32(await command.ExecuteScalarAsync());
                }

                if (await HasEmployeeRentOutsAsync(connection, (SqlTransaction)transaction, employeeId))
                {
                    await transaction.CommitAsync();
                }
                else
                {
                    await transaction.CommitAsync();
                }

                await LoadEmployeesAsync(searchTextBox.Text, searchById: searchModeComboBox.SelectedItem?.ToString() == "EmployeeId");
                await LoadVehiclesAsync();
                ClearFields();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Employee Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateEmployeeButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildEmployeeValues(out var employee, requireEmployeeId: true))
        {
            return;
        }

        const string updateEmployeeSql = @"
            UPDATE EMPLOYEE
            SET Position = @Position,
                Name = @Name,
                Birth_date = @Birth_date,
                Gender = @Gender,
                Salary = @Salary,
                Working_StoreId = @Working_StoreId,
                House_number = @House_number,
                Street = @Street,
                District = @District,
                City = @City
            WHERE EmployeeId = @EmployeeId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(updateEmployeeSql, connection);
            AddEmployeeParameters(command, employee, includeEmployeeId: true);
            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No employee record was updated.");
            }

            await LoadEmployeesAsync(searchTextBox.Text, searchById: searchModeComboBox.SelectedItem?.ToString() == "EmployeeId");
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Update Employee Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteEmployeeButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(employeeIdTextBox.Text, out var employeeId))
        {
            MessageBox.Show(this, "Select an employee first.", "Delete Employee", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(this, "Delete the selected employee and related RENTS_OUT entries?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        const string deleteRentOutSql = "DELETE FROM RENTS_OUT WHERE EmployeeId = @EmployeeId;";
        const string deleteEmployeeSql = "DELETE FROM EMPLOYEE WHERE EmployeeId = @EmployeeId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await using (var rentOutCommand = new SqlCommand(deleteRentOutSql, connection, (SqlTransaction)transaction))
                {
                    rentOutCommand.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                    await rentOutCommand.ExecuteNonQueryAsync();
                }

                await using (var employeeCommand = new SqlCommand(deleteEmployeeSql, connection, (SqlTransaction)transaction))
                {
                    employeeCommand.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                    var affectedRows = await employeeCommand.ExecuteNonQueryAsync();
                    if (affectedRows == 0)
                    {
                        throw new InvalidOperationException("No employee record was deleted.");
                    }
                }

                await transaction.CommitAsync();
                await LoadEmployeesAsync(searchTextBox.Text, searchById: searchModeComboBox.SelectedItem?.ToString() == "EmployeeId");
                await LoadVehiclesAsync();
                ClearFields();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Employee Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFieldsButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
        employeeGridView.ClearSelection();
        rentsOutGridView.DataSource = null;
    }

    private async void AddRentOutButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(employeeIdTextBox.Text, out var employeeId))
        {
            MessageBox.Show(this, "Select an employee first.", "RENTS_OUT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (vehicleComboBox.SelectedValue is null)
        {
            MessageBox.Show(this, "Select a vehicle.", "RENTS_OUT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var vehicleId = Convert.ToInt32(vehicleComboBox.SelectedValue);

        const string insertSql = @"
            INSERT INTO RENTS_OUT (EmployeeId, VehicleId)
            VALUES (@EmployeeId, @VehicleId);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(insertSql, connection);
            command.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadRentOutAsync(employeeId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add RENTS_OUT Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteRentOutButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(employeeIdTextBox.Text, out var employeeId) || vehicleComboBox.SelectedValue is null)
        {
            MessageBox.Show(this, "Select an employee and vehicle first.", "RENTS_OUT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var vehicleId = Convert.ToInt32(vehicleComboBox.SelectedValue);

        const string deleteSql = @"
            DELETE FROM RENTS_OUT
            WHERE EmployeeId = @EmployeeId AND VehicleId = @VehicleId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(deleteSql, connection);
            command.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadRentOutAsync(employeeId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete RENTS_OUT Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFields()
    {
        employeeIdTextBox.Clear();
        positionTextBox.Clear();
        nameTextBox.Clear();
        birthDatePicker.Value = DateTime.Today;
        genderComboBox.SelectedIndex = -1;
        salaryTextBox.Clear();
        workingStoreComboBox.SelectedIndex = -1;
        houseNumberTextBox.Clear();
        streetTextBox.Clear();
        districtTextBox.Clear();
        cityTextBox.Clear();
        vehicleComboBox.SelectedIndex = -1;
        employeeIdTextBox.ReadOnly = true;
    }

    private bool TryBuildEmployeeValues(out EmployeeValues employee, bool requireEmployeeId)
    {
        employee = default;

        if (string.IsNullOrWhiteSpace(positionTextBox.Text) ||
            string.IsNullOrWhiteSpace(nameTextBox.Text) ||
            genderComboBox.SelectedItem is null ||
            string.IsNullOrWhiteSpace(salaryTextBox.Text) ||
            workingStoreComboBox.SelectedValue is null)
        {
            MessageBox.Show(this, "Fill in all required employee fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (!decimal.TryParse(salaryTextBox.Text, out var salary))
        {
            MessageBox.Show(this, "Salary must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        int? employeeId = null;
        if (requireEmployeeId)
        {
            if (!int.TryParse(employeeIdTextBox.Text, out var parsedEmployeeId))
            {
                MessageBox.Show(this, "Select an employee first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            employeeId = parsedEmployeeId;
        }

        employee = new EmployeeValues
        {
            EmployeeId = employeeId,
            Position = positionTextBox.Text.Trim(),
            Name = nameTextBox.Text.Trim(),
            BirthDate = birthDatePicker.Value.Date,
            Gender = genderComboBox.SelectedItem.ToString()!,
            Salary = salary,
            WorkingStoreId = Convert.ToInt32(workingStoreComboBox.SelectedValue),
            HouseNumber = houseNumberTextBox.Text.Trim(),
            Street = streetTextBox.Text.Trim(),
            District = districtTextBox.Text.Trim(),
            City = cityTextBox.Text.Trim(),
        };

        return true;
    }

    private static void AddEmployeeParameters(SqlCommand command, EmployeeValues employee, bool includeEmployeeId)
    {
        if (includeEmployeeId)
        {
            command.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employee.EmployeeId!.Value;
        }

        command.Parameters.Add("@Position", SqlDbType.NVarChar, 100).Value = employee.Position;
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = employee.Name;
        command.Parameters.Add("@Birth_date", SqlDbType.Date).Value = employee.BirthDate;
        command.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value = employee.Gender;
        command.Parameters.Add("@Salary", SqlDbType.Decimal).Value = employee.Salary;
        command.Parameters["@Salary"].Precision = 18;
        command.Parameters["@Salary"].Scale = 2;
        command.Parameters.Add("@Working_StoreId", SqlDbType.Int).Value = employee.WorkingStoreId;
        command.Parameters.Add("@House_number", SqlDbType.NVarChar, 50).Value = employee.HouseNumber;
        command.Parameters.Add("@Street", SqlDbType.NVarChar, 150).Value = employee.Street;
        command.Parameters.Add("@District", SqlDbType.NVarChar, 150).Value = employee.District;
        command.Parameters.Add("@City", SqlDbType.NVarChar, 150).Value = employee.City;
    }

    private static async Task<bool> HasEmployeeRentOutsAsync(SqlConnection connection, SqlTransaction transaction, int employeeId)
    {
        const string query = "SELECT 1 FROM RENTS_OUT WHERE EmployeeId = @EmployeeId;";

        await using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
        var result = await command.ExecuteScalarAsync();
        return result is not null;
    }

    private readonly record struct EmployeeValues
    {
        public int? EmployeeId { get; init; }
        public string Position { get; init; }
        public string Name { get; init; }
        public DateTime BirthDate { get; init; }
        public string Gender { get; init; }
        public decimal Salary { get; init; }
        public int WorkingStoreId { get; init; }
        public string HouseNumber { get; init; }
        public string Street { get; init; }
        public string District { get; init; }
        public string City { get; init; }
    }
}