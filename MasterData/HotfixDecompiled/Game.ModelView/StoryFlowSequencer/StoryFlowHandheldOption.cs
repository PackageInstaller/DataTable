namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldOption(int handheldId, string displayName)
	{
		public readonly int handheldId = handheldId;

		public readonly string displayName = displayName;
	}
}
