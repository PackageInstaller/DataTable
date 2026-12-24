namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct ResolutionSettingData(bool enable = true)
	{
		public bool enable = enable;

		public ResolutionMode mode = (ResolutionMode)(0);

		public ResolutionQuality quality = (ResolutionQuality)(0);
	}
}
