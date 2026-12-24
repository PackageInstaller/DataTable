namespace StoryFlowSequencer
{
	internal interface IStoryFlowClipAnimationGraphLayerRouter
	{
		bool HandlesClipLayer(StoryFlowAnimationLayerType layerType);

		bool HasValidClipLayerPose(StoryFlowAnimationLayerType layerType);

		void SetClipLayerStablePose(StoryFlowAnimationLayerType layerType, PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings);

		void BeginClipLayerTransitionTo(StoryFlowAnimationLayerType layerType, PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings);

		void UpdateClipLayerTransitionTarget(StoryFlowAnimationLayerType layerType, PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings);

		void SetClipLayerTransitionWeight(StoryFlowAnimationLayerType layerType, float transitionWeight, StoryFlowAnimationLayerSettings settings);
	}
}
