namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class PerformanceLevelConfig
	{
		public SerializableDictionary<string, PerformanceLevel> FeatureConfigs = new SerializableDictionary<string, PerformanceLevel>();
	}
}
