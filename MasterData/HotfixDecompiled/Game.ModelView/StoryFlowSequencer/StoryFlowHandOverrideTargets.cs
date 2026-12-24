namespace StoryFlowSequencer
{
	[Flags]
	public enum StoryFlowHandOverrideTargets
	{
		None = 0,
		Right = 1,
		Left = 2,
		Both = Right | Left
	}
}
