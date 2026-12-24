namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowCloseWinnerFrame
	{
		public readonly bool hasOverride;

		public readonly StoryFlowCloseSubmission submission;

		public readonly object owner;

		private StoryFlowCloseWinnerFrame(bool hasOverride, StoryFlowCloseSubmission submission, object owner)
		{
			this.hasOverride = hasOverride;
			this.submission = submission;
			this.owner = owner;
		}

		public static StoryFlowCloseWinnerFrame None()
		{
			return new StoryFlowCloseWinnerFrame((byte)(0) != 0, default, null);
		}

		public static StoryFlowCloseWinnerFrame Win(in StoryFlowCloseSubmission submission, object owner)
		{
			return new StoryFlowCloseWinnerFrame((byte)(1) != 0, submission, owner);
		}
	}
}
