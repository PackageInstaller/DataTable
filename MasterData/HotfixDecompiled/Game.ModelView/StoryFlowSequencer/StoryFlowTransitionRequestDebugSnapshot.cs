namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransitionRequestDebugSnapshot(StoryFlowTransitionTrigger trigger, int scopeId, int scopeStateCreationOrder, int requestId, bool appliesToNewSlots, string rejectReason)
	{
		public readonly bool hasRecord = (byte)(1) != 0;

		public readonly StoryFlowTransitionTrigger trigger = trigger;

		public readonly int scopeId = scopeId;

		public readonly int scopeStateCreationOrder = scopeStateCreationOrder;

		public readonly int requestId = requestId;

		public readonly bool appliesToNewSlots = appliesToNewSlots;

		public readonly string rejectReason = rejectReason;
	}
}
