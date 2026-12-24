namespace VGame.ModelView.Profile.PlatformPerformance
{
	public interface IQualityProfileStore
	{
		int GetGrade();

		void SetGrade(int grade);

		bool HasAnyDetail();

		bool TryGetDetail(string name, out int level, out string configJson);

		void SetDetailLevel(string name, int level);

		void SetDetailConfig(string name, string configJson);

		void ClearDetailConfig(string name);

		void Save();
	}
}
