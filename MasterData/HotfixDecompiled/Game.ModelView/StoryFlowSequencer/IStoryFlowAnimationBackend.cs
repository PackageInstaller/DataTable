namespace StoryFlowSequencer
{
	internal interface IStoryFlowAnimationBackend
	{
		bool HasValidLayerPose(StoryFlowAnimationLayerType layerType);

		void SetLayerPoseStates(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> states);

		void BeginLayerTransitionTo(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> targetStates);

		void UpdateLayerTransitionTarget(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> targetStates);

		void SetLayerTransitionWeight(StoryFlowAnimationLayerType layerType, float transitionWeight);
	}
}
