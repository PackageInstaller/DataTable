namespace VGame.AutoTest
{
	internal sealed class AnimationLockGateStrategy : ReplayStrategyBase
	{
		public override string Name => "animation-lock-gate";

		public override int Priority => 28;

		public override ReplayPhase Phases => ReplayPhase.BeforeInject | ReplayPhase.OnMiss;

		public AnimationLockGateStrategy(IReplayDriver driver)
			: base(driver)
		{
		}

		public override bool CanHandle(in ReplayContext ctx)
		{
			if (ctx.Action == "ui_click")
			{
				return Driver.IsUiInputLocked();
			}
			return false;
		}

		public override StrategyResult Execute(in ReplayContext ctx)
		{
			Driver.NoteUiLockWait(ctx.Event);
			Driver.DeferNextAttempt();
			return StrategyResult.HandledYieldFrame;
		}
	}
}
