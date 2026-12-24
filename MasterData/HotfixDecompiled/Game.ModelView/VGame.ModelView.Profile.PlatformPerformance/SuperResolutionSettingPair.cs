namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SuperResolutionSettingPair : ISettingPair<SuperResolutionSettingData>
	{
		public PerformanceLevel level;

		public SuperResolutionSettingData data;

		PerformanceLevel ISettingPair<SuperResolutionSettingData>.Level => level;

		SuperResolutionSettingData ISettingPair<SuperResolutionSettingData>.Data => data;
	}
}
