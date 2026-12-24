namespace Slate.ActionClips
{
	[Name("StoryFlow 坐姿高度偏移")]
	[Description("StoryFlow 坐姿高度偏移：骨盆高度偏移 + 脚部钉扎，带淡入淡出与相邻混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowSitHeightTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowSitHeightClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowSitHeightClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowSitHeightClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowSitHeightClipParams> polymorphicConfig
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

		public float heightOffset => ((IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>)(this)).GetCfg().heightOffset;

		public bool useFootPin => ((IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>)(this)).GetCfg().useFootPin;

		public bool useFootPinWhenBodyUp => ((IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>)(this)).GetCfg().useFootPinWhenBodyUp;

		public override string info => StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("坐姿高度 "), (string)(((IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>)(this)).GetCfg().heightOffset.ToString("F3")));

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override bool canCrossBlend => (byte)(1) != 0;

		public StoryFlowSitHeightParams BuildSitHeightParams()
		{
			StoryFlowSitHeightClipParams storyFlowSitHeightClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>)(this)).GetCfg();
			return new StoryFlowSitHeightParams(storyFlowSitHeightClipParams.heightOffset, storyFlowSitHeightClipParams.useFootPin, storyFlowSitHeightClipParams.useFootPinWhenBodyUp);
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowSitHeightClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
