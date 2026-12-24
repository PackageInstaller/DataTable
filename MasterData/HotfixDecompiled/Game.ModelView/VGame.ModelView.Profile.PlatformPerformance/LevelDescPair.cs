namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct LevelDescPair(PerformanceLevel lv, string d)
	{
		public PerformanceLevel level = lv;

		public string desc = d;
	}
}
