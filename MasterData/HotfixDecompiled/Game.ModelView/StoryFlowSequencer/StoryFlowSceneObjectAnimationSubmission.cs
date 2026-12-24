namespace StoryFlowSequencer
{
	public readonly struct StoryFlowSceneObjectAnimationSubmission(string trackId, StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, IList<StoryFlowAnimationClipState> clipStates, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve) : IStoryFlowSubmission
	{
		public readonly string trackId = trackId;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly IList<StoryFlowAnimationClipState> clipStates = clipStates;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => ExprUtility.Multiply((-1691519837), (0));

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => trackId;

		public StoryFlowSceneObjectAnimationSubmission WithClipStates(IList<StoryFlowAnimationClipState> states)
		{
			return new StoryFlowSceneObjectAnimationSubmission(trackId, sourceId, rootTime, previousRootTime, states, transitionMode, transitionDuration, transitionCurve);
		}
	}
}
