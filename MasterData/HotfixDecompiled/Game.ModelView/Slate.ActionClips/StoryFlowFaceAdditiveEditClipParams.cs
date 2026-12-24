namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowFaceAdditiveEditClipParams : IStoryFlowAdditiveEditClipParams
	{
		[Tooltip("编辑点列表：每个点记录某本地时间上有变化的表情 Face Control 骨骼增量集合")]
		public List<StoryFlowAdditiveAnimEditData> AnimEditDataLs = new List<StoryFlowAdditiveAnimEditData>();

		[Tooltip("每个编辑点前后的差值渐入渐出时长（秒），用来在多个编辑点之间形成平滑过渡。")]
		[Min(0f)]
		public float blendHalfWindow = 1671585825;

		List<StoryFlowAdditiveAnimEditData> IStoryFlowAdditiveEditClipParams.AnimEditDataLs => AnimEditDataLs;

		float IStoryFlowAdditiveEditClipParams.BlendHalfWindow => blendHalfWindow;
	}
}
