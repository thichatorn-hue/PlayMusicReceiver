using System.ComponentModel;
using System.Runtime.CompilerServices;
using Windows.Devices.Enumeration;

namespace PlayMusicReceiver.Models;

public sealed class BluetoothDeviceItem : INotifyPropertyChanged
{
    private bool _isPaired;
    private string _stateLabel = string.Empty;

    public DeviceInformation Device { get; }
    
    public string Name => string.IsNullOrWhiteSpace(Device.Name) ? "Unknown Bluetooth device" : Device.Name;
    
    public bool IsPaired
    {
        get => _isPaired;
        set
        {
            if (_isPaired != value)
            {
                _isPaired = value;
                OnPropertyChanged();
                UpdateStateLabel();
            }
        }
    }

    public string StateLabel
    {
        get => _stateLabel;
        private set
        {
            if (_stateLabel != value)
            {
                _stateLabel = value;
                OnPropertyChanged();
            }
        }
    }

    public BluetoothDeviceItem(DeviceInformation device)
    {
        Device = device;
        _isPaired = device.Pairing.IsPaired;
        UpdateStateLabel();
    }

    // อัปเดตข้อความสถานะให้ชัดเจน ป้องกันกล่องสีขาวว่างใน WPF UI
    public void UpdateStateLabel()
    {
        StateLabel = IsPaired ? "จับคู่แล้ว • Paired" : "อุปกรณ์ใกล้เคียง • ยังไม่ได้จับคู่";
    }

    // ฟังก์ชันสำหรับเรียกอัปเดตสถานะการจับคู่สดๆ จากระบบ Windows
    public void RefreshPairingState()
    {
        IsPaired = Device.Pairing.IsPaired;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
