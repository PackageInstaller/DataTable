namespace Slate.ActionClips
{
	[Name("StoryFlow 手部IK修正")]
	[Description("StoryFlow 手部IK修正：碰撞球防穿 / 偏移骨骼，带淡入淡出与相邻混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowHandCorrectionTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowHandCorrectionClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowHandCorrectionClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowHandCorrectionClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowHandCorrectionClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowHandCorrectionClipParams> polymorphicConfig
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

		public StoryFlowHandIKControlType controlType => ((IStoryFlowPolymorphicActorActionClip<StoryFlowHandCorrectionClipParams>)(this)).GetCfg().controlType;

		public override string info
		{
			get
			{
				switch (0)
				{
				default:
					if (((IStoryFlowPolymorphicActorActionClip<StoryFlowHandCorrectionClipParams>)(this)).GetCfg().controlType != StoryFlowHandIKControlType.CollisionEvade)
					{
						return "手部IK 偏移";
					}
					return "手部IK 防穿";
				}
			}
		}

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override bool canCrossBlend => (byte)(1) != 0;

		public StoryFlowHandCorrectionParams BuildHandCorrectionParams(GameObject actor)
		{
			StoryFlowHandCorrectionClipParams storyFlowHandCorrectionClipParams = default;
			StoryFlowHandCorrectionParams? storyFlowHandCorrectionParams = default;
						goto __obf_state_685_default;
			__obf_state_685_default:
				storyFlowHandCorrectionClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowHandCorrectionClipParams>)(this)).GetCfg();
				if (!storyFlowHandCorrectionClipParams.useCustomConfig)
				{
					goto __obf_state_685_3;
				}
				goto IL_0067;
			__obf_state_685_2:
				storyFlowHandCorrectionParams = StoryFlowHandCorrectionDefaultResolver.Resolve((GameObject)(actor));
				if (storyFlowHandCorrectionParams.HasValue)
				{
					goto __obf_state_685_0;
				}
				goto IL_0067;
			__obf_state_685_3:
				if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_685_2;
				}
				goto IL_0067;
			__obf_state_685_0:
				return storyFlowHandCorrectionParams.Value;
			__obf_state_685_1:
				{
					return new StoryFlowHandCorrectionParams(storyFlowHandCorrectionClipParams.controlType, storyFlowHandCorrectionClipParams.breastCenterOffset, storyFlowHandCorrectionClipParams.breastRadius, storyFlowHandCorrectionClipParams.waistCenterOffset, storyFlowHandCorrectionClipParams.waistRadius, storyFlowHandCorrectionClipParams.skirtCenterOffset, storyFlowHandCorrectionClipParams.skirtRadius, storyFlowHandCorrectionClipParams.leftHandOffset, storyFlowHandCorrectionClipParams.leftElbowTarget, storyFlowHandCorrectionClipParams.rightHandOffset, storyFlowHandCorrectionClipParams.rightElbowTarget);
				}
			IL_0067:
				goto __obf_state_685_1;


		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowHandCorrectionClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
