namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct AOFusionFeatureSettingPair : ISettingPair<AOFusionFeatureSettingData>
	{
		public PerformanceLevel level;

		public AOFusionFeatureSettingData data;

		PerformanceLevel ISettingPair<AOFusionFeatureSettingData>.Level => level;

		AOFusionFeatureSettingData ISettingPair<AOFusionFeatureSettingData>.Data => data;
	}
}
