using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using PlayMusicReceiver.Models;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;
using Windows.Media.Control;

namespace PlayMusicReceiver;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<BluetoothDeviceItem> _devices = new();
    private GlobalSystemMediaTransportControlsSessionManager? _manager;
    private GlobalSystemMediaTransportControlsSession? _session;

    public MainWindow()
    {
        InitializeComponent();
        DevicesList.ItemsSource = _devices;
        Loaded += async (_, _) =>
        {
            await InitializeMediaControlsAsync();
            await LoadBluetoothDevicesAsync();
        };
    }

    private async Task InitializeMediaControlsAsync()
    {
        try
        {
            _manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
            _manager.CurrentSessionChanged += async (_, _) =>
                await Dispatcher.InvokeAsync(RefreshSessionAsync);
            await RefreshSessionAsync();
        }
        catch
        {
            ControlMessage.Text = "Windows media-session access is unavailable.";
        }
    }

    private async Task RefreshSessionAsync()
    {
        if (_manager is null) return;
        _session = _manager.GetCurrentSession();
        if (_session is null)
        {
            SongTitle.Text = "Waiting for a media session";
            ArtistName.Text = "Connect a supported music source";
            AlbumName.Text = "Album information will appear here";
            return;
        }

        var info = await _session.TryGetMediaPropertiesAsync();
        SongTitle.Text = string.IsNullOrWhiteSpace(info.Title) ? "Unknown title" : info.Title;
        ArtistName.Text = string.IsNullOrWhiteSpace(info.Artist) ? "Unknown artist" : info.Artist;
        AlbumName.Text = string.IsNullOrWhiteSpace(info.AlbumTitle) ? "Unknown album" : info.AlbumTitle;
    }

    private async void RefreshDevices_Click(object sender, RoutedEventArgs e)
    {
        await LoadBluetoothDevicesAsync();
    }

    private async Task LoadBluetoothDevicesAsync()
    {
        PairButton.IsEnabled = false;
        BluetoothMessage.Text = "กำลังค้นหาอุปกรณ์ Bluetooth...";
        try
        {
            // Enumerate paired and currently discoverable, unpaired classic Bluetooth devices.
            var pairedSelector = BluetoothDevice.GetDeviceSelectorFromPairingState(true);
            var unpairedSelector = BluetoothDevice.GetDeviceSelectorFromPairingState(false);

            var pairedTask = DeviceInformation.FindAllAsync(pairedSelector).AsTask();
            var unpairedTask = DeviceInformation.FindAllAsync(unpairedSelector).AsTask();
            await Task.WhenAll(pairedTask, unpairedTask);

            var all = pairedTask.Result.Concat(unpairedTask.Result)
                .GroupBy(d => d.Id)
                .Select(g => g.First())
                .OrderByDescending(d => d.Pairing.IsPaired)
                .ThenBy(d => d.Name)
                .ToList();

            _devices.Clear();
            foreach (var device in all)
                _devices.Add(new BluetoothDeviceItem(device));

            BluetoothMessage.Text = all.Count == 0
                ? "ยังไม่พบอุปกรณ์ เปิด Bluetooth และตั้งโทรศัพท์เป็นโหมดค้นพบได้ แล้วกดค้นหาอีกครั้ง"
                : $"พบอุปกรณ์ {all.Count} รายการ เลือกโทรศัพท์ที่ต้องการ";
            ConnectionStatus.Text = "DEVICE SCAN COMPLETE";
        }
        catch (Exception ex)
        {
            BluetoothMessage.Text = "ค้นหาไม่สำเร็จ: " + ex.Message;
        }
    }

    private void DevicesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        PairButton.IsEnabled = DevicesList.SelectedItem is BluetoothDeviceItem;
    }

    private async void Pair_Click(object sender, RoutedEventArgs e)
    {
        if (DevicesList.SelectedItem is not BluetoothDeviceItem selected) return;

        PairButton.IsEnabled = false;
        try
        {
            if (selected.IsPaired)
            {
                BluetoothMessage.Text = "อุปกรณ์นี้จับคู่กับ Windows แล้ว หากยังไม่ส่งเสียง ให้ตรวจสอบการเชื่อมต่อ Audio ใน Windows";
                ConnectionStatus.Text = "DEVICE ALREADY PAIRED";
            }
            else
            {
                BluetoothMessage.Text = $"กำลังส่งคำขอจับคู่กับ {selected.Name}...";
                var result = await selected.Device.Pairing.PairAsync();
                BluetoothMessage.Text = result.Status == DevicePairingResultStatus.Paired
                    ? $"จับคู่ {selected.Name} สำเร็จ"
                    : $"ผลการจับคู่: {result.Status}";
                ConnectionStatus.Text = result.Status == DevicePairingResultStatus.Paired
                    ? "PAIRED" : "PAIRING RESULT";
            }
        }
        catch (Exception ex)
        {
            BluetoothMessage.Text = "จับคู่ไม่สำเร็จ: " + ex.Message;
        }
        finally
        {
            await LoadBluetoothDevicesAsync();
        }
    }

    private async void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not null) await _session.TryTogglePlayPauseAsync();
    }

    private async void Previous_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not null) await _session.TrySkipPreviousAsync();
    }

    private async void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not null) await _session.TrySkipNextAsync();
    }
}
