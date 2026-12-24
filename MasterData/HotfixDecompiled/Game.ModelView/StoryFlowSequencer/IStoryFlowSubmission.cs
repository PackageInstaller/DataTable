namespace StoryFlowSequencer
{
	public interface IStoryFlowSubmission
	{
		StoryFlowFrameSourceId SourceId { get; }

		float RootTime { get; }

		float PreviousRootTime { get; }

		int Priority { get; }

		StoryFlowTransitionMode TransitionMode { get; }

		float TransitionDuration { get; }

		AnimationCurve TransitionCurve { get; }

		string DisplayName { get; }
	}
}
