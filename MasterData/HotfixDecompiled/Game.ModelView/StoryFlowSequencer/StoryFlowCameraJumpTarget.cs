namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowCameraJumpTarget(IStoryFlowCameraBrain brain, object owner, StoryFlowFrameSourceId sourceId, string displayName, IList<StoryFlowCameraClipState> states, StoryFlowCameraTransitionRequest request)
	{
		public readonly IStoryFlowCameraBrain brain = brain;

		public readonly object owner = owner;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly string displayName = displayName;

		public readonly IList<StoryFlowCameraClipState> states = states;

		public readonly StoryFlowCameraTransitionRequest request = request;
	}
}
