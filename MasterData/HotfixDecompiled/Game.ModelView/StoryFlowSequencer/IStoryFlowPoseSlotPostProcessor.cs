namespace StoryFlowSequencer
{
	public interface IStoryFlowPoseSlotPostProcessor
	{
		Playable CreateSlotPostProcessor(PlayableGraph graph, int slotPort);

		void ApplySlotState(int slotPort, in StoryFlowAnimationClipState state);

		void OnSlotPlayableRebuilt(int slotPort);

		void DestroySlotPostProcessor(int slotPort);
	}
}
