namespace VGame.Battle.Model
{
	internal interface IBattlePresentationLead
	{
		bool CommitWouldWait { get; }

		long CompletedTick { get; }

		int FramesUntilLeadLimit(int inFlight);

		void SkipUnrunPaceTime(long now);
	}
}
