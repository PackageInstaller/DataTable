namespace DeviceBattery
{
	public interface IDeviceBatteryEventListener
	{
		void UpdateBatteryEvent(EDeviceThermalStatus thermalStatus, bool isCharging, bool shouldNotic = false);
	}
}
