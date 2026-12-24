namespace DeviceBattery
{
	public class AndroidThermalStatusChanged : AndroidJavaProxy
	{
		public EDeviceThermalStatus ThermalStatus;

		public AndroidThermalStatusChanged()
			: base("android.os.PowerManager$OnThermalStatusChangedListener")
		{
		}

		public void onThermalStatusChanged(int status)
		{
			ThermalStatus = (EDeviceThermalStatus)status;
		}
	}
}
