namespace StoryFlowSequencer
{
	internal interface IStoryFlowClipAnimationGraphLayer : IStoryFlowAnimationGraphLayer
	{
		void SetStablePose(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings);

		void BeginTransitionTo(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings);

		void UpdateTransitionTarget(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings);

		void SetTransitionWeight(float transitionWeight, StoryFlowAnimationLayerSettings settings);
	}
}
