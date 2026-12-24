namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct FPSSettingPair : ISettingPair<FPSSettingData>
	{
		public PerformanceLevel level;

		public FPSSettingData data;

		PerformanceLevel ISettingPair<FPSSettingData>.Level => level;

		FPSSettingData ISettingPair<FPSSettingData>.Data => data;
	}
}
