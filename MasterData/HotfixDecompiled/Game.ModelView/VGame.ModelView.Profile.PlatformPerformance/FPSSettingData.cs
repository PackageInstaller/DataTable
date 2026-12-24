namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct FPSSettingData(bool enable = true, TargetFPS fps = TargetFPS.FPS_60)
	{
		public bool enable = enable;

		public TargetFPS fps = fps;
	}
}
