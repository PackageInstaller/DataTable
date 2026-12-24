namespace StoryFlowSequencer
{
	internal static class StoryFlowTimelineStateKeyUtility
	{
		public unsafe static bool HasSharedClipIdentity<TFrom, TTo>(IList<TFrom> from, IList<TTo> to) where TFrom : IStoryFlowClipIdentified where TTo : IStoryFlowClipIdentified
		{
			if (from == null || to == null)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			for (int num = 0; num < from.Count; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				StoryFlowClipIdentity clipIdentity = from[num].clipIdentity;
				if (((StoryFlowClipIdentity*)((nint)(&clipIdentity)))->isValid)
				{
					for (int i = 0; i < to.Count; i += 1)
					{
						if ((clipIdentity) == (to[i].clipIdentity))
						{
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
				}
			}
			return (byte)(0) != 0;
		}

		public unsafe static void CopyClipKeys<TState>(IList<TState> states, List<StoryFlowClipIdentity> results) where TState : IStoryFlowClipIdentified
		{
			if (results == null)
			{
				return;
			}
			results.Clear();
			if (states == null)
			{
				return;
			}
			for (int i = 0; i < states.Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				StoryFlowClipIdentity clipIdentity = states[i].clipIdentity;
				if (((StoryFlowClipIdentity*)((nint)(&clipIdentity)))->isValid)
				{
					results.Add(clipIdentity);
				}
			}
		}
	}
}
