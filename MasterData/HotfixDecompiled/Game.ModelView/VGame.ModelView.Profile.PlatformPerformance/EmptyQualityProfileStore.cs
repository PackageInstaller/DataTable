namespace VGame.ModelView.Profile.PlatformPerformance
{
	internal sealed class EmptyQualityProfileStore : IQualityProfileStore
	{
		public int GetGrade()
		{
			return ExprUtility.Multiply((-1691519837), (0));
		}

		public void SetGrade(int grade)
		{
		}

		public bool HasAnyDetail()
		{
			return (byte)(0) != 0;
		}

		public bool TryGetDetail(string name, out int level, out string configJson)
		{
			level = 0;
			configJson = string.Empty;
			return (byte)(0) != 0;
		}

		public void SetDetailLevel(string name, int level)
		{
		}

		public void SetDetailConfig(string name, string configJson)
		{
		}

		public void ClearDetailConfig(string name)
		{
		}

		public void Save()
		{
		}
	}
}
