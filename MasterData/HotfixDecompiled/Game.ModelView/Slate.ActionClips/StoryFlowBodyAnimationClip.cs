namespace Slate.ActionClips
{
	[Name("StoryFlow 肢体层Clip")]
	[Description("StoryFlow 肢体层/主动画 Clip，承载一条角色 AnimationClip；同类型 Clip 可重叠，并用曲线显式控制混入/混出权重。")]
	[Attachable(new System.Type[] { typeof(StoryFlowBodyAnimationTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowBodyAnimationClip : StoryFlowBlendableAnimationClip, IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>, ICutscenePreload
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowBodyAnimationParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowBodyAnimationParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowBodyAnimationParams> polymorphicConfig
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

		public override AnimationClip playableAnimationClip
		{
			get
			{
				int num = 1;
				StoryFlowBodyAnimationParams storyFlowBodyAnimationParams = default;
				while (true)
				{
					switch (num)
					{
					default:
						storyFlowBodyAnimationParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(this)).GetCfg();
						if (storyFlowBodyAnimationParams.animationClipRef == null)
						{
							return null;
						}
						break;
					case 0:
						return ((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowBodyAnimationParams.animationClipRef)).ResolveAsset();
					}
					num = 0;
				}
			}
		}

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override string info
		{
			get
			{
				string text = default;
				string text2 = default;
				StoryFlowBodyAnimationParams storyFlowBodyAnimationParams = default;
				object obj = default;
								goto __obf_state_660_default;
				__obf_state_660_4:
					return text + text2;
				__obf_state_660_default:
					storyFlowBodyAnimationParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(this)).GetCfg();
					obj = (storyFlowBodyAnimationParams.isFullCharacterAnim ? "(AB) " : "(C) ");
					goto __obf_state_660_0;
				__obf_state_660_0:
					text = (string)obj;
					if (storyFlowBodyAnimationParams.animationClipRef != null)
					{
						goto __obf_state_660_3;
					}
					goto IL_00b9;
				__obf_state_660_3:
					if (((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowBodyAnimationParams.animationClipRef)).isConfigDriven)
					{
						goto __obf_state_660_2;
					}
					goto IL_00b9;
				__obf_state_660_2:
					text2 = StoryFlowSequencerConfigManager.GetBodyAnimationDisplayName((storyFlowBodyAnimationParams.animationClipRef.configId));
					if (!string.IsNullOrEmpty(text2))
					{
						goto __obf_state_660_4;
					}
					goto IL_00b9;
				__obf_state_660_5:
					{
						return text + ((StoryFlowBlendableAnimationClip)(this)).info;
					}
				IL_00b9:
					goto __obf_state_660_5;


			}
		}

		public override bool mirrorAnimation => ((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(this)).GetCfg().mirrorAnim;

		public override bool useBodyBoneMask => (((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(this)).GetCfg().isFullCharacterAnim ? 1 : 0) == 0;

		public override bool requestsSwitchBlink => ((IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>)(this)).GetCfg().useBodySwitchBlink;

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowBodyAnimationParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowBodyAnimationParams>)((Action<bool, StoryFlowBodyAnimationParams>)((bool isOwningActorLayer, StoryFlowBodyAnimationParams parameters) =>
			{
				int num = 1;
				StoryFlowBodyAnimationClipRef storyFlowBodyAnimationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						StoryFlowBodyAnimationClipRef animationClipRef = parameters.animationClipRef;
						if (animationClipRef == null)
						{
							storyFlowBodyAnimationClipRef = animationClipRef;
							num = 2;
						}
						else
						{
							storyFlowBodyAnimationClipRef = animationClipRef;
							num = 0;
						}
						break;
					}
					case 2:
						return;
					case 0:
						((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowBodyAnimationClipRef)).AppendDependencyKey((List<string>)(lstRes));
						return;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowBodyAnimationParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
