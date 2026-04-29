using System.Data;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystem;

public sealed class SupplierForm : Form
{
    private DataGridView supplierGridView = null!;
    private DataGridView locationsGridView = null!;
    private DataGridView suppliesGridView = null!;
    private TextBox supplierIdTextBox = null!;
    private TextBox supplierNameTextBox = null!;
    private TextBox locationTextBox = null!;
    private ComboBox vehicleComboBox = null!;
    private TextBox vehiclesInStockTextBox = null!;
    private Button addSupplierButton = null!;
    private Button updateSupplierButton = null!;
    private Button deleteSupplierButton = null!;
    private Button clearFieldsButton = null!;
    private Button addLocationButton = null!;
    private Button deleteLocationButton = null!;
    private Button addSupplyButton = null!;
    private Button updateSupplyButton = null!;
    private Button deleteSupplyButton = null!;

    private readonly BindingSource supplierBindingSource = new();
    private readonly BindingSource locationsBindingSource = new();
    private readonly BindingSource suppliesBindingSource = new();
    private readonly BindingSource vehiclesBindingSource = new();

    public SupplierForm()
    {
        Text = "SupplierForm";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1380, 940);
        FormBorderStyle = FormBorderStyle.None;
        Padding = new Padding(20);

        CyberpunkTheme.ApplyFormStyle(this);
        BackColor = CyberpunkTheme.Background;

        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(16),
        };
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Supplier Management",
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        rootLayout.Controls.Add(titleLabel, 0, 0);
        rootLayout.Controls.Add(BuildSupplierGridPanel(), 0, 1);
        rootLayout.Controls.Add(BuildSupplierDetailsPanel(), 0, 2);
        rootLayout.Controls.Add(BuildChildTablesPanel(), 0, 3);

        Controls.Add(rootLayout);

        Load += SupplierForm_Load;
        supplierGridView.SelectionChanged += SupplierGridView_SelectionChanged;
        supplierGridView.CellClick += SupplierGridView_CellClick;
        locationsGridView.SelectionChanged += LocationsGridView_SelectionChanged;
        suppliesGridView.SelectionChanged += SuppliesGridView_SelectionChanged;

        addSupplierButton.Click += AddSupplierButton_Click;
        updateSupplierButton.Click += UpdateSupplierButton_Click;
        deleteSupplierButton.Click += DeleteSupplierButton_Click;
        clearFieldsButton.Click += ClearFieldsButton_Click;
        addLocationButton.Click += AddLocationButton_Click;
        deleteLocationButton.Click += DeleteLocationButton_Click;
        addSupplyButton.Click += AddSupplyButton_Click;
        updateSupplyButton.Click += UpdateSupplyButton_Click;
        deleteSupplyButton.Click += DeleteSupplyButton_Click;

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

    private Control BuildSupplierGridPanel()
    {
        supplierGridView = CreateGridView();

        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0, 8, 0, 0),
        };
        panel.Controls.Add(supplierGridView);
        return panel;
    }

    private Control BuildSupplierDetailsPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Supplier Details",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 3,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));

        supplierIdTextBox = CreateTextBox();
        supplierNameTextBox = CreateTextBox();

        layout.Controls.Add(BuildLabeledControl("SupplierId", supplierIdTextBox), 0, 0);
        layout.Controls.Add(BuildLabeledControl("SupplierName", supplierNameTextBox), 1, 0);

        addSupplierButton = CreateActionButton("Add Supplier");
        updateSupplierButton = CreateActionButton("Update Supplier");
        deleteSupplierButton = CreateActionButton("Delete Supplier");
        clearFieldsButton = CreateActionButton("Clear Fields");

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0),
        };
        buttonPanel.Controls.Add(addSupplierButton);
        buttonPanel.Controls.Add(updateSupplierButton);
        buttonPanel.Controls.Add(deleteSupplierButton);
        buttonPanel.Controls.Add(clearFieldsButton);

        layout.SetColumnSpan(buttonPanel, 4);
        layout.Controls.Add(buttonPanel, 0, 2);

        groupBox.Controls.Add(layout);
        return groupBox;
    }

    private Control BuildChildTablesPanel()
    {
        var splitLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 8, 0, 0),
        };
        splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

        splitLayout.Controls.Add(BuildLocationsPanel(), 0, 0);
        splitLayout.Controls.Add(BuildSuppliesPanel(), 1, 0);
        return splitLayout;
    }

    private Control BuildLocationsPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Locations",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

        locationsGridView = CreateGridView();
        layout.Controls.Add(locationsGridView, 0, 0);

        locationTextBox = CreateTextBox();
        layout.Controls.Add(BuildLabeledControl("Location", locationTextBox), 0, 1);

        addLocationButton = CreateActionButton("Add Location");
        deleteLocationButton = CreateActionButton("Delete Location");

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        buttons.Controls.Add(addLocationButton);
        buttons.Controls.Add(deleteLocationButton);
        layout.Controls.Add(buttons, 0, 2);

        groupBox.Controls.Add(layout);
        return groupBox;
    }

    private Control BuildSuppliesPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "SUPPLIES",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));

        suppliesGridView = CreateGridView();
        layout.Controls.Add(suppliesGridView, 0, 0);

        vehicleComboBox = CreateComboBox();
        vehiclesInStockTextBox = CreateTextBox();

        layout.Controls.Add(BuildLabeledControl("VehicleId", vehicleComboBox), 0, 1);
        layout.Controls.Add(BuildLabeledControl("VehiclesInStock", vehiclesInStockTextBox), 0, 2);

        addSupplyButton = CreateActionButton("Add");
        updateSupplyButton = CreateActionButton("Update");
        deleteSupplyButton = CreateActionButton("Delete");

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        buttons.Controls.Add(addSupplyButton);
        buttons.Controls.Add(updateSupplyButton);
        buttons.Controls.Add(deleteSupplyButton);

        layout.Controls.Add(buttons, 0, 3);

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

    private async void SupplierForm_Load(object? sender, EventArgs e)
    {
        await LoadVehiclesAsync();
        await LoadSuppliersAsync();
        ClearFields();
    }

    private async Task LoadVehiclesAsync()
    {
        const string query = @"
            SELECT
                v.VehicleId,
                CAST(v.VehicleId AS NVARCHAR(50)) + ' - ' + COALESCE(v.LicensePlate, vf.Brand, '') AS DisplayText
            FROM VEHICLE v
            LEFT JOIN VEHICLE_FAMILY vf ON vf.FamilyName = v.Family
            ORDER BY v.VehicleId;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        vehiclesBindingSource.DataSource = table;
        vehicleComboBox.DataSource = vehiclesBindingSource;
        vehicleComboBox.DisplayMember = "DisplayText";
        vehicleComboBox.ValueMember = "VehicleId";
    }

    private async Task LoadSuppliersAsync()
    {
        const string query = @"
            SELECT SupplierId, SupplierName
            FROM SUPPLIER
            ORDER BY SupplierId DESC;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        supplierBindingSource.DataSource = table;
        supplierGridView.DataSource = supplierBindingSource;
    }

    private async Task LoadLocationsAsync(int supplierId)
    {
        const string query = @"
            SELECT SupplierId, Location
            FROM Locations
            WHERE SupplierId = @SupplierId
            ORDER BY Location;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        locationsBindingSource.DataSource = table;
        locationsGridView.DataSource = locationsBindingSource;
    }

    private async Task LoadSuppliesAsync(int supplierId)
    {
        const string query = @"
            SELECT
                s.SupplierId,
                s.VehicleId,
                COALESCE(v.LicensePlate, vf.Brand, '') AS VehicleDisplay,
                s.VehiclesInStock
            FROM SUPPLIES s
            LEFT JOIN VEHICLE v ON v.VehicleId = s.VehicleId
            LEFT JOIN VEHICLE_FAMILY vf ON vf.FamilyName = v.Family
            WHERE s.SupplierId = @SupplierId
            ORDER BY s.VehicleId;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        suppliesBindingSource.DataSource = table;
        suppliesGridView.DataSource = suppliesBindingSource;
    }

    private async void SupplierGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        PopulateFieldsFromSelectedRow();
        await LoadChildrenForSelectedSupplierAsync();
    }

    private async void SupplierGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (supplierGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        PopulateFields(rowView.Row);
        await LoadChildrenForSelectedSupplierAsync();
    }

    private void LocationsGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (locationsGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        locationTextBox.Text = rowView["Location"]?.ToString();
    }

    private void SuppliesGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (suppliesGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        if (rowView["VehicleId"] != DBNull.Value)
        {
            vehicleComboBox.SelectedValue = rowView["VehicleId"];
        }

        vehiclesInStockTextBox.Text = rowView["VehiclesInStock"]?.ToString();
    }

    private void PopulateFieldsFromSelectedRow()
    {
        if (supplierGridView.CurrentRow?.DataBoundItem is DataRowView rowView)
        {
            PopulateFields(rowView.Row);
        }
    }

    private void PopulateFields(DataRow row)
    {
        supplierIdTextBox.Text = row["SupplierId"]?.ToString();
        supplierNameTextBox.Text = row["SupplierName"]?.ToString();
        supplierIdTextBox.ReadOnly = true;
        supplierIdTextBox.BackColor = Color.FromArgb(241, 245, 249);
    }

    private async Task LoadChildrenForSelectedSupplierAsync()
    {
        if (!int.TryParse(supplierIdTextBox.Text, out var supplierId))
        {
            return;
        }

        await LoadLocationsAsync(supplierId);
        await LoadSuppliesAsync(supplierId);
    }

    private async void AddSupplierButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSupplierValues(out var values, requireId: false))
        {
            return;
        }

        var sql = string.IsNullOrWhiteSpace(values.SupplierIdText)
            ? "INSERT INTO SUPPLIER (SupplierName) VALUES (@SupplierName);"
            : "INSERT INTO SUPPLIER (SupplierId, SupplierName) VALUES (@SupplierId, @SupplierName);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 150).Value = values.SupplierName;

            if (!string.IsNullOrWhiteSpace(values.SupplierIdText))
            {
                command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = int.Parse(values.SupplierIdText);
            }

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadSuppliersAsync();
            ClearFields();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Supplier Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateSupplierButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSupplierValues(out var values, requireId: true))
        {
            return;
        }

        const string sql = @"
            UPDATE SUPPLIER
            SET SupplierName = @SupplierName
            WHERE SupplierId = @SupplierId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 150).Value = values.SupplierName;
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = int.Parse(values.SupplierIdText);

            await connection.OpenAsync();
            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No supplier record was updated.");
            }

            await LoadSuppliersAsync();
            await LoadChildrenForSelectedSupplierAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Update Supplier Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteSupplierButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(supplierIdTextBox.Text, out var supplierId))
        {
            MessageBox.Show(this, "Select a supplier first.", "Delete Supplier", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirmation = MessageBox.Show(this, "Delete the selected supplier and related locations/supplies?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        const string deleteLocationsSql = "DELETE FROM Locations WHERE SupplierId = @SupplierId;";
        const string deleteSuppliesSql = "DELETE FROM SUPPLIES WHERE SupplierId = @SupplierId;";
        const string deleteSupplierSql = "DELETE FROM SUPPLIER WHERE SupplierId = @SupplierId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await using (var cmd = new SqlCommand(deleteLocationsSql, connection, (SqlTransaction)transaction))
                {
                    cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
                    await cmd.ExecuteNonQueryAsync();
                }

                await using (var cmd = new SqlCommand(deleteSuppliesSql, connection, (SqlTransaction)transaction))
                {
                    cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
                    await cmd.ExecuteNonQueryAsync();
                }

                await using (var cmd = new SqlCommand(deleteSupplierSql, connection, (SqlTransaction)transaction))
                {
                    cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
                    var affectedRows = await cmd.ExecuteNonQueryAsync();
                    if (affectedRows == 0)
                    {
                        throw new InvalidOperationException("No supplier record was deleted.");
                    }
                }

                await transaction.CommitAsync();
                await LoadSuppliersAsync();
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
            MessageBox.Show(this, ex.Message, "Delete Supplier Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFieldsButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
        supplierGridView.ClearSelection();
    }

    private async void AddLocationButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(supplierIdTextBox.Text, out var supplierId))
        {
            MessageBox.Show(this, "Select a supplier first.", "Locations", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(locationTextBox.Text))
        {
            MessageBox.Show(this, "Enter a location.", "Locations", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        const string sql = @"
            INSERT INTO Locations (SupplierId, Location)
            VALUES (@SupplierId, @Location);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
            command.Parameters.Add("@Location", SqlDbType.NVarChar, 200).Value = locationTextBox.Text.Trim();

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadLocationsAsync(supplierId);
            locationTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Location Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteLocationButton_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(supplierIdTextBox.Text, out var supplierId) || string.IsNullOrWhiteSpace(locationTextBox.Text))
        {
            MessageBox.Show(this, "Select a supplier and location first.", "Locations", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        const string sql = @"
            DELETE FROM Locations
            WHERE SupplierId = @SupplierId AND Location = @Location;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
            command.Parameters.Add("@Location", SqlDbType.NVarChar, 200).Value = locationTextBox.Text.Trim();

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadLocationsAsync(supplierId);
            locationTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Location Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void AddSupplyButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSupplyValues(out var values, requireSupplier: true))
        {
            return;
        }

        const string sql = @"
            INSERT INTO SUPPLIES (SupplierId, VehicleId, VehiclesInStock)
            VALUES (@SupplierId, @VehicleId, @VehiclesInStock);";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = values.SupplierId;
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
            command.Parameters.Add("@VehiclesInStock", SqlDbType.Int).Value = values.VehiclesInStock;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadSuppliesAsync(values.SupplierId);
            vehiclesInStockTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add Supply Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateSupplyButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSupplyValues(out var values, requireSupplier: true))
        {
            return;
        }

        const string sql = @"
            UPDATE SUPPLIES
            SET VehiclesInStock = @VehiclesInStock
            WHERE SupplierId = @SupplierId AND VehicleId = @VehicleId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = values.SupplierId;
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
            command.Parameters.Add("@VehiclesInStock", SqlDbType.Int).Value = values.VehiclesInStock;

            await connection.OpenAsync();
            var affectedRows = await command.ExecuteNonQueryAsync();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("No supply record was updated.");
            }

            await LoadSuppliesAsync(values.SupplierId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Update Supply Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteSupplyButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildSupplyValues(out var values, requireSupplier: true, requireStock: false))
        {
            return;
        }

        const string sql = @"
            DELETE FROM SUPPLIES
            WHERE SupplierId = @SupplierId AND VehicleId = @VehicleId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value = values.SupplierId;
            command.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            await LoadSuppliesAsync(values.SupplierId);
            vehiclesInStockTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete Supply Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFields()
    {
        supplierIdTextBox.Clear();
        supplierNameTextBox.Clear();
        supplierIdTextBox.ReadOnly = false;
        supplierIdTextBox.BackColor = Color.White;

        locationTextBox.Clear();
        vehicleComboBox.SelectedIndex = -1;
        vehiclesInStockTextBox.Clear();

        locationsBindingSource.DataSource = null;
        locationsGridView.DataSource = locationsBindingSource;
        suppliesBindingSource.DataSource = null;
        suppliesGridView.DataSource = suppliesBindingSource;
    }

    private bool TryBuildSupplierValues(out SupplierValues values, bool requireId)
    {
        values = default;

        if (string.IsNullOrWhiteSpace(supplierNameTextBox.Text))
        {
            MessageBox.Show(this, "SupplierName is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        var supplierIdText = supplierIdTextBox.Text.Trim();
        if (requireId)
        {
            if (!int.TryParse(supplierIdText, out _))
            {
                MessageBox.Show(this, "Select a valid supplier first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }
        else if (!string.IsNullOrWhiteSpace(supplierIdText) && !int.TryParse(supplierIdText, out _))
        {
            MessageBox.Show(this, "SupplierId must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        values = new SupplierValues
        {
            SupplierIdText = supplierIdText,
            SupplierName = supplierNameTextBox.Text.Trim(),
        };
        return true;
    }

    private bool TryBuildSupplyValues(out SupplyValues values, bool requireSupplier, bool requireStock = true)
    {
        values = default;
        var supplierId = 0;

        if (requireSupplier && !int.TryParse(supplierIdTextBox.Text, out supplierId))
        {
            MessageBox.Show(this, "Select a supplier first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (vehicleComboBox.SelectedValue is null)
        {
            MessageBox.Show(this, "Select a vehicle.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        var stock = 0;
        if (requireStock)
        {
            if (!int.TryParse(vehiclesInStockTextBox.Text, out stock))
            {
                MessageBox.Show(this, "VehiclesInStock must be a valid integer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

        values = new SupplyValues
        {
            SupplierId = supplierId,
            VehicleId = Convert.ToInt32(vehicleComboBox.SelectedValue),
            VehiclesInStock = stock,
        };

        return true;
    }

    private readonly record struct SupplierValues
    {
        public string SupplierIdText { get; init; }
        public string SupplierName { get; init; }
    }

    private readonly record struct SupplyValues
    {
        public int SupplierId { get; init; }
        public int VehicleId { get; init; }
        public int VehiclesInStock { get; init; }
    }
}