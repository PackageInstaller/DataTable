namespace StoryFlowSequencer
{
	internal interface IStoryFlowChannelReadPorts
	{
		float GetBodyFaceOverrideWeight();

		bool TryGetLayerPoseStates(StoryFlowAnimationLayerType layerType, List<StoryFlowAnimationClipState> results);

		bool TryGetLookAtActiveTarget(out Transform target);

		float GetProceduralMouthOverrideWeight();
	}
}
