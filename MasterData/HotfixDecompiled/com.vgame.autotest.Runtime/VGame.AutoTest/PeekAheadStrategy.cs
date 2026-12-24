namespace VGame.AutoTest
{
	internal sealed class PeekAheadStrategy : ReplayStrategyBase
	{
		public override string Name => "peek-ahead";

		public override int Priority => 60;

		public override ReplayPhase Phases => ReplayPhase.OnMiss;

		public PeekAheadStrategy(IReplayDriver driver)
			: base(driver)
		{
		}

		public override bool CanHandle(in ReplayContext ctx)
		{
			if (IsCriticalDialogueChoice(ctx.Event, ctx.TargetPath))
			{
				return false;
			}
			float peekAheadSeconds = Driver.PeekAheadSeconds;
			if (peekAheadSeconds > 0f && ctx.StuckSeconds >= peekAheadSeconds)
			{
				return Driver.CanProbeAhead();
			}
			return false;
		}

		private static bool IsCriticalDialogueChoice(RecordedEvent evt, string targetPath)
		{
			if (evt?.Tags != null)
			{
				for (int i = 0; i < evt.Tags.Count; i++)
				{
					if (evt.Tags[i] == "critical-dialogue-choice")
					{
						return true;
					}
				}
			}
			return AutoTestProjectHooks.IsDialogueChoicePath(targetPath);
		}

		public override StrategyResult Execute(in ReplayContext ctx)
		{
			if (!Driver.TryProbeAhead())
			{
				return StrategyResult.NotApplicable;
			}
			Driver.ResumePlaying();
			return StrategyResult.HandledAdvance;
		}
	}
}
