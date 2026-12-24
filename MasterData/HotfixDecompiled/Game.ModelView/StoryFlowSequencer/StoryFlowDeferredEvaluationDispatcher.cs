namespace StoryFlowSequencer
{
	public static class StoryFlowDeferredEvaluationDispatcher
	{
		private static readonly HashSet<IStoryFlowDeferredEvaluationSource> PendingSources = new HashSet<IStoryFlowDeferredEvaluationSource>();

		private static readonly List<IStoryFlowDeferredEvaluationSource> PendingSourceBuffer = new List<IStoryFlowDeferredEvaluationSource>();

		private static int _evaluationBatchVersion;

		public static bool hasPendingEvaluations => ((HashSet<IStoryFlowDeferredEvaluationSource>)(PendingSources)).Count > ExprUtility.Multiply((-1691519837), (0));

		public static int currentBatchVersion => _evaluationBatchVersion;

		public static void RequestEvaluation(IStoryFlowDeferredEvaluationSource source)
		{
			if (source != null)
			{
				switch (0)
				{
				}
				((HashSet<IStoryFlowDeferredEvaluationSource>)(PendingSources)).Add((IStoryFlowDeferredEvaluationSource)(source));
			}
		}

		public static void CancelEvaluation(IStoryFlowDeferredEvaluationSource source)
		{
			if (source != null)
			{
				switch (0)
				{
				}
				((HashSet<IStoryFlowDeferredEvaluationSource>)(PendingSources)).Remove((IStoryFlowDeferredEvaluationSource)(source));
			}
		}

		public static void FlushPendingEvaluations()
		{
			int num = 1;
			int num2 = default;
			IStoryFlowDeferredEvaluationSource storyFlowDeferredEvaluationSource = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					IStoryFlowDeferredEvaluationSource storyFlowDeferredEvaluationSource2 = PendingSourceBuffer[num2];
					if (storyFlowDeferredEvaluationSource2 == null)
					{
						storyFlowDeferredEvaluationSource = storyFlowDeferredEvaluationSource2;
						num = 6;
					}
					else
					{
						storyFlowDeferredEvaluationSource = storyFlowDeferredEvaluationSource2;
						num = 0;
					}
					break;
				}
				case 2:
					PendingSourceBuffer.Clear();
					PendingSourceBuffer.AddRange(PendingSources);
					((HashSet<IStoryFlowDeferredEvaluationSource>)(PendingSources)).Clear();
					_evaluationBatchVersion += 1;
					num2 = 0;
					goto IL_0116;
				case 6:
					num = 4;
					break;
				default:
					if (((HashSet<IStoryFlowDeferredEvaluationSource>)(PendingSources)).Count <= 0)
					{
						return;
					}
					num = 2;
					break;
				case 7:
					num = ((num2 >= PendingSourceBuffer.Count) ? 3 : 5);
					break;
				case 0:
					((IStoryFlowDeferredEvaluationSource)(storyFlowDeferredEvaluationSource)).FlushDeferredEvaluation();
					goto case 6;
				case 4:
					num2 += 1;
					goto IL_0116;
				case 3:
					{
						PendingSourceBuffer.Clear();
						return;
					}
					IL_0116:
					num = 7;
					break;
				}
			}
		}
	}
}
