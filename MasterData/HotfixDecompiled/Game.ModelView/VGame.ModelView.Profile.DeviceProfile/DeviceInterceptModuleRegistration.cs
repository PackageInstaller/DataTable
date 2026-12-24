namespace VGame.ModelView.Profile.DeviceProfile
{
	[UnityEngine.Scripting.Preserve]
	public sealed class DeviceInterceptModuleRegistration : IHotUpdateModuleRegistration
	{
		public void Register()
		{
			CfgDeviceProfileConfigProvider.RegisterInterceptReload();
			DeviceIntercept.RegisterGate();
		}
	}
}
