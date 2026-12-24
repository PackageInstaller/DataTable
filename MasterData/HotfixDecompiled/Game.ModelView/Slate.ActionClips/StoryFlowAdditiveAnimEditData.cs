namespace Slate.ActionClips
{
	[Serializable]
	[MovedFrom(false, null, null, "Slate.ActionClips.StoryFlowBodyAdditiveEditClip/AnimEditData")]
	public class StoryFlowAdditiveAnimEditData
	{
		public float Time;

		public List<StoryFlowAdditiveBoneDelta> boneDeltas = new List<StoryFlowAdditiveBoneDelta>();

		public List<StoryFlowAdditiveBlendShapeDelta> blendShapeDeltas = new List<StoryFlowAdditiveBlendShapeDelta>();
	}
}
