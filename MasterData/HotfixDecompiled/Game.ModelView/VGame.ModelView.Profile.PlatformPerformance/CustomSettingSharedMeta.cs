namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class CustomSettingSharedMeta
	{
		public PerformanceType type;

		public string cnName = string.Empty;

		public List<LevelDescPair> levelDescriptions = new List<LevelDescPair>();
	}
}
