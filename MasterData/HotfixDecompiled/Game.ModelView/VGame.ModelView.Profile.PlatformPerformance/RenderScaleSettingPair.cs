namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct RenderScaleSettingPair : ISettingPair<RenderScaleSettingData>
	{
		public PerformanceLevel level;

		public RenderScaleSettingData data;

		PerformanceLevel ISettingPair<RenderScaleSettingData>.Level => level;

		RenderScaleSettingData ISettingPair<RenderScaleSettingData>.Data => data;
	}
}
