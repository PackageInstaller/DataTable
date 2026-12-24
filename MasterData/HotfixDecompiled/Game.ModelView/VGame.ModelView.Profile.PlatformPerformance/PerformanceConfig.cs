namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class PerformanceConfig
	{
		public SerializableDictionary<string, PerfSingleConfig> Configs = new SerializableDictionary<string, PerfSingleConfig>();

		public PerformanceConfig()
		{
			Configs = new SerializableDictionary<string, PerfSingleConfig>();
			((SerializableDictionaryBase<string, PerfSingleConfig, PerfSingleConfig>)(Configs)).Add((string)("Default"), (PerfSingleConfig)(new PerfSingleConfig()));
		}
	}
}
