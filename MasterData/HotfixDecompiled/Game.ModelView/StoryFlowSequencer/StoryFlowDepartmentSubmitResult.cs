namespace StoryFlowSequencer
{
	public readonly struct StoryFlowDepartmentSubmitResult<TSubmission>(object owner, TSubmission submission, bool stored)
	{
		public readonly object owner = owner;

		public readonly TSubmission submission = submission;

		public readonly bool stored = stored;
	}
}
