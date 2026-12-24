namespace StoryFlowSequencer
{
	public interface IStoryFlowDepartmentOwnerScope
	{
		int staleOwnerTicketCount { get; }

		bool ReleaseOwner(object owner);

		bool HasSubmissionForOwner(object owner);
	}
}
