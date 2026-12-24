namespace VGame.AutoTest
{
	internal abstract class ReplayStrategyBase : IReplayStrategy
	{
		protected readonly IReplayDriver Driver;

		public abstract string Name { get; }

		public abstract int Priority { get; }

		public abstract ReplayPhase Phases { get; }

		protected ReplayStrategyBase(IReplayDriver driver)
		{
			Driver = driver;
		}

		public abstract bool CanHandle(in ReplayContext ctx);

		public abstract StrategyResult Execute(in ReplayContext ctx);
	}
}
