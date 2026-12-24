namespace VGame.AutoTest
{
	public static class ReplayStrategyRegistry
	{
		private static readonly List<IReplayStrategy> s_strategies = new List<IReplayStrategy>(8);

		private static bool s_sorted;

		public static IReadOnlyList<IReplayStrategy> All
		{
			get
			{
				EnsureSorted();
				return s_strategies;
			}
		}

		public static void Register(IReplayStrategy strategy)
		{
			if (strategy != null && !string.IsNullOrEmpty(strategy.Name))
			{
				Unregister(strategy.Name);
				s_strategies.Add(strategy);
				s_sorted = false;
			}
		}

		public static bool Unregister(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			for (int i = 0; i < s_strategies.Count; i++)
			{
				if (s_strategies[i] != null && s_strategies[i].Name == name)
				{
					s_strategies.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		public static void Clear()
		{
			s_strategies.Clear();
			s_sorted = true;
		}

		public static StrategyResult Run(in ReplayContext ctx, out string handledBy)
		{
			handledBy = null;
			EnsureSorted();
			for (int i = 0; i < s_strategies.Count; i++)
			{
				IReplayStrategy replayStrategy = s_strategies[i];
				if (replayStrategy == null || (replayStrategy.Phases & ctx.Phase) == 0)
				{
					continue;
				}
				try
				{
					if (replayStrategy.CanHandle(in ctx))
					{
						StrategyResult strategyResult = replayStrategy.Execute(in ctx);
						if (strategyResult != StrategyResult.NotApplicable)
						{
							handledBy = replayStrategy.Name;
							return strategyResult;
						}
					}
				}
				catch (Exception ex)
				{
					AutoTestLog.Warn("Strategy '" + replayStrategy.Name + "' threw, skipping it: " + ex.Message);
				}
			}
			return StrategyResult.NotApplicable;
		}

		private static void EnsureSorted()
		{
			if (!s_sorted)
			{
				s_strategies.Sort((IReplayStrategy a, IReplayStrategy b) =>
				{
					int num = a?.Priority ?? int.MaxValue;
					int value = b?.Priority ?? int.MaxValue;
					return num.CompareTo(value);
				});
				s_sorted = true;
			}
		}
	}
}
