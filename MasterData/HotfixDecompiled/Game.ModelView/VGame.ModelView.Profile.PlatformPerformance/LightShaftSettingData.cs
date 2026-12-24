namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct LightShaftSettingData(bool enable = true)
	{
		public bool enable = enable;

		public SampleQuality sampleQuality = (SampleQuality)(1);
	}
}
