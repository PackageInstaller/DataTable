namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransitionIntentDebugEntry
	{
		public readonly int cutsceneScopeId;

		public readonly int trackInstanceId;

		public readonly StoryFlowTransitionResolution resolution;

		public readonly float resolvedRootTime;

		public readonly StoryFlowTimelineGuiInteractionKind guiInteractionKind;

		public readonly bool forceJumpConsumed;

		public readonly bool forceJumpPending;

		public readonly bool jumpStartedForCurrentPress;

		public readonly int pendingRequestId;

		public readonly StoryFlowTransitionTrigger pendingRequestTrigger;

		public readonly bool pendingRequestAppliesToNewSlots;

		public readonly int scopeStateCreationOrder;

		public readonly int lastConsumedRequestId;

		public readonly int resolveCountThisBatch;

		public readonly bool editorPreviewSessionActive;

		public bool modeRequestPending
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((lastConsumedRequestId == pendingRequestId) ? 1 : 0) == 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((pendingRequestId == 0) ? 1 : 0);
				}
			}
		}

		public StoryFlowTransitionIntentDebugEntry(int cutsceneScopeId, int trackInstanceId, StoryFlowTransitionResolution resolution, float resolvedRootTime, StoryFlowTimelineGuiInteractionKind guiInteractionKind, bool forceJumpConsumed, bool forceJumpPending, bool jumpStartedForCurrentPress, int pendingRequestId, StoryFlowTransitionTrigger pendingRequestTrigger, bool pendingRequestAppliesToNewSlots, int scopeStateCreationOrder, int lastConsumedRequestId, int resolveCountThisBatch, bool editorPreviewSessionActive)
		{
			this.cutsceneScopeId = cutsceneScopeId;
			this.trackInstanceId = trackInstanceId;
			this.resolution = resolution;
			this.resolvedRootTime = resolvedRootTime;
			this.guiInteractionKind = guiInteractionKind;
			this.forceJumpConsumed = forceJumpConsumed;
			this.forceJumpPending = forceJumpPending;
			this.jumpStartedForCurrentPress = jumpStartedForCurrentPress;
			this.pendingRequestId = pendingRequestId;
			this.pendingRequestTrigger = pendingRequestTrigger;
			this.pendingRequestAppliesToNewSlots = pendingRequestAppliesToNewSlots;
			this.scopeStateCreationOrder = scopeStateCreationOrder;
			this.lastConsumedRequestId = lastConsumedRequestId;
			this.resolveCountThisBatch = resolveCountThisBatch;
			this.editorPreviewSessionActive = editorPreviewSessionActive;
		}
	}
}
