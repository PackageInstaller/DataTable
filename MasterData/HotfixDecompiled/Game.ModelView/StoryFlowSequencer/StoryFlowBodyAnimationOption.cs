namespace StoryFlowSequencer
{
	public readonly struct StoryFlowBodyAnimationOption(int bodyAnimationId, string displayName)
	{
		public readonly int bodyAnimationId = bodyAnimationId;

		public readonly string displayName = displayName;
	}
}
