using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace VehicleRentalSystem;

public static class CyberpunkTheme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#080C10");
    public static readonly Color Surface = ColorTranslator.FromHtml("#0D1117");
    public static readonly Color SurfaceAlt = ColorTranslator.FromHtml("#080C10");
    public static readonly Color Primary = ColorTranslator.FromHtml("#A0C4FF");
    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#E8EDF2");
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#3A4A5A");
    public static readonly Color BorderColor = ColorTranslator.FromHtml("#1A2A3A");
    public static readonly Color ActiveBorder = ColorTranslator.FromHtml("#A0C4FF");
    public static readonly Color Success = ColorTranslator.FromHtml("#00FF9F");
    public static readonly Color Warning = ColorTranslator.FromHtml("#FFB800");
    public static readonly Color Danger = ColorTranslator.FromHtml("#FF6B6B");
    public static readonly Color SuccessBg = Color.FromArgb(0x18, 0x00, 0xFF, 0x9F);
    public static readonly Color WarningBg = Color.FromArgb(0x18, 0xFF, 0xB8, 0x00);
    public static readonly Color DangerBg = Color.FromArgb(0x18, 0xFF, 0x6B, 0x6B);
    public static readonly Color Accent = ActiveBorder;
    public static readonly Color Secondary = Danger;
    private static readonly Color GridHoverColor = BlendColors(Surface, ActiveBorder, 0.40f);

    private static readonly Dictionary<Control, PaintEventHandler> NeonPaintHandlers = new();
    private static readonly Dictionary<Button, EventHandler> ButtonEnterHandlers = new();
    private static readonly Dictionary<Button, EventHandler> ButtonLeaveHandlers = new();
    private static readonly Dictionary<DataGridView, DataGridViewCellEventHandler> GridMouseEnterHandlers = new();
    private static readonly Dictionary<DataGridView, DataGridViewCellEventHandler> GridMouseLeaveHandlers = new();
    private static readonly Dictionary<DataGridView, DataGridViewCellFormattingEventHandler> GridStatusFormatHandlers = new();

    public static void ApplyModuleFormTheme(Form form, TextBox? searchTextBox = null, DataGridView? filterGrid = null)
    {
        if (form is null)
        {
            throw new ArgumentNullException(nameof(form));
        }

        ApplyFormStyle(form);
        form.FormBorderStyle = FormBorderStyle.None;
        form.BackColor = Background;

        ApplyControlThemeRecursive(form);

        if (searchTextBox is not null)
        {
            EnhanceSearchBar(searchTextBox);

            if (filterGrid is not null)
            {
                AttachRealtimeFilter(searchTextBox, filterGrid);
            }
        }
    }

    public static void ApplyButtonStyle(Button btn, string type)
    {
        if (btn is null)
        {
            throw new ArgumentNullException(nameof(btn));
        }

        string normalized = (type ?? string.Empty).Trim().ToLowerInvariant();

        Color backColor;
        Color foreColor;
        Color borderColor = BorderColor;
        int borderSize = 0;

        switch (normalized)
        {
            case "danger":
                backColor = Danger;
                foreColor = Color.White;
                break;
            case "success":
                backColor = ColorTranslator.FromHtml("#1A3A2A");
                foreColor = Success;
                borderColor = Success;
                borderSize = 1;
                break;
            case "ghost":
                backColor = Surface;
                foreColor = TextSecondary;
                borderColor = BorderColor;
                borderSize = 1;
                break;
            case "primary":
            default:
                backColor = Primary;
                foreColor = Background;
                break;
        }

        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = borderSize;
        btn.FlatAppearance.BorderColor = borderColor;
        btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
        btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
        btn.BackColor = backColor;
        btn.ForeColor = foreColor;
        btn.UseVisualStyleBackColor = false;
        btn.Cursor = Cursors.Hand;
        btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btn.Height = 38;

        if (ButtonEnterHandlers.TryGetValue(btn, out EventHandler? oldEnter))
        {
            btn.MouseEnter -= oldEnter;
        }

        if (ButtonLeaveHandlers.TryGetValue(btn, out EventHandler? oldLeave))
        {
            btn.MouseLeave -= oldLeave;
        }

        EventHandler onEnter = (_, _) => { btn.BackColor = Lighten(backColor, 0.10f); };
        EventHandler onLeave = (_, _) => { btn.BackColor = backColor; };

        ButtonEnterHandlers[btn] = onEnter;
        ButtonLeaveHandlers[btn] = onLeave;

        btn.MouseEnter += onEnter;
        btn.MouseLeave += onLeave;
    }

    public static void ApplyDataGridStyle(DataGridView dgv)
    {
        if (dgv is null)
        {
            throw new ArgumentNullException(nameof(dgv));
        }

        dgv.BackgroundColor = Background;
        dgv.BorderStyle = BorderStyle.None;
        dgv.GridColor = BorderColor;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
        dgv.ColumnHeadersHeight = 32;
        dgv.RowTemplate.Height = 28;

        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Background;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Primary;
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Background;
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Primary;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

        dgv.DefaultCellStyle.BackColor = Surface;
        dgv.DefaultCellStyle.ForeColor = TextPrimary;
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0x22, 0xA0, 0xC4, 0xFF);
        dgv.DefaultCellStyle.SelectionForeColor = Primary;
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Regular);

        dgv.RowsDefaultCellStyle.BackColor = Surface;
        dgv.RowsDefaultCellStyle.ForeColor = TextPrimary;
        dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0x22, 0xA0, 0xC4, 0xFF);
        dgv.RowsDefaultCellStyle.SelectionForeColor = Primary;

        dgv.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;
        dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
        dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0x22, 0xA0, 0xC4, 0xFF);
        dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Primary;

        if (GridMouseEnterHandlers.TryGetValue(dgv, out DataGridViewCellEventHandler? existingEnter))
        {
            dgv.CellMouseEnter -= existingEnter;
        }

        if (GridMouseLeaveHandlers.TryGetValue(dgv, out DataGridViewCellEventHandler? existingLeave))
        {
            dgv.CellMouseLeave -= existingLeave;
        }

        if (GridStatusFormatHandlers.TryGetValue(dgv, out DataGridViewCellFormattingEventHandler? existingFormat))
        {
            dgv.CellFormatting -= existingFormat;
        }

        DataGridViewCellEventHandler onMouseEnter = (_, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgv.Rows.Count)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = GridHoverColor;
            }
        };

        DataGridViewCellEventHandler onMouseLeave = (_, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgv.Rows.Count)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ? Surface : SurfaceAlt;
            }
        };

        DataGridViewCellFormattingEventHandler onCellFormatting = (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewColumn column = dgv.Columns[e.ColumnIndex];
            if (!column.Name.Equals("Status", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string value = Convert.ToString(e.Value, CultureInfo.InvariantCulture) ?? string.Empty;
            DataGridViewCellStyle style = e.CellStyle ?? new DataGridViewCellStyle();
            if (value.Equals("Available", StringComparison.OrdinalIgnoreCase)
                || value.Equals("Paid", StringComparison.OrdinalIgnoreCase)
                || value.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                style.ForeColor = Success;
                style.BackColor = SuccessBg;
                e.CellStyle = style;
                return;
            }

            if (value.Equals("Rented", StringComparison.OrdinalIgnoreCase)
                || value.Equals("Pending", StringComparison.OrdinalIgnoreCase)
                || value.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                style.ForeColor = Warning;
                style.BackColor = WarningBg;
                e.CellStyle = style;
                return;
            }

            if (value.Equals("Cancelled", StringComparison.OrdinalIgnoreCase)
                || value.Equals("Failed", StringComparison.OrdinalIgnoreCase))
            {
                style.ForeColor = Danger;
                style.BackColor = DangerBg;
                e.CellStyle = style;
            }
        };

        GridMouseEnterHandlers[dgv] = onMouseEnter;
        GridMouseLeaveHandlers[dgv] = onMouseLeave;
        GridStatusFormatHandlers[dgv] = onCellFormatting;

        dgv.CellMouseEnter += onMouseEnter;
        dgv.CellMouseLeave += onMouseLeave;
        dgv.CellFormatting += onCellFormatting;
    }

    public static void StyleTextBox(TextBox txt)
    {
        if (txt is null)
        {
            throw new ArgumentNullException(nameof(txt));
        }

        txt.BackColor = Surface;
        txt.ForeColor = TextPrimary;
        txt.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        txt.BorderStyle = BorderStyle.Fixed3D;
    }

    public static void ApplyTextBoxStyle(TextBox txt) => StyleTextBox(txt);

    public static void ApplyFormStyle(Form form)
    {
        if (form is null)
        {
            throw new ArgumentNullException(nameof(form));
        }

        form.BackColor = Background;
        form.ForeColor = TextPrimary;
        form.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
    }

    public static void StyleLabel(Label lbl, string type)
    {
        if (lbl is null)
        {
            throw new ArgumentNullException(nameof(lbl));
        }

        string normalized = (type ?? string.Empty).Trim().ToLowerInvariant();

        switch (normalized)
        {
            case "header":
                lbl.ForeColor = Primary;
                lbl.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                break;
            case "title":
                lbl.ForeColor = Primary;
                lbl.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
                break;
            case "field":
            default:
                lbl.ForeColor = TextSecondary;
                lbl.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
                string fieldText = FormatLabelText(lbl.Text);
                string icon = ResolveLabelIcon(fieldText);
                if (!string.IsNullOrEmpty(icon) && !StartsWithKnownIcon(fieldText))
                {
                    lbl.Text = $"{icon} {fieldText}";
                }
                else
                {
                    lbl.Text = fieldText;
                }
                break;
        }
    }

    public static void StyleComboBox(ComboBox cmb)
    {
        if (cmb is null)
        {
            throw new ArgumentNullException(nameof(cmb));
        }

        cmb.BackColor = Surface;
        cmb.ForeColor = TextPrimary;
        cmb.FlatStyle = FlatStyle.Flat;
        cmb.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
    }

    public static void ApplyComboBoxStyle(ComboBox comboBox) => StyleComboBox(comboBox);

    public static void AttachRealtimeFilter(TextBox searchTextBox, DataGridView dgv)
    {
        if (searchTextBox is null)
        {
            throw new ArgumentNullException(nameof(searchTextBox));
        }

        if (dgv is null)
        {
            throw new ArgumentNullException(nameof(dgv));
        }

        searchTextBox.TextChanged += (_, _) => ApplyGridFilter(searchTextBox.Text, dgv);
    }

    public static void DrawNeonBorder(Control control, Color neonColor)
    {
        if (control is null)
        {
            throw new ArgumentNullException(nameof(control));
        }

        if (NeonPaintHandlers.TryGetValue(control, out PaintEventHandler? existing))
        {
            control.Paint -= existing;
        }

        PaintEventHandler paintHandler = (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle outer = new(1, 1, Math.Max(1, control.Width - 3), Math.Max(1, control.Height - 3));
            Rectangle inner = new(2, 2, Math.Max(1, control.Width - 5), Math.Max(1, control.Height - 5));

            using Pen glow = new(Color.FromArgb(80, neonColor), 4);
            using Pen border = new(neonColor, 2);

            e.Graphics.DrawRectangle(glow, outer);
            e.Graphics.DrawRectangle(border, inner);
        };

        NeonPaintHandlers[control] = paintHandler;
        control.Paint += paintHandler;
        control.Invalidate();
    }

    public static string GetUnicodeIcon(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        return key.Trim().ToLowerInvariant() switch
        {
            "vehicle" => "🚗",
            "customer" => "👤",
            "rental" => "📋",
            "employee" => "👷",
            "store" => "🏪",
            "supplier" => "📦",
            "add" => "➕",
            "edit" => "✏️",
            "delete" => "🗑️",
            "search" => "🔍",
            "save" => "💾",
            "clear" => "✖",
            "refresh" => "🔄",
            "exit" => "⏻",
            "damage" => "⚠️",
            "payment" => "💳",
            "location" => "📍",
            _ => string.Empty
        };
    }

    private static void ApplyControlThemeRecursive(Control parent)
    {
        foreach (Control control in parent.Controls.Cast<Control>().ToArray())
        {
            switch (control)
            {
                case Panel panel:
                    if (panel.Tag is not "CyberpunkBorderPanel" && panel.BackColor == Color.White)
                    {
                        panel.BackColor = Surface;
                    }
                    break;

                case GroupBox groupBox:
                    StyleSectionGroupBox(groupBox);
                    break;

                case Label label:
                    StyleLabel(label, label.Tag is "CyberpunkSectionHeader" ? "header" : label.Font.Size >= 20f ? "title" : label.Font.Size >= 14f ? "title" : "field");
                    break;

                case TextBox textBox:
                    StyleTextBox(textBox);
                    break;

                case ComboBox comboBox:
                    StyleComboBox(comboBox);
                    break;

                case DateTimePicker picker:
                    ApplyDateTimePickerStyle(picker);
                    break;

                case Button button:
                    StyleActionButton(button);
                    break;

                case DataGridView dataGrid:
                    ApplyDataGridStyle(dataGrid);
                    break;
            }

            ApplyControlThemeRecursive(control);
        }
    }

    private static void StyleSectionGroupBox(GroupBox groupBox)
    {
        groupBox.BackColor = Surface;
        groupBox.ForeColor = TextPrimary;

        if (Equals(groupBox.Tag, "CyberpunkSectionStyled"))
        {
            return;
        }

        string sectionTitle = groupBox.Text;
        groupBox.Text = string.Empty;
        groupBox.Padding = new Padding(12, 34, 12, 12);

        Label header = new()
        {
            Text = sectionTitle,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Primary,
            AutoSize = true,
            Location = new Point(10, 8),
            Tag = "CyberpunkSectionHeader"
        };

        Panel underline = new()
        {
            Height = 1,
            Left = 10,
            Top = 30,
            Width = Math.Max(120, groupBox.ClientSize.Width - 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = BorderColor,
            Tag = "CyberpunkSectionUnderline"
        };

        groupBox.Controls.Add(header);
        groupBox.Controls.Add(underline);
        header.BringToFront();
        underline.BringToFront();
        groupBox.Tag = "CyberpunkSectionStyled";
    }

    private static void ApplyDateTimePickerStyle(DateTimePicker picker)
    {
        picker.BackColor = Surface;
        picker.ForeColor = TextPrimary;
        picker.CalendarMonthBackground = Surface;
        picker.CalendarForeColor = TextPrimary;
        picker.CalendarTitleBackColor = Surface;
        picker.CalendarTitleForeColor = Primary;
        picker.CalendarTrailingForeColor = TextSecondary;
        picker.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
    }

    private static void StyleActionButton(Button button)
    {
        string normalized = button.Text.ToLowerInvariant();

        if (normalized.Contains("delete", StringComparison.OrdinalIgnoreCase))
        {
            button.Text = NormalizeButtonText(button.Text, "🗑️", "Delete");
            ApplyButtonStyle(button, "danger");
            return;
        }

        if (normalized.Contains("clear", StringComparison.OrdinalIgnoreCase))
        {
            button.Text = NormalizeButtonText(button.Text, "✖", "Clear");
            ApplyButtonStyle(button, "ghost");
            return;
        }

        if (normalized.Contains("search", StringComparison.OrdinalIgnoreCase))
        {
            button.Text = NormalizeButtonText(button.Text, "🔍", "Search");
            ApplyButtonStyle(button, "primary");
            return;
        }

        if (normalized.Contains("update", StringComparison.OrdinalIgnoreCase) || normalized.Contains("edit", StringComparison.OrdinalIgnoreCase))
        {
            button.Text = NormalizeButtonText(button.Text, "✏️", "Update");
            ApplyButtonStyle(button, "success");
            return;
        }

        if (normalized.Contains("save", StringComparison.OrdinalIgnoreCase))
        {
            button.Text = NormalizeButtonText(button.Text, "💾", "Save");
            ApplyButtonStyle(button, "primary");
            return;
        }

        if (normalized.Contains("add", StringComparison.OrdinalIgnoreCase) || normalized.Contains("create", StringComparison.OrdinalIgnoreCase))
        {
            button.Text = NormalizeButtonText(button.Text, "➕", "Add");
            ApplyButtonStyle(button, "primary");
            return;
        }

        ApplyButtonStyle(button, "ghost");
    }

    private static string NormalizeButtonText(string text, string icon, string verb)
    {
        string cleaned = text.Trim();
        if (cleaned.StartsWith(icon, StringComparison.Ordinal))
        {
            return cleaned;
        }

        string[] segments = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0)
        {
            return $"{icon} {verb}";
        }

        if (segments[0].Equals("add", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("create", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("update", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("delete", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("clear", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("search", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("save", StringComparison.OrdinalIgnoreCase)
            || segments[0].Equals("edit", StringComparison.OrdinalIgnoreCase))
        {
            string suffix = string.Join(" ", segments.Skip(1));
            return string.IsNullOrWhiteSpace(suffix) ? $"{icon} {verb}" : $"{icon} {verb} {suffix}";
        }

        return $"{icon} {cleaned}";
    }

    private static void EnhanceSearchBar(TextBox searchTextBox)
    {
        ApplyTextBoxStyle(searchTextBox);
        searchTextBox.BorderStyle = BorderStyle.None;

        if (searchTextBox.Parent is not Panel parentPanel)
        {
            return;
        }

        parentPanel.BackColor = Surface;

        bool hasIcon = parentPanel.Controls.OfType<Label>().Any(l => Equals(l.Tag, "CyberpunkSearchIcon"));
        if (!hasIcon)
        {
            Label iconLabel = new()
            {
                Tag = "CyberpunkSearchIcon",
                Text = "🔍",
                Dock = DockStyle.Left,
                Width = 32,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Primary
            };

            parentPanel.Controls.Add(iconLabel);
            parentPanel.Controls.SetChildIndex(iconLabel, 0);
        }
    }

    private static void ApplyGridFilter(string searchText, DataGridView dgv)
    {
        string term = (searchText ?? string.Empty).Trim();

        if (dgv.DataSource is BindingSource bindingSource && bindingSource.DataSource is DataTable dataTable)
        {
            ApplyDataTableFilter(dataTable.DefaultView, term);
            return;
        }

        if (dgv.DataSource is DataTable dt)
        {
            ApplyDataTableFilter(dt.DefaultView, term);
            return;
        }

        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            bool isMatch = string.IsNullOrWhiteSpace(term)
                || row.Cells.Cast<DataGridViewCell>()
                    .Any(cell => (Convert.ToString(cell.Value, CultureInfo.InvariantCulture) ?? string.Empty)
                        .Contains(term, StringComparison.OrdinalIgnoreCase));

            try
            {
                row.Visible = isMatch;
            }
            catch
            {
                return;
            }
        }
    }

    private static void ApplyDataTableFilter(DataView view, string term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            view.RowFilter = string.Empty;
            return;
        }

        string escaped = term.Replace("'", "''");
        DataTable? table = view.Table;
        if (table is null)
        {
            return;
        }

        List<string> clauses = table.Columns
            .Cast<DataColumn>()
            .Where(c => c.DataType == typeof(string))
            .Select(c => $"Convert([{c.ColumnName}], 'System.String') LIKE '%{escaped}%'")
            .ToList();

        view.RowFilter = clauses.Count > 0 ? string.Join(" OR ", clauses) : string.Empty;
    }

    private static bool StartsWithKnownIcon(string value)
    {
        string[] icons = { "🚗", "📍", "💰", "👤", "📦", "💳", "⚠️", "🔍", "🏪", "🧾", "📅", "🆔", "🔢", "🧩", "🏷️" };
        return icons.Any(icon => value.StartsWith(icon, StringComparison.Ordinal));
    }

    private static string ResolveLabelIcon(string text)
    {
        string normalized = text.ToLowerInvariant();

        if (normalized.Contains("vehicle")) return "🚗";
        if (normalized.Contains("customer") || normalized.Contains("employee") || normalized.Contains("name") || normalized.Contains("ssn") || normalized.Contains("manager")) return "👤";
        if (normalized.Contains("supplier")) return "📦";
        if (normalized.Contains("location") || normalized.Contains("origin") || normalized.Contains("city") || normalized.Contains("district") || normalized.Contains("street")) return "📍";
        if (normalized.Contains("rate") || normalized.Contains("salary") || normalized.Contains("amount") || normalized.Contains("price")) return "💰";
        if (normalized.Contains("payment")) return "💳";
        if (normalized.Contains("status")) return "⚠️";
        if (normalized.Contains("date") || normalized.Contains("birth")) return "📅";
        if (normalized.Contains("id")) return "🆔";
        if (normalized.Contains("type") || normalized.Contains("family")) return "🧩";
        if (normalized.Contains("search")) return "🔍";

        return string.Empty;
    }

    private static string FormatLabelText(string text)
    {
        string formatted = text.Replace("_", " ");
        formatted = System.Text.RegularExpressions.Regex.Replace(formatted, "([a-z])([A-Z])", "$1 $2");
        formatted = System.Text.RegularExpressions.Regex.Replace(formatted, @"\s+", " ").Trim();
        return formatted;
    }

    private static Color Lighten(Color color, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        int r = color.R + (int)((255 - color.R) * amount);
        int g = color.G + (int)((255 - color.G) * amount);
        int b = color.B + (int)((255 - color.B) * amount);
        return Color.FromArgb(r, g, b);
    }

    private static Color BlendColors(Color baseColor, Color blendColor, float blendFactor)
    {
        blendFactor = Math.Clamp(blendFactor, 0f, 1f);
        int r = (int)(baseColor.R + ((blendColor.R - baseColor.R) * blendFactor));
        int g = (int)(baseColor.G + ((blendColor.G - baseColor.G) * blendFactor));
        int b = (int)(baseColor.B + ((blendColor.B - baseColor.B) * blendFactor));
        return Color.FromArgb(r, g, b);
    }
}
