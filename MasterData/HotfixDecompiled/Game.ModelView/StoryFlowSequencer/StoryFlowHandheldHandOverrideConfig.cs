namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldHandOverrideConfig(StoryFlowHandOverrideTargets targetHands, int clipStateStart, int clipStateCount)
	{
		public readonly StoryFlowHandOverrideTargets targetHands = targetHands;

		public readonly int clipStateStart = clipStateStart;

		public readonly int clipStateCount = clipStateCount;

		public bool hasOverride
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return clipStateCount > 0;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((targetHands == StoryFlowHandOverrideTargets.None) ? 0 : 2);
				}
			}
		}
	}
}
