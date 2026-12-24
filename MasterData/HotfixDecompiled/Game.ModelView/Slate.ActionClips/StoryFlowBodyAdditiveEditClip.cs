namespace Slate.ActionClips
{
	[Name("StoryFlow 肢体叠加编辑Clip")]
	[Description("在肢体层动画之上叠加编辑：可在 Clip 内双击插点、以肢体层当前姿势为基准预览并保存编辑后的骨骼姿态增量；运行时把增量烘焙为 Additive AnimationClip 混合到肢体动画上。")]
	[Attachable(new System.Type[] { typeof(StoryFlowBodyAdditiveEditTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowBodyAdditiveEditClip : StoryFlowAdditiveEditClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAdditiveEditClipParams>
	{
		[UnityEngine.Header("多态配置")]
		[SerializeField]
		[InspectorName("多态配置")]
		public StoryFlowActorPolymorphicConfig<StoryFlowBodyAdditiveEditClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowBodyAdditiveEditClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowBodyAdditiveEditClipParams> polymorphicConfig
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

		protected override string BakedClipName => "StoryFlowBodyAdditiveEditBaked";

		protected override string InfoLabel => "叠加编辑 · 点数";

		protected override string LogTag => "[StoryFlowBodyAdditiveEditClip]";

		protected override bool IsAttachedToValidTrack => ((Slate.ActionClip)(this)).parent is StoryFlowBodyAdditiveEditTrack;

		protected override IStoryFlowAdditiveEditClipParams GetEditParams()
		{
			return ((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAdditiveEditClipParams>)(this)).GetCfg();
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAdditiveEditClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
