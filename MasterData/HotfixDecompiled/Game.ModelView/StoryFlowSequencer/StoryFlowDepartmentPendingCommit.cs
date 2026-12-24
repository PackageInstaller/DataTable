namespace StoryFlowSequencer
{
	public readonly struct StoryFlowDepartmentPendingCommit<TSubmission>(object owner, TSubmission submission)
	{
		public readonly object owner = owner;

		public readonly TSubmission submission = submission;
	}
}
