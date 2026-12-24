namespace VGame.AutoTest
{
	public interface IReplayStrategy
	{
		string Name { get; }

		int Priority { get; }

		ReplayPhase Phases { get; }

		bool CanHandle(in ReplayContext ctx);

		StrategyResult Execute(in ReplayContext ctx);
	}
}
