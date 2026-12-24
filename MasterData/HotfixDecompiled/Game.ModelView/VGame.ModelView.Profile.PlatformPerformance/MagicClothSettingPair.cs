namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct MagicClothSettingPair : ISettingPair<MagicClothSettingData>
	{
		public PerformanceLevel level;

		public MagicClothSettingData data;

		PerformanceLevel ISettingPair<MagicClothSettingData>.Level => level;

		MagicClothSettingData ISettingPair<MagicClothSettingData>.Data => data;
	}
}
