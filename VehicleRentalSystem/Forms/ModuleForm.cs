namespace VehicleRentalSystem;

public class ModuleForm : Form
{
    public ModuleForm(string title, string description)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(760, 480);

        var titleLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 72,
            Text = title,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(24, 0, 24, 0),
        };

        var descriptionLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 64,
            Text = description,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(71, 85, 105),
            Padding = new Padding(24, 0, 24, 0),
        };

        var placeholderPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
        };

        var placeholderCard = new Panel
        {
            Dock = DockStyle.Top,
            Height = 120,
            BackColor = Color.White,
            Padding = new Padding(20),
        };

        placeholderCard.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Text = "This module window is ready for ADO.NET data entry, grids, and SQL Server operations.",
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(51, 65, 85),
            TextAlign = ContentAlignment.MiddleLeft,
        });

        placeholderPanel.Controls.Add(placeholderCard);
        Controls.Add(placeholderPanel);
        Controls.Add(descriptionLabel);
        Controls.Add(titleLabel);
    }
}