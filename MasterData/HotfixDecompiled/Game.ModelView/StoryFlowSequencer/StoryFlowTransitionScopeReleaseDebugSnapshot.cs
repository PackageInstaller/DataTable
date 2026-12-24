namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransitionScopeReleaseDebugSnapshot(int scopeId, int scopeStateCreationOrder, string releaseEntry, bool released, int trackedSlotCount, int pendingRequestId, StoryFlowTransitionTrigger pendingRequestTrigger)
	{
		public readonly bool hasRecord = (byte)(1) != 0;

		public readonly int scopeId = scopeId;

		public readonly int scopeStateCreationOrder = scopeStateCreationOrder;

		public readonly string releaseEntry = releaseEntry;

		public readonly bool released = released;

		public readonly int trackedSlotCount = trackedSlotCount;

		public readonly int pendingRequestId = pendingRequestId;

		public readonly StoryFlowTransitionTrigger pendingRequestTrigger = pendingRequestTrigger;
	}
}
