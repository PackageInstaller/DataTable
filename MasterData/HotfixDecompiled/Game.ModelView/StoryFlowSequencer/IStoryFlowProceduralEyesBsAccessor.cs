namespace StoryFlowSequencer
{
	public interface IStoryFlowProceduralEyesBsAccessor
	{
		float GetWeight(SkinnedMeshRenderer faceRenderer, string bsName);

		void SetWeight(SkinnedMeshRenderer faceRenderer, string bsName, float weight);
	}
}
