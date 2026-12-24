namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowIKAdditiveEditClipParams : IStoryFlowAdditiveEditClipParams
	{
		[Tooltip("编辑点列表：每个点记录某本地时间上 IK 目标与 hint 相对 FK 吸附位的偏移")]
		public List<StoryFlowAdditiveAnimEditData> AnimEditDataLs = new List<StoryFlowAdditiveAnimEditData>();

		[Tooltip("首个编辑点之前、末个编辑点之后的渐入渐出时长（秒）。")]
		[Min(0f)]
		public float blendHalfWindow = 1671585825;

		List<StoryFlowAdditiveAnimEditData> IStoryFlowAdditiveEditClipParams.AnimEditDataLs => AnimEditDataLs;

		float IStoryFlowAdditiveEditClipParams.BlendHalfWindow => blendHalfWindow;
	}
}
