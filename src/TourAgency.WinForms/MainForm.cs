using System.ComponentModel;
using TourAgency.WinForms.Data;
using TourAgency.WinForms.Services;

namespace TourAgency.WinForms;

public sealed class MainForm : Form
{
    private readonly string _connectionString;
    private readonly ComboBox _tourComboBox = new();
    private readonly DateTimePicker _desiredDatePicker = new();
    private readonly TextBox _fullNameTextBox = new();
    private readonly NumericUpDown _ageUpDown = new();
    private readonly TextBox _passportTextBox = new();
    private readonly TextBox _internationalPassportTextBox = new();
    private readonly Button _createRequestButton = new();
    private readonly Button _loadRequestsButton = new();
    private readonly Button _exportButton = new();
    private readonly DataGridView _requestsGrid = new();
    private readonly Label _statusLabel = new();

    private readonly BindingList<TourRequestDto> _requests = new();

    public MainForm(string connectionString)
    {
        _connectionString = connectionString;
        Text = "Турфирма - Оформление заявок";
        Width = 1180;
        Height = 730;
        StartPosition = FormStartPosition.CenterScreen;

        InitializeLayout();
    }

    private void InitializeLayout()
    {
        var formPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 4,
            Padding = new Padding(10)
        };
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
        formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        AddLabeledControl(formPanel, 0, "Тур:", _tourComboBox);
        AddLabeledControl(formPanel, 1, "Желаемая дата:", _desiredDatePicker);
        AddLabeledControl(formPanel, 2, "ФИО клиента:", _fullNameTextBox);
        AddLabeledControl(formPanel, 3, "Возраст:", _ageUpDown);
        AddLabeledControl(formPanel, 4, "Паспорт (серия/номер):", _passportTextBox);
        AddLabeledControl(formPanel, 5, "Загранпаспорт:", _internationalPassportTextBox);

        _desiredDatePicker.Format = DateTimePickerFormat.Short;
        _ageUpDown.Minimum = 0;
        _ageUpDown.Maximum = 120;
        _ageUpDown.Value = 18;

        _createRequestButton.Text = "Оформить заявку";
        _createRequestButton.Width = 180;
        _createRequestButton.Click += CreateRequestButton_Click;

        _loadRequestsButton.Text = "Показать заявки по туру";
        _loadRequestsButton.Width = 220;
        _loadRequestsButton.Click += LoadRequestsButton_Click;

        _exportButton.Text = "Экспорт в TXT";
        _exportButton.Width = 140;
        _exportButton.Click += ExportButton_Click;

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(10)
        };
        buttonPanel.Controls.Add(_createRequestButton);
        buttonPanel.Controls.Add(_loadRequestsButton);
        buttonPanel.Controls.Add(_exportButton);

        _requestsGrid.Dock = DockStyle.Fill;
        _requestsGrid.AutoGenerateColumns = true;
        _requestsGrid.DataSource = _requests;
        _requestsGrid.ReadOnly = true;

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 28;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.Padding = new Padding(10, 0, 0, 0);
        _statusLabel.Text = "Готово.";

        Controls.Add(_requestsGrid);
        Controls.Add(buttonPanel);
        Controls.Add(formPanel);
        Controls.Add(_statusLabel);
    }

    private static void AddLabeledControl(TableLayoutPanel panel, int fieldIndex, string labelText, Control control)
    {
        var rowIndex = fieldIndex / 2;
        var isLeftSide = fieldIndex % 2 == 0;
        var labelColumn = isLeftSide ? 0 : 2;
        var controlColumn = isLeftSide ? 1 : 3;

        if (panel.RowCount <= rowIndex)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowCount = rowIndex + 1;
        }

        var label = new Label
        {
            Text = labelText,
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 0)
        };

        control.Dock = DockStyle.Fill;
        panel.Controls.Add(label, labelColumn, rowIndex);
        panel.Controls.Add(control, controlColumn, rowIndex);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        await using var context = new TourAgencyContext(_connectionString);
        await context.Database.EnsureCreatedAsync();
        await context.SeedReferenceDataAsync();

        var tours = context.Tours
            .OrderBy(t => t.TourName)
            .Select(t => new TourItem(t.TourId, $"{t.TourName} ({t.StartDate:dd.MM.yyyy})"))
            .ToList();

        _tourComboBox.DisplayMember = nameof(TourItem.Name);
        _tourComboBox.ValueMember = nameof(TourItem.Id);
        _tourComboBox.DataSource = tours;
    }

    private async void CreateRequestButton_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_tourComboBox.SelectedItem is not TourItem selectedTour)
            {
                SetStatus("Выберите тур.");
                return;
            }

            var fullName = _fullNameTextBox.Text.Trim();
            var passport = _passportTextBox.Text.Trim();
            var internationalPassport = _internationalPassportTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(passport))
            {
                SetStatus("Заполните обязательные поля клиента.");
                return;
            }

            await using var context = new TourAgencyContext(_connectionString);
            var service = new BookingService(context);
            var request = await service.CreateRequestAsync(
                selectedTour.Id,
                _desiredDatePicker.Value.Date,
                fullName,
                (int)_ageUpDown.Value,
                passport,
                internationalPassport);

            SetStatus($"Заявка №{request.BookingRequestId} успешно создана, статус: {request.Status}");
            await ReloadRequestsAsync(selectedTour.Id);
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка: {ex.Message}");
        }
    }

    private async void LoadRequestsButton_Click(object? sender, EventArgs e)
    {
        if (_tourComboBox.SelectedItem is not TourItem selectedTour)
        {
            SetStatus("Выберите тур.");
            return;
        }

        try
        {
            await ReloadRequestsAsync(selectedTour.Id);
            SetStatus($"Заявки по туру \"{selectedTour.Name}\" загружены.");
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка: {ex.Message}");
        }
    }

    private async void ExportButton_Click(object? sender, EventArgs e)
    {
        if (_tourComboBox.SelectedItem is not TourItem selectedTour)
        {
            SetStatus("Выберите тур.");
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Filter = "Text files (*.txt)|*.txt",
            FileName = $"tour-requests-{selectedTour.Id}-{DateTime.Now:yyyyMMddHHmmss}.txt"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            SetStatus("Экспорт отменен.");
            return;
        }

        try
        {
            await using var context = new TourAgencyContext(_connectionString);
            var service = new BookingService(context);
            await service.ExportRequestsToTextFileAsync(selectedTour.Id, saveDialog.FileName);
            SetStatus($"Экспорт выполнен: {saveDialog.FileName}");
        }
        catch (Exception ex)
        {
            SetStatus($"Ошибка экспорта: {ex.Message}");
        }
    }

    private async Task ReloadRequestsAsync(int tourId)
    {
        await using var context = new TourAgencyContext(_connectionString);
        var service = new BookingService(context);
        var list = await service.GetRequestsByTourAsync(tourId);

        _requests.Clear();
        foreach (var item in list)
        {
            _requests.Add(item);
        }
    }

    private void SetStatus(string message) => _statusLabel.Text = message;

    private sealed record TourItem(int Id, string Name);
}
