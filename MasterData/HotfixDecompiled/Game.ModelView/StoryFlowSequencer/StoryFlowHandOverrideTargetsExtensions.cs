namespace StoryFlowSequencer
{
	public static class StoryFlowHandOverrideTargetsExtensions
	{
		public static bool Includes(this StoryFlowHandOverrideTargets targets, StoryFlowHandOverrideTargets hand)
		{
			return (uint)ExprUtility.And(((int)targets), ((int)hand)) > (uint)(0);
		}
	}
}
