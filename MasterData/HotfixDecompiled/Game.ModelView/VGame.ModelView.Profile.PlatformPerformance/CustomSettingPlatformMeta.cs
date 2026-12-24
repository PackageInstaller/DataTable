namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public class CustomSettingPlatformMeta
	{
		public PerformanceType type;

		public ETCPlatform platform;

		public PerformanceLevel minLevel;

		public PerformanceLevel maxLevel = (PerformanceLevel)(4);

		public List<PerformanceLevel> excludedLevels = new List<PerformanceLevel>();

		public TextIdInfo textId = new TextIdInfo(string.Empty);

		public string cnName = string.Empty;

		public List<PerformanceLevelOption> options = new List<PerformanceLevelOption>();

		public bool IsExcluded(PerformanceLevel level)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return excludedLevels.Contains(level);
				case 1:
					return (byte)(0) != 0;
				}
				num = ((excludedLevels == null) ? 1 : 2);
			}
		}

		public void SetExcluded(PerformanceLevel level, bool excluded)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!excludedLevels.Contains(level))
					{
						num = 0;
						break;
					}
					return;
				case 4:
					excludedLevels = new List<PerformanceLevel>();
					goto IL_0066;
				case 1:
					excludedLevels.Remove(level);
					return;
				default:
					if (excludedLevels == null)
					{
						num = 4;
						break;
					}
					goto IL_0066;
				case 0:
					{
						excludedLevels.Add(level);
						return;
					}
					IL_0066:
					num = ((!excluded) ? 1 : 3);
					break;
				}
			}
		}
	}
}
