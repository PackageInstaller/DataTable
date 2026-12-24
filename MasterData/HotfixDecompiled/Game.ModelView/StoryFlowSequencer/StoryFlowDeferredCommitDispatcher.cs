namespace StoryFlowSequencer
{
	public static class StoryFlowDeferredCommitDispatcher
	{
		private static readonly HashSet<IStoryFlowDeferredCommitTarget> PendingTargets = new HashSet<IStoryFlowDeferredCommitTarget>();

		private static readonly List<IStoryFlowDeferredCommitTarget> PendingTargetBuffer = new List<IStoryFlowDeferredCommitTarget>();

		private static int _commitVersion;

		public static bool hasPendingCommits => ((HashSet<IStoryFlowDeferredCommitTarget>)(PendingTargets)).Count > 0;

		public static void RequestCommit(IStoryFlowDeferredCommitTarget target)
		{
			if (target != null)
			{
				switch (0)
				{
				}
				((HashSet<IStoryFlowDeferredCommitTarget>)(PendingTargets)).Add((IStoryFlowDeferredCommitTarget)(target));
			}
		}

		public static void CancelCommit(IStoryFlowDeferredCommitTarget target)
		{
			if (target != null)
			{
				switch (0)
				{
				}
				((HashSet<IStoryFlowDeferredCommitTarget>)(PendingTargets)).Remove((IStoryFlowDeferredCommitTarget)(target));
			}
		}

		public static void FlushPendingCommits()
		{
			int num = 5;
			int num2 = default;
			IStoryFlowDeferredCommitTarget storyFlowDeferredCommitTarget = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 >= PendingTargetBuffer.Count) ? 6 : 1);
					break;
				case 4:
					num = 2;
					break;
				case 0:
					PendingTargetBuffer.Clear();
					PendingTargetBuffer.AddRange(PendingTargets);
					((HashSet<IStoryFlowDeferredCommitTarget>)(PendingTargets)).Clear();
					_commitVersion += 1;
					num2 = 0;
					goto IL_00f8;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f8;
				case 1:
				{
					IStoryFlowDeferredCommitTarget storyFlowDeferredCommitTarget2 = PendingTargetBuffer[num2];
					if (storyFlowDeferredCommitTarget2 == null)
					{
						storyFlowDeferredCommitTarget = storyFlowDeferredCommitTarget2;
						num = 4;
					}
					else
					{
						storyFlowDeferredCommitTarget = storyFlowDeferredCommitTarget2;
						num = 3;
					}
					break;
				}
				case 3:
					((IStoryFlowDeferredCommitTarget)(storyFlowDeferredCommitTarget)).CommitDeferredFrame((_commitVersion));
					goto case 4;
				default:
					if (((HashSet<IStoryFlowDeferredCommitTarget>)(PendingTargets)).Count <= 0)
					{
						return;
					}
					num = 0;
					break;
				case 6:
					{
						PendingTargetBuffer.Clear();
						return;
					}
					IL_00f8:
					num = 7;
					break;
				}
			}
		}
	}
}
