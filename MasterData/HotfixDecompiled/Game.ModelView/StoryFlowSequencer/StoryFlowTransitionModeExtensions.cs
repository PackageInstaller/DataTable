namespace StoryFlowSequencer
{
	public static class StoryFlowTransitionModeExtensions
	{
		public static bool StartsNewTransition(this StoryFlowTransitionMode mode)
		{
			return mode == (StoryFlowTransitionMode)2;
		}

		public static bool CancelsTransition(this StoryFlowTransitionMode mode)
		{
			return mode == (StoryFlowTransitionMode)(1);
		}

		public static bool IsContinuous(this StoryFlowTransitionMode mode)
		{
			return mode == (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0));
		}
	}
}
