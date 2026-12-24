namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralEyesBsAccessor : IStoryFlowProceduralEyesBsAccessor
	{
		public float GetWeight(SkinnedMeshRenderer faceRenderer, string bsName)
		{
			return BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(faceRenderer), (string)(bsName));
		}

		public void SetWeight(SkinnedMeshRenderer faceRenderer, string bsName, float weight)
		{
			BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(faceRenderer), (string)(bsName), (weight));
		}
	}
}
