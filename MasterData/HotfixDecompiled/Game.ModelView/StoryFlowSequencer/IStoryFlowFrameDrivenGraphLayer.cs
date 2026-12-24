namespace StoryFlowSequencer
{
	internal interface IStoryFlowFrameDrivenGraphLayer : IStoryFlowAnimationGraphLayer
	{
		void ApplyFrame(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, StoryFlowResolvedAnimationLayerFrame frame, StoryFlowAnimationLayerSettings settings);
	}
}
