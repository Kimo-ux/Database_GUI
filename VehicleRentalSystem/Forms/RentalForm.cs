using System.Data;
using Microsoft.Data.SqlClient;

namespace VehicleRentalSystem;

public sealed class RentalForm : Form
{
    private readonly DataGridView rentalGridView = CreateGridView();
    private readonly ComboBox customerComboBox = CreateComboBox();
    private readonly ComboBox vehicleComboBox = CreateComboBox();
    private readonly DateTimePicker startDatePicker = CreateDatePicker();
    private readonly DateTimePicker endDatePicker = CreateDatePicker();
    private readonly ComboBox rentalStatusComboBox = CreateComboBox(new[] { "Active", "Completed", "Cancelled" });
    private readonly TextBox rentalIdTextBox = CreateTextBox(readOnly: true);
    private readonly TextBox paymentIdTextBox = CreateTextBox(readOnly: true);
    private readonly DateTimePicker paymentDatePicker = CreateDatePicker();
    private readonly TextBox paymentAmountTextBox = CreateTextBox();
    private readonly ComboBox paymentStatusComboBox = CreateComboBox(new[] { "Paid", "Pending", "Failed" });
    private readonly Button createButton = CreateActionButton("Create Rental");
    private readonly Button updateButton = CreateActionButton("Update Rental");
    private readonly Button deleteButton = CreateActionButton("Delete Rental");
    private readonly Button clearButton = CreateActionButton("Clear Fields");

    private readonly BindingSource rentalBindingSource = new();
    private readonly BindingSource customerBindingSource = new();
    private readonly BindingSource vehicleBindingSource = new();

    private bool loadingSelection;

    public RentalForm()
    {
        Text = "RentalForm";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1360, 940);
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
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Rental Management",
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        rentalGridView.SelectionChanged += RentalGridView_SelectionChanged;
        rentalGridView.CellClick += RentalGridView_CellClick;

        var gridPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(0, 8, 0, 0),
        };
        gridPanel.Controls.Add(rentalGridView);

        var inputArea = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 8, 0, 0),
        };
        inputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        inputArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

        inputArea.Controls.Add(BuildRentalPanel(), 0, 0);
        inputArea.Controls.Add(BuildPaymentPanel(), 1, 0);

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(gridPanel, 0, 1);
        layout.Controls.Add(inputArea, 0, 2);
        layout.Controls.Add(BuildBottomNote(), 0, 3);

        Controls.Add(layout);

        Load += RentalForm_Load;
        createButton.Click += CreateButton_Click;
        updateButton.Click += UpdateButton_Click;
        deleteButton.Click += DeleteButton_Click;
        clearButton.Click += ClearButton_Click;

        CyberpunkTheme.ApplyModuleFormTheme(this);
        startDatePicker.BackColor = CyberpunkTheme.Surface;
        startDatePicker.ForeColor = CyberpunkTheme.TextPrimary;
        endDatePicker.BackColor = CyberpunkTheme.Surface;
        endDatePicker.ForeColor = CyberpunkTheme.TextPrimary;
        paymentDatePicker.BackColor = CyberpunkTheme.Surface;
        paymentDatePicker.ForeColor = CyberpunkTheme.TextPrimary;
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

    private static ComboBox CreateComboBox() => CreateComboBox(Array.Empty<string>());

    private static ComboBox CreateComboBox(IEnumerable<string> items)
    {
        var comboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FormattingEnabled = true,
        };

        foreach (var item in items)
        {
            comboBox.Items.Add(item);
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

    private static TextBox CreateTextBox(bool readOnly = false)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = readOnly,
            BackColor = readOnly ? Color.FromArgb(241, 245, 249) : Color.White,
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

    private static Control BuildBottomNote()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Text = "Creating a rental inserts PAYMENT first, then RENTAL, then RENTAL_DETAILS inside a single transaction.",
            ForeColor = Color.FromArgb(71, 85, 105),
            TextAlign = ContentAlignment.MiddleLeft,
        };
    }

    private Control BuildRentalPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Rental Details",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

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

        layout.Controls.Add(BuildLabeledControl("RentalId", rentalIdTextBox), 0, 0);
        layout.Controls.Add(BuildLabeledControl("Customer (Name + SSN)", customerComboBox), 1, 0);
        layout.Controls.Add(BuildLabeledControl("VehicleId", vehicleComboBox), 2, 0);
        layout.Controls.Add(BuildLabeledControl("Start_Date", startDatePicker), 3, 0);

        layout.Controls.Add(BuildLabeledControl("End_Date", endDatePicker), 0, 1);
        layout.Controls.Add(BuildLabeledControl("Rental Status", rentalStatusComboBox), 1, 1);
        layout.Controls.Add(BuildLabeledControl("PaymentId", paymentIdTextBox), 2, 1);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0),
        };
        buttons.Controls.Add(createButton);
        buttons.Controls.Add(updateButton);
        buttons.Controls.Add(deleteButton);
        buttons.Controls.Add(clearButton);

        layout.SetColumnSpan(buttons, 4);
        layout.Controls.Add(buttons, 0, 3);

        groupBox.Controls.Add(layout);
        return groupBox;
    }

    private Control BuildPaymentPanel()
    {
        var groupBox = new GroupBox
        {
            Dock = DockStyle.Fill,
            Text = "Payment",
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(12),
        };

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

        paymentDatePicker.Value = DateTime.Today;
        paymentAmountTextBox.TextAlign = HorizontalAlignment.Left;

        layout.Controls.Add(BuildLabeledControl("Date", paymentDatePicker), 0, 0);
        layout.Controls.Add(BuildLabeledControl("Amount", paymentAmountTextBox), 0, 1);
        layout.Controls.Add(BuildLabeledControl("Payment Status", paymentStatusComboBox), 0, 2);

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

    private async void RentalForm_Load(object? sender, EventArgs e)
    {
        paymentStatusComboBox.SelectedIndex = 1;
        rentalStatusComboBox.SelectedIndex = 0;

        await LoadCustomersAsync();
        await LoadAvailableVehiclesAsync();
        await LoadRentalsAsync();
        ClearFields();
    }

    private async Task LoadCustomersAsync()
    {
        const string query = @"
            SELECT SSN, Name, (Name + ' (' + SSN + ')') AS DisplayText
            FROM CUSTOMER
            ORDER BY Name;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        customerBindingSource.DataSource = table;
        customerComboBox.DataSource = customerBindingSource;
        customerComboBox.DisplayMember = "DisplayText";
        customerComboBox.ValueMember = "SSN";
    }

    private async Task LoadAvailableVehiclesAsync()
    {
        const string query = @"
            SELECT VehicleId, CAST(VehicleId AS NVARCHAR(50)) + ' - ' + COALESCE(LicensePlate, '') AS DisplayText
            FROM VEHICLE
            WHERE Status = @Status
            ORDER BY VehicleId;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "Available";
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        vehicleBindingSource.DataSource = table;
        vehicleComboBox.DataSource = vehicleBindingSource;
        vehicleComboBox.DisplayMember = "DisplayText";
        vehicleComboBox.ValueMember = "VehicleId";
    }

    private async Task LoadRentalsAsync()
    {
        const string query = @"
            SELECT
                r.RentalId,
                r.SSN,
                c.Name AS CustomerName,
                rd.VehicleId,
                rd.Start_Date,
                rd.End_Date,
                rd.Status AS RentalStatus,
                p.Amount AS PaymentAmount,
                p.Status AS PaymentStatus,
                rd.PaymentId
            FROM RENTAL r
            INNER JOIN CUSTOMER c ON c.SSN = r.SSN
            INNER JOIN RENTAL_DETAILS rd ON rd.RentalId = r.RentalId
            INNER JOIN PAYMENT p ON p.PaymentId = rd.PaymentId
            ORDER BY r.RentalId DESC;";

        var table = new DataTable();

        await using var connection = new SqlConnection(DBConnection.ConnectionString);
        await using var command = new SqlCommand(query, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);

        rentalBindingSource.DataSource = table;
        rentalGridView.DataSource = rentalBindingSource;
    }

    private void RentalGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        PopulateFieldsFromSelectedRow();
    }

    private void RentalGridView_SelectionChanged(object? sender, EventArgs e)
    {
        if (loadingSelection)
        {
            return;
        }

        if (rentalGridView.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        PopulateFields(rowView.Row);
    }

    private void PopulateFieldsFromSelectedRow()
    {
        if (rentalGridView.CurrentRow?.DataBoundItem is DataRowView rowView)
        {
            PopulateFields(rowView.Row);
        }
    }

    private void PopulateFields(DataRow row)
    {
        loadingSelection = true;

        rentalIdTextBox.Text = row["RentalId"]?.ToString();
        paymentIdTextBox.Text = row["PaymentId"]?.ToString();
        paymentAmountTextBox.Text = row["PaymentAmount"]?.ToString();

        var ssn = row["SSN"]?.ToString();
        if (!string.IsNullOrWhiteSpace(ssn))
        {
            customerComboBox.SelectedValue = ssn;
        }

        if (row["VehicleId"] != DBNull.Value)
        {
            vehicleComboBox.SelectedValue = row["VehicleId"];
        }

        if (row["Start_Date"] != DBNull.Value)
        {
            startDatePicker.Value = Convert.ToDateTime(row["Start_Date"]);
        }

        if (row["End_Date"] != DBNull.Value)
        {
            endDatePicker.Value = Convert.ToDateTime(row["End_Date"]);
        }

        var rentalStatus = row["RentalStatus"]?.ToString();
        if (!string.IsNullOrWhiteSpace(rentalStatus))
        {
            rentalStatusComboBox.SelectedItem = rentalStatus;
        }

        var paymentStatus = row["PaymentStatus"]?.ToString();
        if (!string.IsNullOrWhiteSpace(paymentStatus))
        {
            paymentStatusComboBox.SelectedItem = paymentStatus;
        }

        rentalIdTextBox.ReadOnly = true;
        paymentIdTextBox.ReadOnly = true;

        loadingSelection = false;
    }

    private async void CreateButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildRentalValues(out var values, requireRentalId: false))
        {
            return;
        }

        const string insertPaymentSql = @"
            INSERT INTO PAYMENT ([Date], Amount, Status)
            VALUES (@Date, @Amount, @Status);

            SELECT CAST(SCOPE_IDENTITY() AS int);";

        const string insertRentalSql = @"
            INSERT INTO RENTAL (SSN)
            VALUES (@SSN);

            SELECT CAST(SCOPE_IDENTITY() AS int);";

        const string insertRentalDetailsSql = @"
            INSERT INTO RENTAL_DETAILS (VehicleId, RentalId, PaymentId, Start_Date, End_Date, Status)
            VALUES (@VehicleId, @RentalId, @PaymentId, @Start_Date, @End_Date, @Status);";

        const string updateVehicleToRentedSql = @"
            UPDATE VEHICLE
            SET Status = 'Rented'
            WHERE VehicleId = @VehicleId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                int paymentId;
                int rentalId;

                await using (var paymentCommand = new SqlCommand(insertPaymentSql, connection, (SqlTransaction)transaction))
                {
                    paymentCommand.Parameters.Add("@Date", SqlDbType.Date).Value = values.PaymentDate;
                    paymentCommand.Parameters.Add("@Amount", SqlDbType.Decimal).Value = values.PaymentAmount;
                    paymentCommand.Parameters["@Amount"].Precision = 18;
                    paymentCommand.Parameters["@Amount"].Scale = 2;
                    paymentCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = values.PaymentStatus;
                    paymentId = Convert.ToInt32(await paymentCommand.ExecuteScalarAsync());
                }

                await using (var rentalCommand = new SqlCommand(insertRentalSql, connection, (SqlTransaction)transaction))
                {
                    rentalCommand.Parameters.Add("@SSN", SqlDbType.NVarChar, 50).Value = values.SSN;
                    rentalId = Convert.ToInt32(await rentalCommand.ExecuteScalarAsync());
                }

                await using (var detailsCommand = new SqlCommand(insertRentalDetailsSql, connection, (SqlTransaction)transaction))
                {
                    detailsCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
                    detailsCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = rentalId;
                    detailsCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = paymentId;
                    detailsCommand.Parameters.Add("@Start_Date", SqlDbType.Date).Value = values.StartDate;
                    detailsCommand.Parameters.Add("@End_Date", SqlDbType.Date).Value = values.EndDate;
                    detailsCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = values.RentalStatus;
                    await detailsCommand.ExecuteNonQueryAsync();
                }

                await using (var vehicleCommand = new SqlCommand(updateVehicleToRentedSql, connection, (SqlTransaction)transaction))
                {
                    vehicleCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
                    await vehicleCommand.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                await LoadAvailableVehiclesAsync();
                await LoadRentalsAsync();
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
            MessageBox.Show(this, ex.Message, "Create Rental Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildRentalValues(out var values, requireRentalId: true))
        {
            return;
        }

        const string getCurrentVehicleSql = @"
            SELECT rd.VehicleId, rd.Status
            FROM RENTAL_DETAILS rd
            WHERE rd.RentalId = @RentalId;";

        const string updatePaymentSql = @"
            UPDATE PAYMENT
            SET [Date] = @Date,
                Amount = @Amount,
                Status = @Status
            WHERE PaymentId = @PaymentId;";

        const string updateRentalSql = @"
            UPDATE RENTAL
            SET SSN = @SSN
            WHERE RentalId = @RentalId;";

        const string updateRentalDetailsSql = @"
            UPDATE RENTAL_DETAILS
            SET VehicleId = @VehicleId,
                Start_Date = @Start_Date,
                End_Date = @End_Date,
                Status = @Status
            WHERE RentalId = @RentalId AND PaymentId = @PaymentId;";

        const string setVehicleStatusSql = @"
            UPDATE VEHICLE SET Status = @Status WHERE VehicleId = @VehicleId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                int? currentVehicleId = null;
                string? currentRentalStatus = null;

                await using (var currentCommand = new SqlCommand(getCurrentVehicleSql, connection, (SqlTransaction)transaction))
                {
                    currentCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = values.RentalId!.Value;
                    await using var reader = await currentCommand.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        currentVehicleId = reader["VehicleId"] == DBNull.Value ? null : reader.GetInt32(0);
                        currentRentalStatus = reader["Status"]?.ToString();
                    }
                }

                await using (var paymentCommand = new SqlCommand(updatePaymentSql, connection, (SqlTransaction)transaction))
                {
                    paymentCommand.Parameters.Add("@Date", SqlDbType.Date).Value = values.PaymentDate;
                    paymentCommand.Parameters.Add("@Amount", SqlDbType.Decimal).Value = values.PaymentAmount;
                    paymentCommand.Parameters["@Amount"].Precision = 18;
                    paymentCommand.Parameters["@Amount"].Scale = 2;
                    paymentCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = values.PaymentStatus;
                    paymentCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = values.PaymentId!.Value;
                    await paymentCommand.ExecuteNonQueryAsync();
                }

                await using (var rentalCommand = new SqlCommand(updateRentalSql, connection, (SqlTransaction)transaction))
                {
                    rentalCommand.Parameters.Add("@SSN", SqlDbType.NVarChar, 50).Value = values.SSN;
                    rentalCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = values.RentalId!.Value;
                    await rentalCommand.ExecuteNonQueryAsync();
                }

                await using (var detailsCommand = new SqlCommand(updateRentalDetailsSql, connection, (SqlTransaction)transaction))
                {
                    detailsCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
                    detailsCommand.Parameters.Add("@Start_Date", SqlDbType.Date).Value = values.StartDate;
                    detailsCommand.Parameters.Add("@End_Date", SqlDbType.Date).Value = values.EndDate;
                    detailsCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = values.RentalStatus;
                    detailsCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = values.RentalId!.Value;
                    detailsCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = values.PaymentId!.Value;
                    await detailsCommand.ExecuteNonQueryAsync();
                }

                if (currentVehicleId.HasValue && currentVehicleId.Value != values.VehicleId)
                {
                    await using var releaseVehicleCommand = new SqlCommand(setVehicleStatusSql, connection, (SqlTransaction)transaction);
                    releaseVehicleCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "Available";
                    releaseVehicleCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = currentVehicleId.Value;
                    await releaseVehicleCommand.ExecuteNonQueryAsync();
                }

                if (values.RentalStatus is "Completed" or "Cancelled")
                {
                    await using var releaseVehicleCommand = new SqlCommand(setVehicleStatusSql, connection, (SqlTransaction)transaction);
                    releaseVehicleCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "Available";
                    releaseVehicleCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
                    await releaseVehicleCommand.ExecuteNonQueryAsync();
                }
                else
                {
                    await using var occupyVehicleCommand = new SqlCommand(setVehicleStatusSql, connection, (SqlTransaction)transaction);
                    occupyVehicleCommand.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = "Rented";
                    occupyVehicleCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = values.VehicleId;
                    await occupyVehicleCommand.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                await LoadAvailableVehiclesAsync();
                await LoadRentalsAsync();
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
            MessageBox.Show(this, ex.Message, "Update Rental Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildRentalValues(out var values, requireRentalId: true))
        {
            return;
        }

        var confirmation = MessageBox.Show(this, "Delete the selected rental and related payment details?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        const string getVehicleSql = @"
            SELECT VehicleId
            FROM RENTAL_DETAILS
            WHERE RentalId = @RentalId;";

        const string deleteDetailsSql = "DELETE FROM RENTAL_DETAILS WHERE RentalId = @RentalId;";
        const string deleteRentalSql = "DELETE FROM RENTAL WHERE RentalId = @RentalId;";
        const string deletePaymentSql = "DELETE FROM PAYMENT WHERE PaymentId = @PaymentId;";
        const string setVehicleAvailableSql = "UPDATE VEHICLE SET Status = 'Available' WHERE VehicleId = @VehicleId;";

        try
        {
            await using var connection = new SqlConnection(DBConnection.ConnectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                int? vehicleId = null;
                await using (var vehicleCommand = new SqlCommand(getVehicleSql, connection, (SqlTransaction)transaction))
                {
                    vehicleCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = values.RentalId!.Value;
                    await using var reader = await vehicleCommand.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        vehicleId = reader["VehicleId"] == DBNull.Value ? null : reader.GetInt32(0);
                    }
                }

                await using (var detailsCommand = new SqlCommand(deleteDetailsSql, connection, (SqlTransaction)transaction))
                {
                    detailsCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = values.RentalId!.Value;
                    await detailsCommand.ExecuteNonQueryAsync();
                }

                await using (var rentalCommand = new SqlCommand(deleteRentalSql, connection, (SqlTransaction)transaction))
                {
                    rentalCommand.Parameters.Add("@RentalId", SqlDbType.Int).Value = values.RentalId!.Value;
                    await rentalCommand.ExecuteNonQueryAsync();
                }

                await using (var paymentCommand = new SqlCommand(deletePaymentSql, connection, (SqlTransaction)transaction))
                {
                    paymentCommand.Parameters.Add("@PaymentId", SqlDbType.Int).Value = values.PaymentId!.Value;
                    await paymentCommand.ExecuteNonQueryAsync();
                }

                if (vehicleId.HasValue)
                {
                    await using var vehicleStatusCommand = new SqlCommand(setVehicleAvailableSql, connection, (SqlTransaction)transaction);
                    vehicleStatusCommand.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId.Value;
                    await vehicleStatusCommand.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                await LoadAvailableVehiclesAsync();
                await LoadRentalsAsync();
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
            MessageBox.Show(this, ex.Message, "Delete Rental Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
        rentalGridView.ClearSelection();
    }

    private void ClearFields()
    {
        loadingSelection = true;
        rentalIdTextBox.Clear();
        paymentIdTextBox.Clear();
        paymentAmountTextBox.Clear();
        customerComboBox.SelectedIndex = -1;
        vehicleComboBox.SelectedIndex = -1;
        rentalStatusComboBox.SelectedIndex = 0;
        paymentStatusComboBox.SelectedIndex = 1;
        startDatePicker.Value = DateTime.Today;
        endDatePicker.Value = DateTime.Today;
        loadingSelection = false;
    }

    private bool TryBuildRentalValues(out RentalValues values, bool requireRentalId)
    {
        values = default;

        if (customerComboBox.SelectedValue is null || vehicleComboBox.SelectedValue is null)
        {
            MessageBox.Show(this, "Select a customer and an available vehicle.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (string.IsNullOrWhiteSpace(paymentAmountTextBox.Text) ||
            rentalStatusComboBox.SelectedItem is null ||
            paymentStatusComboBox.SelectedItem is null)
        {
            MessageBox.Show(this, "Fill in the rental and payment fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (!decimal.TryParse(paymentAmountTextBox.Text, out var paymentAmount))
        {
            MessageBox.Show(this, "Payment amount must be numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        int? rentalId = null;
        if (requireRentalId)
        {
            if (!int.TryParse(rentalIdTextBox.Text, out var parsedRentalId))
            {
                MessageBox.Show(this, "Select a rental first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            rentalId = parsedRentalId;
        }

        int? paymentId = null;
        if (int.TryParse(paymentIdTextBox.Text, out var parsedPaymentId))
        {
            paymentId = parsedPaymentId;
        }
        else if (requireRentalId)
        {
            MessageBox.Show(this, "The selected rental is missing a PaymentId.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        values = new RentalValues
        {
            RentalId = rentalId,
            PaymentId = paymentId,
            SSN = customerComboBox.SelectedValue.ToString()!,
            VehicleId = Convert.ToInt32(vehicleComboBox.SelectedValue),
            StartDate = startDatePicker.Value.Date,
            EndDate = endDatePicker.Value.Date,
            RentalStatus = rentalStatusComboBox.SelectedItem.ToString()!,
            PaymentDate = paymentDatePicker.Value.Date,
            PaymentAmount = paymentAmount,
            PaymentStatus = paymentStatusComboBox.SelectedItem.ToString()!,
        };

        return true;
    }

    private readonly record struct RentalValues
    {
        public int? RentalId { get; init; }
        public int? PaymentId { get; init; }
        public string SSN { get; init; }
        public int VehicleId { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public string RentalStatus { get; init; }
        public DateTime PaymentDate { get; init; }
        public decimal PaymentAmount { get; init; }
        public string PaymentStatus { get; init; }
    }
}