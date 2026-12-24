namespace VGame.AutoTest
{
	internal sealed class RetryTimeoutStrategy : ReplayStrategyBase
	{
		public override string Name => "retry-timeout";

		public override int Priority => 90;

		public override ReplayPhase Phases => ReplayPhase.OnMiss;

		public RetryTimeoutStrategy(IReplayDriver driver)
			: base(driver)
		{
		}

		public override bool CanHandle(in ReplayContext ctx)
		{
			float retryWindowSeconds = Driver.RetryWindowSeconds;
			if (retryWindowSeconds > 0f)
			{
				return ctx.StuckSeconds > retryWindowSeconds;
			}
			return false;
		}

		public override StrategyResult Execute(in ReplayContext ctx)
		{
			if (Driver.TryPauseForInspection(ctx.Event))
			{
				return StrategyResult.HandledYieldFrame;
			}
			AutoTestLog.Error("Retry timeout for event: " + EventReplayer.Describe(ctx.Event));
			Driver.SkipCurrentEvent("retry-timeout", $"Retry timeout after {ctx.AttemptCount} attempts: {EventReplayer.Describe(ctx.Event)}");
			Driver.ResumePlaying();
			return StrategyResult.HandledAdvance;
		}
	}
}
