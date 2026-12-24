namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationGraphLayerDebugSnapshot
	{
		public readonly StoryFlowAnimationLayerType layerType;

		public readonly string graphLayerType;

		public readonly int layerMixerIndex;

		public readonly float layerWeight;

		public readonly bool hasValidPose;

		public readonly int transitionDepth;

		public readonly int activeClipCount;

		public readonly StoryFlowAnimationClipDebugSnapshot[] animationClips;

		public readonly StoryFlowAnimationTransitionDebugSnapshot[] transitions;

		internal StoryFlowAnimationGraphLayerDebugSnapshot(IStoryFlowAnimationGraphLayer layer)
		{
			layerType = ((IStoryFlowAnimationGraphLayer)(layer)).layerType;
			graphLayerType = layer.GetType().Name;
			layerMixerIndex = ((IStoryFlowAnimationGraphLayer)(layer)).layerMixerIndex;
			layerWeight = ((IStoryFlowAnimationGraphLayer)(layer)).layerWeight;
			hasValidPose = ((IStoryFlowAnimationGraphLayer)(layer)).hasValidPose;
			transitionDepth = ((IStoryFlowAnimationGraphLayer)(layer)).transitionDepth;
			activeClipCount = ((IStoryFlowAnimationGraphLayer)(layer)).activeClipCount;
			List<StoryFlowAnimationClipDebugSnapshot> list = new List<StoryFlowAnimationClipDebugSnapshot>();
			((IStoryFlowAnimationGraphLayer)(layer)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(list));
			animationClips = list.ToArray();
			List<StoryFlowAnimationTransitionDebugSnapshot> list2 = new List<StoryFlowAnimationTransitionDebugSnapshot>();
			((IStoryFlowAnimationGraphLayer)(layer)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(list2));
			transitions = list2.ToArray();
		}
	}
}
