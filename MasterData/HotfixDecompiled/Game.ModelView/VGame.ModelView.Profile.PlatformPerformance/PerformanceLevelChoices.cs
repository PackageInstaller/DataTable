namespace VGame.ModelView.Profile.PlatformPerformance
{
	public struct PerformanceLevelChoices
	{
		public PerformanceType type;

		public string showName;

		public string cnName;

		public bool metaResolved;

		public PerformanceLevel minLevel;

		public PerformanceLevel maxLevel;

		public List<PerformanceLevelOption> options;

		public bool hasCurrent;

		public PerformanceLevel currentLevel;

		public static PerformanceLevelChoices Empty(PerformanceType type)
		{
			return new PerformanceLevelChoices
			{
				type = type,
				showName = type.ToString(),
				cnName = PerformanceTypeUtil.GetDescription((PerformanceType)((int)type)),
				metaResolved = ((byte)(0) != 0),
				minLevel = (PerformanceLevel)(0),
				maxLevel = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				options = new List<PerformanceLevelOption>(0),
				hasCurrent = ((byte)(0) != 0),
				currentLevel = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0))
			};
		}
	}
}
