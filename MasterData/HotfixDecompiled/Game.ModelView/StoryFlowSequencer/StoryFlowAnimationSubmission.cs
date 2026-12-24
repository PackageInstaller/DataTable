namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationSubmission(string trackId, StoryFlowFrameSourceId sourceId, StoryFlowTrackStateKind stateKind, StoryFlowAnimationLayerType layerType, int layerPriority, float rootTime, float previousRootTime, IList<StoryFlowAnimationPlayableClipBinding> clipBindings, IList<StoryFlowAnimationClipState> poseStates, StoryFlowAnimationPlayableGraphSettings settings, bool disableAnimatorRootMotion, bool interactiveLayerMuteActive, float transitionDuration, AnimationCurve transitionCurve, StoryFlowTransitionMode transitionMode) : IStoryFlowSubmission
	{
		public readonly string trackId = trackId;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly StoryFlowTrackStateKind stateKind = stateKind;

		public readonly StoryFlowAnimationLayerType layerType = layerType;

		public readonly int layerPriority = layerPriority;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly IList<StoryFlowAnimationPlayableClipBinding> clipBindings = clipBindings;

		public readonly IList<StoryFlowAnimationClipState> poseStates = poseStates;

		public readonly StoryFlowAnimationPlayableGraphSettings settings = settings;

		public readonly bool disableAnimatorRootMotion = disableAnimatorRootMotion;

		public readonly bool interactiveLayerMuteActive = interactiveLayerMuteActive;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => layerPriority;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => trackId;

		public StoryFlowAnimationSubmission WithClipStateLists(IList<StoryFlowAnimationPlayableClipBinding> newClipBindings, IList<StoryFlowAnimationClipState> newPoseStates)
		{
			return new StoryFlowAnimationSubmission(trackId, sourceId, stateKind, layerType, layerPriority, rootTime, previousRootTime, newClipBindings, newPoseStates, settings, disableAnimatorRootMotion, interactiveLayerMuteActive, transitionDuration, transitionCurve, transitionMode);
		}
	}
}
