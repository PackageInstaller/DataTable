namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct AOFusionFeatureSettingData(bool enable = true)
	{
		public bool enable = enable;

		public bool donwsample = (byte)(1) != 0;

		public bool gtaoUseTemporalFilter = (byte)(0) != 0;

		public AOFusionSettings.GTAOQuality gtaoQuality = (AOFusionSettings.GTAOQuality)3;
	}
}
