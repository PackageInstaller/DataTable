namespace VGame.ModelView.Profile.PlatformPerformance
{
	public interface ISettingPair<TData>
	{
		PerformanceLevel Level { get; }

		TData Data { get; }
	}
}
