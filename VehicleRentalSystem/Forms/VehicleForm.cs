using System.Data;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystem;

public sealed class VehicleForm : Form
{
    private DataGridView vehicleGridView = null!;
    private DataGridView damageGridView = null!;
    private ComboBox familyComboBox = null!;
    private TextBox vehicleIdTextBox = null!;
    private TextBox statusTextBox = null!;
    private TextBox typeTextBox = null!;
    private TextBox yearTextBox = null!;
    private TextBox colourTextBox = null!;
    private TextBox originCountryTextBox = null!;
    private TextBox licensePlateTextBox = null!;
    private TextBox dailyRateTextBox = null!;
    private TextBox mileageTextBox = null!;
    private TextBox storeIdTextBox = null!;
    private TextBox damageTextBox = null!;
    private Button addVehicleButton = null!;
    private Button updateVehicleButton = null!;
    private Button deleteVehicleButton = null!;
    private Button clearFieldsButton = null!;
    private Button addDamageButton = null!;
    private Button deleteDamageButton = null!;

    private readonly BindingSource vehicleBindingSource = new();
    private readonly BindingSource familyBindingSource = new();
    private readonly BindingSource damageBindingSource = new();

    public VehicleForm()
    {
        Text = "VehicleForm";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1280, 900);
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(20);

        CyberpunkTheme.ApplyFormStyle(this);
        BackColor = CyberpunkTheme.Background;

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(16),
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Vehicle Management",
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        vehicleGridView = CreateGridView();
        vehicleGridView.SelectionChanged += VehicleGridView_SelectionChanged;
        vehicleGridView.CellClick += VehicleGridView_CellClick;

        var vehicleSection = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        vehicleSection.Controls.Add(vehicleGridView);

        var inputSection = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        inputSection.Controls.Add(BuildInputPanel());

        var lowerSection = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 8, 0, 0),
        };
        lowerSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        lowerSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        damageGridView = CreateGridView();
        damageGridView.SelectionChanged += DamageGridView_SelectionChanged;

        var damagePanel = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Previous Damages",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };
        damagePanel.Controls.Add(damageGridView);

        var damageControlPanel = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Damage Actions",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };
        damageControlPanel.Controls.Add(BuildDamagePanel());

        lowerSection.Controls.Add(damagePanel, 0, 0);
        lowerSection.Controls.Add(damageControlPanel, 1, 0);

        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(vehicleSection, 0, 1);
        mainLayout.Controls.Add(inputSection, 0, 2);
        mainLayout.Controls.Add(lowerSection, 0, 3);

        Controls.Add(mainLayout);

        Load += VehicleForm_Load;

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

    private Control BuildInputPanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16) };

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

        vehicleIdTextBox = CreateInputTextBox(readOnly: true);
        statusTextBox = CreateInputTextBox();
        typeTextBox = CreateInputTextBox();
        familyComboBox = CreateFamilyComboBox();
        yearTextBox = CreateInputTextBox();
        colourTextBox = CreateInputTextBox();
        originCountryTextBox = CreateInputTextBox();
        licensePlateTextBox = CreateInputTextBox();
        dailyRateTextBox = CreateInputTextBox();
        mileageTextBox = CreateInputTextBox();
        storeIdTextBox = CreateInputTextBox();

        layout.Controls.Add(BuildLabeledControl("VehicleId", vehicleIdTextBox), 0, 0);
        layout.Controls.Add(BuildLabeledControl("Status", statusTextBox), 1, 0);
        layout.Controls.Add(BuildLabeledControl("Type", typeTextBox), 2, 0);
        layout.Controls.Add(BuildLabeledControl("Family", familyComboBox), 3, 0);
        layout.Controls.Add(BuildLabeledControl("Year", yearTextBox), 4, 0);
        layout.Controls.Add(BuildLabeledControl("Colour", colourTextBox), 5, 0);

        layout.Controls.Add(BuildLabeledControl("OriginCountry", originCountryTextBox), 0, 1);
        layout.Controls.Add(BuildLabeledControl("LicensePlate", licensePlateTextBox), 1, 1);
        layout.Controls.Add(BuildLabeledControl("DailyRate", dailyRateTextBox), 2, 1);
        layout.Controls.Add(BuildLabeledControl("Mileage", mileageTextBox), 3, 1);
        layout.Controls.Add(BuildLabeledControl("StoreId", storeIdTextBox), 4, 1);

        addVehicleButton = CreateActionButton("Add Vehicle", AddVehicleButton_Click);
        updateVehicleButton = CreateActionButton("Update Vehicle", UpdateVehicleButton_Click);
        deleteVehicleButton = CreateActionButton("Delete Vehicle", DeleteVehicleButton_Click);
        clearFieldsButton = CreateActionButton("Clear Fields", ClearFieldsButton_Click);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0),
        };
        buttonPanel.Controls.Add(addVehicleButton);
        buttonPanel.Controls.Add(updateVehicleButton);
        buttonPanel.Controls.Add(deleteVehicleButton);
        buttonPanel.Controls.Add(clearFieldsButton);

        layout.SetColumnSpan(buttonPanel, 6);
        layout.Controls.Add(buttonPanel, 0, 2);

        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildDamagePanel()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(8),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));

        damageGridView.Dock = DockStyle.Fill;
        layout.Controls.Add(damageGridView, 0, 0);

        damageTextBox = CreateInputTextBox();
        layout.Controls.Add(BuildLabeledControl("PrevDamage", damageTextBox), 0, 1);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };

        addDamageButton = CreateActionButton("Add Damage", AddDamageButton_Click);
        deleteDamageButton = CreateActionButton("Delete Damage", DeleteDamageButton_Click);
        buttons.Controls.Add(addDamageButton);
        buttons.Controls.Add(deleteDamageButton);

        layout.Controls.Add(buttons, 0, 2);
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

    private static TextBox CreateInputTextBox(bool readOnly = false)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = readOnly,
            BackColor = readOnly ? Color.FromArgb(241, 245, 249) : Color.White,
        };
    }

    private static ComboBox CreateFamilyComboBox()
    {
        return new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true,
        };
    }

    private static Button CreateActionButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            AutoSize = true,
            Margin = new Padding(0, 0, 8, 0),
            Text = text,
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(14, 8, 14, 8),
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += handler;
        return button;
    }

    private async void VehicleForm_Load(object? sender, EventArgs e)
    {
        await LoadFamiliesAsync();
        await LoadVehiclesAsync();
        ClearFields();
    }

    private async Task LoadFamiliesAsync()
    {
        const string query = @"
            SELECT FamilyName, Brand
            FROM VEHICLE_FAMILY
            ORDER BY FamilyName;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        familyBindingSource.DataSource = table;
        familyComboBox.DataSource = familyBindingSource;
        familyComboBox.DisplayMember = "FamilyName";
        familyComboBox.ValueMember = "FamilyName";
    }

    private async Task LoadVehiclesAsync()
    {
        const string query = @"
            SELECT
                v.VehicleId,
                v.Status,
                v.Type,
                v.Family,
                vf.Brand,
                v.Year,
                v.Colour,
                v.OriginCountry,
                v.LicensePlate,
                v.DailyRate,
                v.Mileage,
                c.StoreId
            FROM VEHICLE v
            LEFT JOIN VEHICLE_FAMILY vf ON v.Family = vf.FamilyName
            LEFT JOIN Contains c ON v.VehicleId = c.VehicleId
            ORDER BY v.VehicleId;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        vehicleBindingSource.DataSource = table;
        vehicleGridView.DataSource = vehicleBindingSource;

        if (vehicleGridView.Columns.Contains("Family"))
        {
            vehicleGridView.Columns["Family"]!.HeaderText = "Family";
        }

        if (vehicleGridView.Columns.Contains("Brand"))
        {
            vehicleGridView.Columns["Brand"]!.HeaderText = "Brand";
        }
    }

    private async Task LoadDamagesAsync(int vehicleId)
    {
        const string query = @"
            SELECT VehicleId, PrevDamage
            FROM Previous_damages
            WHERE VehicleId = @VehicleId
            ORDER BY PrevDamage;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@VehicleId", vehicleId);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        damageBindingSource.DataSource = table;
        damageGridView.DataSource = damageBindingSource;
    }

    private void VehicleGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        PopulateFieldsFromSelectedRow();
    }

    private async void VehicleGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (vehicleGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        PopulateFields(rowView.Row);
        if (int.TryParse(vehicleIdTextBox.Text, out var vehicleId))
        {
            await LoadDamagesAsync(vehicleId);
        }
    }

    private void DamageGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (damageGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        damageTextBox.Text = rowView["PrevDamage"]?.ToString();
    }

    private void PopulateFieldsFromSelectedRow()
    {
        if (vehicleGridView.CurrentRow?.DataBoundItem is DataRowView rowView)
        {
            PopulateFields(rowView.Row);
        }
    }

    private void PopulateFields(DataRow row)
    {
        vehicleIdTextBox.Text = row["VehicleId"]?.ToString();
        statusTextBox.Text = row["Status"]?.ToString();
        typeTextBox.Text = row["Type"]?.ToString();
        familyComboBox.SelectedValue = row["Family"]?.ToString() ?? string.Empty;
        yearTextBox.Text = row["Year"]?.ToString();
        colourTextBox.Text = row["Colour"]?.ToString();
        originCountryTextBox.Text = row["OriginCountry"]?.ToString();
        licensePlateTextBox.Text = row["LicensePlate"]?.ToString();
        dailyRateTextBox.Text = row["DailyRate"]?.ToString();
        mileageTextBox.Text = row["Mileage"]?.ToString();
        storeIdTextBox.Text = row["StoreId"]?.ToString();
    }

    private async void AddVehicleButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildVehicleValues(out var values, includeVehicleId: false))
        {
            return;
        }

        const string insertVehicle = @"
            INSERT INTO VEHICLE (Status, Type, Family, Year, Colour, OriginCountry, LicensePlate, DailyRate, Mileage)
            VALUES (@Status, @Type, @Family, @Year, @Colour, @OriginCountry, @LicensePlate, @DailyRate, @Mileage);

            SELECT CAST(SCOPE_IDENTITY() AS int);";

        const string upsertContains = @"
            IF EXISTS (SELECT 1 FROM Contains WHERE VehicleId = @VehicleId)
                UPDATE Contains SET StoreId = @StoreId WHERE VehicleId = @VehicleId;
            ELSE
                INSERT INTO Contains (VehicleId, StoreId) VALUES (@VehicleId, @StoreId);";

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var insertCommand = new SqlCommand(insertVehicle, connection, (SqlTransaction)transaction);
            AddVehicleParameters(insertCommand, values, includeVehicleId: false);
            var insertedVehicleId = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());

            if (values.StoreId.HasValue)
            {
                await using var containCommand = new SqlCommand(upsertContains, connection, (SqlTransaction)transaction);
                containCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = insertedVehicleId;
                containCommand.Parameters.Add("@StoreId", SqlDbType.Int).Value = values.StoreId.Value;
                await containCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
            await LoadVehiclesAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            MessageBox.Show(this, ex.Message, "Add Vehicle Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateVehicleButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildVehicleValues(out var values, includeVehicleId: true))
        {
            return;
        }

        const string updateVehicle = @"
            UPDATE VEHICLE
            SET Status = @Status,
                Type = @Type,
                Family = @Family,
                Year = @Year,
                Colour = @Colour,
                OriginCountry = @OriginCountry,
                LicensePlate = @LicensePlate,
                DailyRate = @DailyRate,
                Mileage = @Mileage
            WHERE VehicleId = @VehicleId;";

        const string upsertContains = @"
            IF EXISTS (SELECT 1 FROM Contains WHERE VehicleId = @VehicleId)
                UPDATE Contains SET StoreId = @StoreId WHERE VehicleId = @VehicleId;
            ELSE
                INSERT INTO Contains (VehicleId, StoreId) VALUES (@VehicleId, @StoreId);";

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var updateCommand = new SqlCommand(updateVehicle, connection, (SqlTransaction)transaction);
            AddVehicleParameters(updateCommand, values, includeVehicleId: true);
            var affectedRows = await updateCommand.ExecuteNonQueryAsync();

            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No vehicle record was updated.");
            }

            if (values.StoreId.HasValue)
            {
                await using var containCommand = new SqlCommand(upsertContains, connection, (SqlTransaction)transaction);
                containCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId!.Value;
                containCommand.Parameters.Add("@StoreId", SqlDbType.Int).Value = values.StoreId.Value;
                await containCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
            await LoadVehiclesAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            MessageBox.Show(this, ex.Message, "Update Vehicle Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteVehicleButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(vehicleIdTextBox.Text, out var vehicleId))
        {
            MessageBox.Show(this, "Select a vehicle first.", "Delete Vehicle", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(this, "Delete the selected vehicle and its related records?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        const string deleteDamages = "DELETE FROM Previous_damages WHERE VehicleId = @VehicleId;";
        const string deleteContains = "DELETE FROM Contains WHERE VehicleId = @VehicleId;";
        const string deleteVehicle = "DELETE FROM VEHICLE WHERE VehicleId = @VehicleId;";

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            await using var damageCommand = new SqlCommand(deleteDamages, connection, (SqlTransaction)transaction);
            damageCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            await damageCommand.ExecuteNonQueryAsync();

            await using var containCommand = new SqlCommand(deleteContains, connection, (SqlTransaction)transaction);
            containCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            await containCommand.ExecuteNonQueryAsync();

            await using var deleteCommand = new SqlCommand(deleteVehicle, connection, (SqlTransaction)transaction);
            deleteCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            var affectedRows = await deleteCommand.ExecuteNonQueryAsync();

            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No vehicle record was deleted.");
            }

            await transaction.CommitAsync();
            await LoadVehiclesAsync();
            damageBindingSource.DataSource = null;
            damageGridView.DataSource = damageBindingSource;
            ClearFields();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            MessageBox.Show(this, ex.Message, "Delete Vehicle Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void AddDamageButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(vehicleIdTextBox.Text, out var vehicleId))
        {
            MessageBox.Show(this, "Select a vehicle first.", "Add Damage", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(damageTextBox.Text))
        {
            MessageBox.Show(this, "Enter a damage description.", "Add Damage", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        const string insertDamage = @"
            INSERT INTO Previous_damages (VehicleId, PrevDamage)
            VALUES (@VehicleId, @PrevDamage);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(insertDamage, connection);
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            command.Parameters.Add("@PrevDamage", SqlDbType.NVarChar, 500).Value = damageTextBox.Text.Trim();
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            await LoadDamagesAsync(vehicleId);
            damageTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Damage Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteDamageButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(vehicleIdTextBox.Text, out var vehicleId))
        {
            MessageBox.Show(this, "Select a vehicle first.", "Delete Damage", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(damageTextBox.Text))
        {
            MessageBox.Show(this, "Select a damage row or enter a damage description.", "Delete Damage", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        const string deleteDamage = @"
            DELETE FROM Previous_damages
            WHERE VehicleId = @VehicleId AND PrevDamage = @PrevDamage;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(deleteDamage, connection);
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
            command.Parameters.Add("@PrevDamage", SqlDbType.NVarChar, 500).Value = damageTextBox.Text.Trim();
            await connection.OpenAsync();
            var affectedRows = await command.ExecuteNonQueryAsync();

            if (affectedRows == 0)
            {
                MessageBox.Show(this, "No matching damage entry was found.", "Delete Damage", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            await LoadDamagesAsync(vehicleId);
            damageTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Damage Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFieldsButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
    }

    private void ClearFields()
    {
        vehicleIdTextBox.Clear();
        statusTextBox.Clear();
        typeTextBox.Clear();
        familyComboBox.SelectedIndex = -1;
        yearTextBox.Clear();
        colourTextBox.Clear();
        originCountryTextBox.Clear();
        licensePlateTextBox.Clear();
        dailyRateTextBox.Clear();
        mileageTextBox.Clear();
        storeIdTextBox.Clear();
        damageTextBox.Clear();

        damageBindingSource.DataSource = null;
        damageGridView.DataSource = damageBindingSource;
        vehicleGridView.ClearSelection();
    }

    private bool TryBuildVehicleValues(out VehicleValues values, bool includeVehicleId)
    {
        values = default;

        var vehicleId = 0;

        if (includeVehicleId && !int.TryParse(vehicleIdTextBox.Text, out vehicleId))
        {
            MessageBox.Show(this, "Select a valid vehicle.", "Vehicle Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (string.IsNullOrWhiteSpace(statusTextBox.Text) ||
            string.IsNullOrWhiteSpace(typeTextBox.Text) ||
            familyComboBox.SelectedValue is null ||
            string.IsNullOrWhiteSpace(yearTextBox.Text) ||
            string.IsNullOrWhiteSpace(colourTextBox.Text) ||
            string.IsNullOrWhiteSpace(originCountryTextBox.Text) ||
            string.IsNullOrWhiteSpace(licensePlateTextBox.Text) ||
            string.IsNullOrWhiteSpace(dailyRateTextBox.Text) ||
            string.IsNullOrWhiteSpace(mileageTextBox.Text))
        {
            MessageBox.Show(this, "Fill in all vehicle fields.", "Vehicle Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (!int.TryParse(yearTextBox.Text, out var year))
        {
            MessageBox.Show(this, "Year must be a valid integer.", "Vehicle Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (!decimal.TryParse(dailyRateTextBox.Text, out var dailyRate))
        {
            MessageBox.Show(this, "DailyRate must be a valid decimal.", "Vehicle Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (!int.TryParse(mileageTextBox.Text, out var mileage))
        {
            MessageBox.Show(this, "Mileage must be a valid integer.", "Vehicle Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        int? storeId = null;
        if (!string.IsNullOrWhiteSpace(storeIdTextBox.Text))
        {
            if (!int.TryParse(storeIdTextBox.Text, out var parsedStoreId))
            {
                MessageBox.Show(this, "StoreId must be a valid integer.", "Vehicle Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            storeId = parsedStoreId;
        }

        values = new VehicleValues
        {
            VehicleId = includeVehicleId ? vehicleId : null,
            Status = statusTextBox.Text.Trim(),
            Type = typeTextBox.Text.Trim(),
            Family = familyComboBox.SelectedValue.ToString()!,
            Year = year,
            Colour = colourTextBox.Text.Trim(),
            OriginCountry = originCountryTextBox.Text.Trim(),
            LicensePlate = licensePlateTextBox.Text.Trim(),
            DailyRate = dailyRate,
            Mileage = mileage,
            StoreId = storeId,
        };

        return true;
    }

    private static void AddVehicleParameters(SqlCommand command, VehicleValues values, bool includeVehicleId)
    {
        if (includeVehicleId)
        {
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId!.Value;
        }

        command.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = values.Status;
        command.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = values.Type;
        command.Parameters.Add("@Family", SqlDbType.NVarChar, 100).Value = values.Family;
        command.Parameters.Add("@Year", SqlDbType.Int).Value = values.Year;
        command.Parameters.Add("@Colour", SqlDbType.NVarChar, 50).Value = values.Colour;
        command.Parameters.Add("@OriginCountry", SqlDbType.NVarChar, 50).Value = values.OriginCountry;
        command.Parameters.Add("@LicensePlate", SqlDbType.NVarChar, 50).Value = values.LicensePlate;
        command.Parameters.Add("@DailyRate", SqlDbType.Decimal).Value = values.DailyRate;
        command.Parameters["@DailyRate"].Precision = 18;
        command.Parameters["@DailyRate"].Scale = 2;
        command.Parameters.Add("@Mileage", SqlDbType.Int).Value = values.Mileage;
    }

    private readonly record struct VehicleValues
    {
        public int? VehicleId { get; init; }
        public string Status { get; init; }
        public string Type { get; init; }
        public string Family { get; init; }
        public int Year { get; init; }
        public string Colour { get; init; }
        public string OriginCountry { get; init; }
        public string LicensePlate { get; init; }
        public decimal DailyRate { get; init; }
        public int Mileage { get; init; }
        public int? StoreId { get; init; }
    }
}