namespace Slate.ActionClips
{
	[Name("StoryFlow 全身IK")]
	[Description("StoryFlow 全身IK：动画 / 自定义 / 目标骨骼三模式，带淡入淡出与相邻混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowFullBodyIKTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowFullBodyIKClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowFullBodyIKClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowFullBodyIKClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowFullBodyIKClipParams> polymorphicConfig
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

		public StoryFlowFullBodyIKMode mode => ((IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>)(this)).GetCfg().mode;

		public override string info => StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("全身IK "), (string)(((IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>)(this)).GetCfg().mode.ToString()));

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override bool canCrossBlend => (byte)(1) != 0;

		public StoryFlowFullBodyIKParams BuildFullBodyParams()
		{
			StoryFlowFullBodyIKClipParams storyFlowFullBodyIKClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>)(this)).GetCfg();
			return new StoryFlowFullBodyIKParams(storyFlowFullBodyIKClipParams.mode, storyFlowFullBodyIKClipParams.useFullBodyIK, storyFlowFullBodyIKClipParams.usePelvisTarget, storyFlowFullBodyIKClipParams.useHandTarget, storyFlowFullBodyIKClipParams.useFootTarget, new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.pelvisPos, storyFlowFullBodyIKClipParams.pelvisRot), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.leftHandPos, storyFlowFullBodyIKClipParams.leftHandRot), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.rightHandPos, storyFlowFullBodyIKClipParams.rightHandRot), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.leftFootPos, storyFlowFullBodyIKClipParams.leftFootRot), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.rightFootPos, storyFlowFullBodyIKClipParams.rightFootRot), storyFlowFullBodyIKClipParams.pelvisBonePath, storyFlowFullBodyIKClipParams.leftHandBonePath, storyFlowFullBodyIKClipParams.rightHandBonePath, storyFlowFullBodyIKClipParams.leftFootBonePath, storyFlowFullBodyIKClipParams.rightFootBonePath, new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.pelvisPosOffset, storyFlowFullBodyIKClipParams.pelvisRotOffset), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.leftHandPosOffset, storyFlowFullBodyIKClipParams.leftHandRotOffset), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.rightHandPosOffset, storyFlowFullBodyIKClipParams.rightHandRotOffset), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.leftFootPosOffset, storyFlowFullBodyIKClipParams.leftFootRotOffset), new StoryFlowIKTargetPose(storyFlowFullBodyIKClipParams.rightFootPosOffset, storyFlowFullBodyIKClipParams.rightFootRotOffset));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
