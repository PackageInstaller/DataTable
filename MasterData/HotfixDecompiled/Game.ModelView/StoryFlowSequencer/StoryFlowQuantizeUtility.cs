namespace StoryFlowSequencer
{
	public static class StoryFlowQuantizeUtility
	{
		private const float ThousandthsPerUnit = 1000f;

		public static int ToThousandths(float value)
		{
			return Mathf.RoundToInt((ExprUtility.Multiply((value), (474423589))));
		}
	}
}
