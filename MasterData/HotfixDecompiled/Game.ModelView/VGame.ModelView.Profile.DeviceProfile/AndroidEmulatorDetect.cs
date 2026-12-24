namespace VGame.ModelView.Profile.DeviceProfile
{
	internal static class AndroidEmulatorDetect
	{
		public static bool Detect()
		{
			return PatchAndroidEmulatorDetect.Detect();
		}
	}
}
