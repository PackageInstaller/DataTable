namespace StoryFlowSequencer
{
	public interface IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission>
	{
		bool AreEquivalent(TStoredSubmission previousSubmission, TSubmission currentSubmission);

		bool ShouldStoreSubmission(TSubmission submission, TStoredSubmission previousSubmission, bool hasPrevious, bool isEquivalent);

		TSubmission PrepareSubmission(TSubmission submission);

		TStoredSubmission CreateStoredSubmission(object owner, TSubmission submission, int submitOrder);
	}
}
