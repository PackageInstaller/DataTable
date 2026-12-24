namespace Slate.ActionClips
{
	[Name("StoryFlow 表情叠加编辑Clip")]
	[Description("在原有表情动画之上叠加编辑：可在 Clip 内双击插点、以表情动画当前帧的 BS 反推为基准预览并保存编辑后的 Face Control 节点姿态增量；运行时把增量烘焙为 Additive AnimationClip 混合到 Face Control 节点上。")]
	[Attachable(new System.Type[] { typeof(StoryFlowFaceAdditiveEditTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowFaceAdditiveEditClip : StoryFlowAdditiveEditClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowFaceAdditiveEditClipParams>
	{
		[UnityEngine.Header("多态配置")]
		[SerializeField]
		[InspectorName("多态配置")]
		public StoryFlowActorPolymorphicConfig<StoryFlowFaceAdditiveEditClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowFaceAdditiveEditClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowFaceAdditiveEditClipParams> polymorphicConfig
		{
			get
			{
				return config;
			}
			set
			{
				config = value;
			}
		}

		protected override string BakedClipName => "StoryFlowFaceAdditiveEditBaked";

		protected override string InfoLabel => "表情叠加编辑 · 点数";

		protected override string LogTag => "[StoryFlowFaceAdditiveEditClip]";

		protected override bool IsAttachedToValidTrack => ((Slate.ActionClip)(this)).parent is StoryFlowFaceAdditiveEditTrack;

		protected override IStoryFlowAdditiveEditClipParams GetEditParams()
		{
			return ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceAdditiveEditClipParams>)(this)).GetCfg();
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowFaceAdditiveEditClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
