using System.Data;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystem;

public sealed class CustomerForm : Form
{
    private readonly DataGridView customerGridView = CreateGridView();
    private readonly TextBox searchTextBox = CreateTextBox();
    private readonly TextBox ssnTextBox = CreateTextBox();
    private readonly TextBox phoneNumberTextBox = CreateTextBox();
    private readonly TextBox nameTextBox = CreateTextBox();
    private readonly DateTimePicker birthDatePicker = new();
    private readonly TextBox emailTextBox = CreateTextBox();
    private readonly TextBox driversLicenceTextBox = CreateTextBox();
    private readonly TextBox houseNumberTextBox = CreateTextBox();
    private readonly TextBox streetTextBox = CreateTextBox();
    private readonly TextBox districtTextBox = CreateTextBox();
    private readonly TextBox cityTextBox = CreateTextBox();
    private readonly Button addButton = CreateActionButton("Add Customer");
    private readonly Button updateButton = CreateActionButton("Update Customer");
    private readonly Button deleteButton = CreateActionButton("Delete Customer");
    private readonly Button clearButton = CreateActionButton("Clear Fields");
    private readonly Button searchButton = CreateActionButton("Search");

    private bool hasSelectedCustomer;

    public CustomerForm()
    {
        Text = "CustomerForm";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1280, 900);
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(20);

        CyberpunkTheme.ApplyFormStyle(this);
        BackColor = CyberpunkTheme.Background;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(16),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Customer Management",
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var searchPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
        };

        var searchLabel = new Label
        {
            Dock = DockStyle.Left,
            Width = 120,
            Text = "Search Name/SSN",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(51, 65, 85),
        };

        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.PlaceholderText = "Type a customer name or SSN";

        searchButton.Dock = DockStyle.Right;
        searchButton.Width = 120;
        searchButton.Margin = new Padding(8, 0, 0, 0);
        searchButton.Click += SearchButton_Click;

        searchPanel.Controls.Add(searchTextBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(searchLabel);

        customerGridView.SelectionChanged += CustomerGridView_SelectionChanged;
        customerGridView.CellClick += CustomerGridView_CellClick;

        var gridPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0, 8, 0, 0),
        };
        gridPanel.Controls.Add(customerGridView);

        var formPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
        };
        formPanel.Controls.Add(BuildInputArea());

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(searchPanel, 0, 1);
        layout.Controls.Add(gridPanel, 0, 2);
        layout.Controls.Add(formPanel, 0, 3);

        Controls.Add(layout);

        Load += CustomerForm_Load;
        addButton.Click += AddButton_Click;
        updateButton.Click += UpdateButton_Click;
        deleteButton.Click += DeleteButton_Click;
        clearButton.Click += ClearButton_Click;

        SetNewCustomerMode();

        CyberpunkTheme.ApplyModuleFormTheme(this, searchTextBox, customerGridView);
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

    private static TextBox CreateTextBox()
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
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

    private Control BuildInputArea()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
        };

        for (var i = 0; i < 4; i++)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));

        layout.Controls.Add(BuildLabeledControl("SSN", ssnTextBox), 0, 0);
        layout.Controls.Add(BuildLabeledControl("PhoneNumber", phoneNumberTextBox), 1, 0);
        layout.Controls.Add(BuildLabeledControl("Name", nameTextBox), 2, 0);
        layout.Controls.Add(BuildLabeledControl("Birth_date", birthDatePicker), 3, 0);

        layout.Controls.Add(BuildLabeledControl("Email", emailTextBox), 0, 1);
        layout.Controls.Add(BuildLabeledControl("Drivers_Licence_Number", driversLicenceTextBox), 1, 1);
        layout.Controls.Add(BuildLabeledControl("House_number", houseNumberTextBox), 2, 1);
        layout.Controls.Add(BuildLabeledControl("Street", streetTextBox), 3, 1);

        layout.Controls.Add(BuildLabeledControl("District", districtTextBox), 0, 2);
        layout.Controls.Add(BuildLabeledControl("City", cityTextBox), 1, 2);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0),
        };
        buttonPanel.Controls.Add(addButton);
        buttonPanel.Controls.Add(updateButton);
        buttonPanel.Controls.Add(deleteButton);
        buttonPanel.Controls.Add(clearButton);

        layout.SetColumnSpan(buttonPanel, 4);
        layout.Controls.Add(buttonPanel, 0, 3);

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

        if (control is DateTimePicker picker)
        {
            picker.Format = DateTimePickerFormat.Short;
            picker.Width = 200;
        }

        control.Dock = DockStyle.Fill;
        container.Controls.Add(control);
        container.Controls.Add(label);
        return container;
    }

    private async void CustomerForm_Load(object? sender, EventArgs e)
    {
        await LoadCustomersAsync();
        ClearFields();
    }

    private async Task LoadCustomersAsync(string? searchTerm = null)
    {
        var customers = new DataTable();

        var query = @"
            SELECT SSN, PhoneNumber, Name, Birth_date, Email, Drivers_Licence_Number, House_number, Street, District, City
            FROM CUSTOMER";

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query += @"
            WHERE Name LIKE @Search OR CAST(SSN AS NVARCHAR(50)) LIKE @Search";
        }

        query += " ORDER BY Name;";

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            command.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = $"%{searchTerm.Trim()}%";
        }

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        customers.Load(reader);

        customerGridView.DataSource = customers;
    }

    private async void SearchButton_Click(object? sender, EventArgs e)
    {
        await LoadCustomersAsync(searchTextBox.Text);
        ClearFields();
    }

    private void CustomerGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        PopulateFieldsFromSelectedRow();
    }

    private void CustomerGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (customerGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        PopulateFields(rowView.Row);
    }

    private void PopulateFieldsFromSelectedRow()
    {
        if (customerGridView.CurrentRow?.DataBoundItem is DataRowView rowView)
        {
            PopulateFields(rowView.Row);
        }
    }

    private void PopulateFields(DataRow row)
    {
        hasSelectedCustomer = true;
        ssnTextBox.Text = row["SSN"]?.ToString();
        phoneNumberTextBox.Text = row["PhoneNumber"]?.ToString();
        nameTextBox.Text = row["Name"]?.ToString();
        if (row["Birth_date"] != DBNull.Value)
        {
            birthDatePicker.Value = Convert.ToDateTime(row["Birth_date"]);
        }
        emailTextBox.Text = row["Email"]?.ToString();
        driversLicenceTextBox.Text = row["Drivers_Licence_Number"]?.ToString();
        houseNumberTextBox.Text = row["House_number"]?.ToString();
        streetTextBox.Text = row["Street"]?.ToString();
        districtTextBox.Text = row["District"]?.ToString();
        cityTextBox.Text = row["City"]?.ToString();

        ssnTextBox.ReadOnly = true;
        ssnTextBox.BackColor = Color.FromArgb(241, 245, 249);
    }

    private async void AddButton_Click(object? sender, EventArgs e)
    {
        if (!TryValidateCustomer(out var customer))
        {
            return;
        }

        const string query = @"
            INSERT INTO CUSTOMER
            (SSN, PhoneNumber, Name, Birth_date, Email, Drivers_Licence_Number, House_number, Street, District, City)
            VALUES
            (@SSN, @PhoneNumber, @Name, @Birth_date, @Email, @Drivers_Licence_Number, @House_number, @Street, @District, @City);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(query, connection);
            AddCustomerParameters(command, customer, includeSsn: true);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadCustomersAsync();
            searchTextBox.Clear();
            SetExistingCustomerMode();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Customer Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (!TryValidateCustomer(out var customer))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(ssnTextBox.Text))
        {
            MessageBox.Show(this, "Select a customer first.", "Update Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        customer = customer with { SSN = ssnTextBox.Text.Trim() };

        const string query = @"
            UPDATE CUSTOMER
            SET PhoneNumber = @PhoneNumber,
                Name = @Name,
                Birth_date = @Birth_date,
                Email = @Email,
                Drivers_Licence_Number = @Drivers_Licence_Number,
                House_number = @House_number,
                Street = @Street,
                District = @District,
                City = @City
            WHERE SSN = @SSN;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(query, connection);
            AddCustomerParameters(command, customer, includeSsn: true);
            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No customer record was updated.");
            }

            await LoadCustomersAsync(searchTextBox.Text);
            SetExistingCustomerMode();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Update Customer Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ssnTextBox.Text))
        {
            MessageBox.Show(this, "Select a customer first.", "Delete Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(this, "Delete the selected customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        const string query = "DELETE FROM CUSTOMER WHERE SSN = @SSN;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@SSN", SqlDbType.NVarChar, 50).Value = ssnTextBox.Text.Trim();
            await connection.OpenAsync();

            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No customer record was deleted.");
            }

            await LoadCustomersAsync(searchTextBox.Text);
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Customer Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
        customerGridView.ClearSelection();
    }

    private void ClearFields()
    {
        hasSelectedCustomer = false;
        ssnTextBox.Clear();
        phoneNumberTextBox.Clear();
        nameTextBox.Clear();
        birthDatePicker.Value = DateTime.Today;
        emailTextBox.Clear();
        driversLicenceTextBox.Clear();
        houseNumberTextBox.Clear();
        streetTextBox.Clear();
        districtTextBox.Clear();
        cityTextBox.Clear();

        SetNewCustomerMode();
    }

    private void SetNewCustomerMode()
    {
        ssnTextBox.ReadOnly = false;
        ssnTextBox.BackColor = Color.White;
        addButton.Enabled = true;
        updateButton.Enabled = hasSelectedCustomer;
        deleteButton.Enabled = hasSelectedCustomer;
    }

    private void SetExistingCustomerMode()
    {
        hasSelectedCustomer = true;
        ssnTextBox.ReadOnly = true;
        ssnTextBox.BackColor = Color.FromArgb(241, 245, 249);
        addButton.Enabled = true;
        updateButton.Enabled = true;
        deleteButton.Enabled = true;
    }

    private bool TryValidateCustomer(out CustomerValues customer)
    {
        customer = default;

        if (string.IsNullOrWhiteSpace(ssnTextBox.Text) ||
            string.IsNullOrWhiteSpace(nameTextBox.Text) ||
            string.IsNullOrWhiteSpace(driversLicenceTextBox.Text))
        {
            MessageBox.Show(this, "SSN, Name, and Drivers_Licence_Number are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        customer = new CustomerValues
        {
            SSN = ssnTextBox.Text.Trim(),
            PhoneNumber = phoneNumberTextBox.Text.Trim(),
            Name = nameTextBox.Text.Trim(),
            BirthDate = birthDatePicker.Value.Date,
            Email = emailTextBox.Text.Trim(),
            DriversLicenceNumber = driversLicenceTextBox.Text.Trim(),
            HouseNumber = houseNumberTextBox.Text.Trim(),
            Street = streetTextBox.Text.Trim(),
            District = districtTextBox.Text.Trim(),
            City = cityTextBox.Text.Trim(),
        };

        return true;
    }

    private static void AddCustomerParameters(SqlCommand command, CustomerValues customer, bool includeSsn)
    {
        if (includeSsn)
        {
            command.Parameters.Add("@SSN", SqlDbType.NVarChar, 50).Value = customer.SSN;
        }

        command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 50).Value = customer.PhoneNumber;
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = customer.Name;
        command.Parameters.Add("@Birth_date", SqlDbType.Date).Value = customer.BirthDate;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = customer.Email;
        command.Parameters.Add("@Drivers_Licence_Number", SqlDbType.NVarChar, 100).Value = customer.DriversLicenceNumber;
        command.Parameters.Add("@House_number", SqlDbType.NVarChar, 50).Value = customer.HouseNumber;
        command.Parameters.Add("@Street", SqlDbType.NVarChar, 150).Value = customer.Street;
        command.Parameters.Add("@District", SqlDbType.NVarChar, 150).Value = customer.District;
        command.Parameters.Add("@City", SqlDbType.NVarChar, 150).Value = customer.City;
    }

    private readonly record struct CustomerValues
    {
        public string SSN { get; init; }
        public string PhoneNumber { get; init; }
        public string Name { get; init; }
        public DateTime BirthDate { get; init; }
        public string Email { get; init; }
        public string DriversLicenceNumber { get; init; }
        public string HouseNumber { get; init; }
        public string Street { get; init; }
        public string District { get; init; }
        public string City { get; init; }
    }
}