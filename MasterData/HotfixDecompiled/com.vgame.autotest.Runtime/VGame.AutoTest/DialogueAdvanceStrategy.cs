namespace VGame.AutoTest
{
	internal sealed class DialogueAdvanceStrategy : ReplayStrategyBase
	{
		public override string Name => "dialogue-advance";

		public override int Priority => 30;

		public override ReplayPhase Phases => ReplayPhase.OnMiss;

		public DialogueAdvanceStrategy(IReplayDriver driver)
			: base(driver)
		{
		}

		public override bool CanHandle(in ReplayContext ctx)
		{
			string targetPath = ctx.TargetPath;
			if (string.IsNullOrEmpty(targetPath) || targetPath.IndexOf(AutoTestProjectHooks.DialogueOptionMarker, StringComparison.Ordinal) < 0)
			{
				return HasDrainTag(ctx.Event);
			}
			return true;
		}

		private static bool HasDrainTag(RecordedEvent evt)
		{
			if (evt?.Tags == null)
			{
				return false;
			}
			for (int i = 0; i < evt.Tags.Count; i++)
			{
				if (evt.Tags[i] == "allow-dialogue-drain")
				{
					return true;
				}
			}
			return false;
		}

		public override StrategyResult Execute(in ReplayContext ctx)
		{
			if (!Driver.TryNudgeDialogue(ctx.Event))
			{
				return StrategyResult.NotApplicable;
			}
			Driver.DeferNextAttempt();
			return StrategyResult.HandledYieldFrame;
		}
	}
}
