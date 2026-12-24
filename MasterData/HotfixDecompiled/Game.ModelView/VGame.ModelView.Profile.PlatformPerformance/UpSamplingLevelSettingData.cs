namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct UpSamplingLevelSettingData(bool enable = true)
	{
		public UpscalingFilterSelection filter = (UpscalingFilterSelection)(0);
	}
}
