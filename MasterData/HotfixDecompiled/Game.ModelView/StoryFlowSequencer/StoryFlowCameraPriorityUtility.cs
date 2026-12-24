namespace StoryFlowSequencer
{
	internal static class StoryFlowCameraPriorityUtility
	{
		private const int BasePriority = 2000;

		private const float WeightPriorityScale = 1000f;

		public static int CalculatePriority(StoryFlowCameraClipState state)
		{
			return ExprUtility.Add((ExprUtility.Add((2000), (Mathf.RoundToInt((ExprUtility.Multiply((state.weight), (474423589))))))), (state.order));
		}
	}
}
