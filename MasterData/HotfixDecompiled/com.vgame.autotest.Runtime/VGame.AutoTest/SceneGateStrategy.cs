namespace VGame.AutoTest
{
	internal sealed class SceneGateStrategy : ReplayStrategyBase
	{
		public override string Name => "scene-gate";

		public override int Priority => 10;

		public override ReplayPhase Phases => ReplayPhase.BeforeInject | ReplayPhase.OnMiss;

		public SceneGateStrategy(IReplayDriver driver)
			: base(driver)
		{
		}

		public override bool CanHandle(in ReplayContext ctx)
		{
			bool alreadyFailed;
			return Driver.NeedsScene(ctx.Event, out alreadyFailed);
		}

		public override StrategyResult Execute(in ReplayContext ctx)
		{
			if (!Driver.NeedsScene(ctx.Event, out var alreadyFailed))
			{
				return StrategyResult.NotApplicable;
			}
			if (alreadyFailed)
			{
				Driver.SkipCurrentEvent("scene-cascade", null);
				Driver.ResumePlaying();
				return StrategyResult.HandledAdvance;
			}
			Driver.BeginSceneWait(ctx.Event);
			AutoTestLog.Info("Waiting for scene: " + ctx.Event.SceneName);
			return StrategyResult.HandledYieldFrame;
		}
	}
}
