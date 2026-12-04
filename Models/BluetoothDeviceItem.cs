using Windows.Devices.Enumeration;

namespace PlayMusicReceiver.Models;

public sealed class BluetoothDeviceItem
{
    public DeviceInformation Device { get; }
    public string Name => string.IsNullOrWhiteSpace(Device.Name) ? "Unknown Bluetooth device" : Device.Name;
    public bool IsPaired => Device.Pairing.IsPaired;
    public string StateLabel => IsPaired ? "จับคู่แล้ว • Paired" : "อุปกรณ์ใกล้เคียง • ยังไม่ได้จับคู่";

    public BluetoothDeviceItem(DeviceInformation device) => Device = device;
}
