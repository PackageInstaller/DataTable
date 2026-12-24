namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SSRRSettingData(bool enable = true)
	{
		public bool enable = enable;

		public RaytracingPreset quality = (RaytracingPreset)(40);
	}
}
