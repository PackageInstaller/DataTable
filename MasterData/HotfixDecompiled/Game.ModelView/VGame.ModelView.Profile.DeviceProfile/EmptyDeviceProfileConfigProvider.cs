namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class EmptyDeviceProfileConfigProvider : IDeviceProfileConfigProvider
	{
		public DeviceProfileConfig GetConfig()
		{
			return DeviceProfileConfig.Empty;
		}
	}
}
