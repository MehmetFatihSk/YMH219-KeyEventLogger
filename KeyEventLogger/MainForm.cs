using KeyEventLogger.Logging;

namespace KeyEventLogger;

/// <summary>
/// Uygulamanin ana penceresi olusturuldu.
/// Tus olaylari yalnizca bu pencere odaktayken KeyPreview ile yakalanir.
/// </summary>
public class MainForm : Form
{
    private readonly KeyEventRecorder _recorder = new();
    private readonly LogFileWriter _fileWriter = new();

    private readonly ToolStrip _toolStrip = new();
    private readonly ToolStripButton _startButton = new("Başlat (F5)");
    private readonly ToolStripButton _stopButton = new("Durdur (F6)");
    private readonly ToolStripButton _clearButton = new("Temizle");
    private readonly ToolStripButton _saveButton = new("Kaydet (.txt)");
    private readonly ToolStripButton _keyUpButton = new("KeyUp olaylarını da kaydet") { CheckOnClick = true };

    private readonly Panel _indicatorPanel = new();
    private readonly Label _indicatorLabel = new();
    private readonly Panel _indicatorLamp = new();

    private readonly ListView _logList = new();
    private readonly Label _totalLabel = new();
    private readonly ListBox _topKeysList = new();
    private readonly DateTimePicker _fromPicker = new();
    private readonly DateTimePicker _toPicker = new();
    private readonly Button _applyFilterButton = new();
    private readonly Button _removeFilterButton = new();
    private readonly TextBox _typingBox = new();

    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    private bool _filterActive;

    public MainForm()
    {
        BuildLayout();
        RegisterEvents();
        UpdateRecordingIndicator();
        UpdateStatistics();
    }

    /// <summary>
    /// Form uzerindeki kontroller olusturuldu ve yerlestirildi.
    /// </summary>
    private void BuildLayout()
    {
        Text = "YMH219 - Key Event Logger (Eğitsel)";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600);
        Size = new Size(1000, 680);
        KeyPreview = true;

        // Arac cubugu butonlari odak almadigi icin klavye olaylari engellenmedi.
        _toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        _toolStrip.ImageScalingSize = new Size(16, 16);
        _toolStrip.Items.AddRange(new ToolStripItem[]
        {
            _startButton, _stopButton, new ToolStripSeparator(),
            _clearButton, _saveButton, new ToolStripSeparator(), _keyUpButton
        });

        BuildIndicator();

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            FixedPanel = FixedPanel.Panel2,
            SplitterWidth = 6
        };

        BuildLogList();
        split.Panel1.Controls.Add(_logList);
        split.Panel1.Padding = new Padding(8, 8, 0, 8);
        split.Panel2.Controls.Add(BuildSidePanel());
        split.Panel2.Padding = new Padding(0, 8, 8, 8);

        var typingGroup = new GroupBox
        {
            Text = "Yazma Alanı (bu pencere aktifken basılan tuşlar kaydedilir)",
            Dock = DockStyle.Bottom,
            Height = 90,
            Padding = new Padding(8)
        };
        _typingBox.Dock = DockStyle.Fill;
        _typingBox.Multiline = true;
        _typingBox.AcceptsTab = true;
        _typingBox.AcceptsReturn = true;
        _typingBox.ScrollBars = ScrollBars.Vertical;
        _typingBox.Font = new Font("Consolas", 11);
        typingGroup.Controls.Add(_typingBox);

        _statusLabel.Spring = true;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusStrip.Items.Add(_statusLabel);

        Controls.Add(split);
        Controls.Add(typingGroup);
        Controls.Add(_indicatorPanel);
        Controls.Add(_toolStrip);
        Controls.Add(_statusStrip);

        Shown += (_, _) =>
        {
            split.SplitterDistance = Math.Max(300, split.Width - 300);
            _typingBox.Focus();
        };
    }

    /// <summary>
    /// Kayit durumunu gosteren renkli gosterge olusturuldu.
    /// </summary>
    private void BuildIndicator()
    {
        _indicatorPanel.Dock = DockStyle.Top;
        _indicatorPanel.Height = 44;
        _indicatorPanel.Padding = new Padding(12, 8, 12, 8);

        _indicatorLamp.Size = new Size(26, 26);
        _indicatorLamp.Location = new Point(12, 9);
        _indicatorLamp.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(_recorder.IsRecording ? Color.LimeGreen : Color.Firebrick);
            e.Graphics.FillEllipse(brush, 2, 2, 21, 21);
            e.Graphics.DrawEllipse(Pens.White, 2, 2, 21, 21);
        };

        _indicatorLabel.AutoSize = true;
        _indicatorLabel.Location = new Point(48, 11);
        _indicatorLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _indicatorLabel.ForeColor = Color.White;

        _indicatorPanel.Controls.Add(_indicatorLamp);
        _indicatorPanel.Controls.Add(_indicatorLabel);
    }

    /// <summary>
    /// Kayitlarin listelenecegi ListView sutunlari tanimlandi.
    /// </summary>
    private void BuildLogList()
    {
        _logList.Dock = DockStyle.Fill;
        _logList.View = View.Details;
        _logList.FullRowSelect = true;
        _logList.GridLines = true;
        _logList.HideSelection = false;
        _logList.Font = new Font("Segoe UI", 10);
        _logList.Columns.Add("Zaman", 120);
        _logList.Columns.Add("Olay", 90);
        _logList.Columns.Add("Tuş", 140);
        _logList.Columns.Add("Kod", 60, HorizontalAlignment.Right);
        _logList.Columns.Add("Değiştirici", 120);
    }

    /// <summary>
    /// Istatistik ve filtre bolumlerini iceren yan panel olusturuldu.
    /// </summary>
    private Control BuildSidePanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));

        var statsGroup = new GroupBox { Text = "İstatistik", Dock = DockStyle.Fill, Padding = new Padding(8) };
        _totalLabel.Dock = DockStyle.Top;
        _totalLabel.Height = 28;
        _totalLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        var topTitle = new Label { Text = "En sık kullanılan tuşlar:", Dock = DockStyle.Top, Height = 22 };
        _topKeysList.Dock = DockStyle.Fill;
        _topKeysList.Font = new Font("Consolas", 10);
        _topKeysList.IntegralHeight = false;
        statsGroup.Controls.Add(_topKeysList);
        statsGroup.Controls.Add(topTitle);
        statsGroup.Controls.Add(_totalLabel);

        var filterGroup = new GroupBox { Text = "Saat Aralığına Göre Filtre", Dock = DockStyle.Fill };
        var fromLabel = new Label { Text = "Başlangıç:", Location = new Point(12, 30), AutoSize = true };
        var toLabel = new Label { Text = "Bitiş:", Location = new Point(12, 64), AutoSize = true };
        ConfigureTimePicker(_fromPicker, new Point(95, 26), DateTime.Today);
        ConfigureTimePicker(_toPicker, new Point(95, 60), DateTime.Today.AddDays(1).AddSeconds(-1));

        _applyFilterButton.Text = "Filtrele";
        _applyFilterButton.Location = new Point(12, 104);
        _applyFilterButton.Size = new Size(110, 32);
        _removeFilterButton.Text = "Filtreyi Kaldır";
        _removeFilterButton.Location = new Point(130, 104);
        _removeFilterButton.Size = new Size(120, 32);

        filterGroup.Controls.AddRange(new Control[]
        {
            fromLabel, toLabel, _fromPicker, _toPicker, _applyFilterButton, _removeFilterButton
        });

        panel.Controls.Add(statsGroup, 0, 0);
        panel.Controls.Add(filterGroup, 0, 1);
        return panel;
    }

    private static void ConfigureTimePicker(DateTimePicker picker, Point location, DateTime value)
    {
        picker.Format = DateTimePickerFormat.Time;
        picker.ShowUpDown = true;
        picker.Location = location;
        picker.Width = 155;
        picker.Value = value;
    }

    /// <summary>
    /// Olay baglantilari tek bir yerde yapildi.
    /// </summary>
    private void RegisterEvents()
    {
        KeyDown += MainForm_KeyDown;
        KeyUp += (_, e) => _recorder.Record(KeyEventKind.KeyUp, e.KeyCode, e.Modifiers);

        _startButton.Click += (_, _) => _recorder.Start();
        _stopButton.Click += (_, _) => _recorder.Stop();
        _clearButton.Click += ClearButton_Click;
        _saveButton.Click += SaveButton_Click;
        _keyUpButton.CheckedChanged += (_, _) => _recorder.IncludeKeyUp = _keyUpButton.Checked;
        _applyFilterButton.Click += ApplyFilterButton_Click;
        _removeFilterButton.Click += RemoveFilterButton_Click;

        _recorder.EntryAdded += Recorder_EntryAdded;
        _recorder.RecordingStateChanged += (_, _) => UpdateRecordingIndicator();
        _recorder.Cleared += (_, _) =>
        {
            _logList.Items.Clear();
            UpdateStatistics();
        };

        // Odak arac cubugunda kaldiginda yazma alanina geri verildi.
        _toolStrip.ItemClicked += (_, _) => BeginInvoke(() => _typingBox.Focus());
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        _recorder.Record(KeyEventKind.KeyDown, e.KeyCode, e.Modifiers);

        // Baslat ve Durdur islemleri icin kisayol tuslari tanimlandi.
        if (e.KeyCode == Keys.F5)
        {
            _recorder.Start();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.F6)
        {
            _recorder.Stop();
            e.Handled = true;
        }
    }

    private void Recorder_EntryAdded(object? sender, KeyLogEntry entry)
    {
        // Filtre aktifken yalnizca aralik icindeki yeni kayitlar listeye eklendi.
        if (!_filterActive || IsInFilterRange(entry))
        {
            AddEntryToList(entry);
        }

        UpdateStatistics();
    }

    private void AddEntryToList(KeyLogEntry entry)
    {
        var item = new ListViewItem(entry.Time.ToString("HH:mm:ss.fff"));
        item.SubItems.Add(entry.KindText);
        item.SubItems.Add(entry.KeyName);
        item.SubItems.Add(entry.KeyCode.ToString());
        item.SubItems.Add(entry.Modifiers);
        item.ForeColor = entry.Kind == KeyEventKind.KeyDown ? Color.Black : Color.DimGray;

        _logList.Items.Add(item);
        item.EnsureVisible();
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        if (_recorder.Entries.Count == 0)
        {
            return;
        }

        DialogResult answer = MessageBox.Show(this,
            "Ekrandaki tüm kayıtlar silinecek. Devam edilsin mi?",
            "Kayıtları Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            _recorder.Clear();
            _statusLabel.Text = "Kayıtlar temizlendi.";
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        List<KeyLogEntry> entries = GetVisibleEntries().ToList();
        if (entries.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek kayıt bulunamadı.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları Kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"key-log-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _fileWriter.Write(dialog.FileName, entries);
            _statusLabel.Text = $"{entries.Count} kayıt dosyaya yazıldı: {dialog.FileName}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Dosya hatalari uygulama kapatilmadan kullaniciya bildirildi.
            MessageBox.Show(this, "Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyFilterButton_Click(object? sender, EventArgs e)
    {
        if (_fromPicker.Value.TimeOfDay > _toPicker.Value.TimeOfDay)
        {
            MessageBox.Show(this, "Başlangıç saati bitiş saatinden büyük olamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _filterActive = true;
        RefreshList();
        _statusLabel.Text = $"Filtre uygulandı: {_fromPicker.Value:HH:mm:ss} - {_toPicker.Value:HH:mm:ss}";
    }

    private void RemoveFilterButton_Click(object? sender, EventArgs e)
    {
        _filterActive = false;
        RefreshList();
        _statusLabel.Text = "Filtre kaldırıldı.";
    }

    private bool IsInFilterRange(KeyLogEntry entry)
    {
        TimeSpan time = entry.Time.TimeOfDay;
        return time >= _fromPicker.Value.TimeOfDay && time <= _toPicker.Value.TimeOfDay;
    }

    private IEnumerable<KeyLogEntry> GetVisibleEntries() =>
        _filterActive
            ? _recorder.Filter(_fromPicker.Value.TimeOfDay, _toPicker.Value.TimeOfDay)
            : _recorder.Entries;

    /// <summary>
    /// Liste, filtre durumuna gore yeniden dolduruldu.
    /// </summary>
    private void RefreshList()
    {
        _logList.BeginUpdate();
        _logList.Items.Clear();
        foreach (KeyLogEntry entry in GetVisibleEntries())
        {
            AddEntryToList(entry);
        }
        _logList.EndUpdate();
    }

    /// <summary>
    /// Kayit gostergesi ve buton durumlari guncellendi.
    /// </summary>
    private void UpdateRecordingIndicator()
    {
        bool recording = _recorder.IsRecording;

        _indicatorPanel.BackColor = recording ? Color.FromArgb(22, 101, 52) : Color.FromArgb(127, 29, 29);
        _indicatorLabel.Text = recording
            ? $"KAYIT AKTİF  (başlangıç: {_recorder.StartedAt:HH:mm:ss})"
            : "KAYIT DURDURULDU";
        _indicatorLamp.Invalidate();

        _startButton.Enabled = !recording;
        _stopButton.Enabled = recording;
        _statusLabel.Text = recording
            ? "Kayıt başlatıldı. Tuşlar yalnızca bu pencere aktifken kaydedilir."
            : "Kayıt durduruldu.";
    }

    /// <summary>
    /// Toplam tus sayisi ve en sik kullanilan tuslar listesi guncellendi.
    /// </summary>
    private void UpdateStatistics()
    {
        _totalLabel.Text = $"Toplam tuş basımı: {_recorder.TotalKeyDownCount}";

        _topKeysList.BeginUpdate();
        _topKeysList.Items.Clear();
        int rank = 1;
        foreach (KeyValuePair<string, int> pair in _recorder.GetTopKeys(10))
        {
            _topKeysList.Items.Add($"{rank,2}. {pair.Key,-14} {pair.Value,5}");
            rank++;
        }
        _topKeysList.EndUpdate();
    }
}
