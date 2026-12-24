namespace VGame.AutoTest
{
	internal sealed class SendDrainStrategy : ReplayStrategyBase
	{
		public override string Name => "send-drain";

		public override int Priority => 20;

		public override ReplayPhase Phases => ReplayPhase.BeforeInject | ReplayPhase.OnMiss;

		public SendDrainStrategy(IReplayDriver driver)
			: base(driver)
		{
		}

		public override bool CanHandle(in ReplayContext ctx)
		{
			return ctx.Action == "ui_click";
		}

		public override StrategyResult Execute(in ReplayContext ctx)
		{
			if (!Driver.TryStartChatDrain(ctx.Event))
			{
				return StrategyResult.NotApplicable;
			}
			Driver.ResumePlaying();
			return StrategyResult.HandledYieldFrame;
		}
	}
}
