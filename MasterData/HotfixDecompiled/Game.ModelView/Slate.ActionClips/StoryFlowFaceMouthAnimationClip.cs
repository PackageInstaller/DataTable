namespace Slate.ActionClips
{
	[Name("StoryFlow 嘴部层Clip")]
	[Description("嘴部层 BlendShape 分区 Clip，承载一条嘴部 BS AnimationClip；同类型 Clip 可重叠并使用新版 transition mixer 过渡。")]
	[Attachable(new System.Type[] { typeof(StoryFlowFaceMouthAnimationTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowFaceMouthAnimationClip : StoryFlowBlendableAnimationClip, IStoryFlowPolymorphicActorActionClip<StoryFlowFaceMouthAnimationParams>, ICutscenePreload
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowFaceMouthAnimationParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowFaceMouthAnimationParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowFaceMouthAnimationParams> polymorphicConfig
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

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override AnimationClip playableAnimationClip
		{
			get
			{
				int num = 1;
				StoryFlowFaceMouthAnimationClipRef animationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
						animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceMouthAnimationParams>)(this)).GetCfg().animationClipRef;
						if (animationClipRef == null)
						{
							return null;
						}
						break;
					case 0:
						return ((StoryFlowConfigurableAssetRef<AnimationClip>)(animationClipRef)).ResolveAsset((GameObject)(((Slate.ActionClip)(this)).actor));
					}
					num = 0;
				}
			}
		}

		public override string info
		{
			get
			{
				StoryFlowFaceMouthAnimationClipRef animationClipRef = default;
								goto __obf_state_666_default;
				__obf_state_666_0:
					if (((StoryFlowConfigurableAssetRef<AnimationClip>)(animationClipRef)).isConfigDriven)
					{
						goto __obf_state_666_3;
					}
					goto IL_005a;
				__obf_state_666_3:
					{
						string text = StoryFlowSequencerConfigManager.GetFaceMouthAnimationDisplayName((animationClipRef.configId));
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
						goto IL_005a;
					}
				__obf_state_666_default:
					animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceMouthAnimationParams>)(this)).GetCfg().animationClipRef;
					if (animationClipRef != null)
					{
						goto __obf_state_666_0;
					}
					goto IL_005a;
				__obf_state_666_1:
					{
						return ((StoryFlowBlendableAnimationClip)(this)).info;
					}
				IL_005a:
					goto __obf_state_666_1;


			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowFaceMouthAnimationParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowFaceMouthAnimationParams>)((Action<bool, StoryFlowFaceMouthAnimationParams>)((bool isOwningActorLayer, StoryFlowFaceMouthAnimationParams parameters) =>
			{
				int num = 5;
				StoryFlowFaceMouthAnimationClipRef storyFlowFaceMouthAnimationClipRef4 = default;
				StoryFlowFaceMouthAnimationClipRef storyFlowFaceMouthAnimationClipRef2 = default;
				StoryFlowFaceMouthAnimationClipRef storyFlowFaceMouthAnimationClipRef = default;
				object obj = default;
				while (true)
				{
					StoryFlowFaceMouthAnimationClipRef storyFlowFaceMouthAnimationClipRef3;
					object obj2;
					switch (num)
					{
					case 1:
						storyFlowFaceMouthAnimationClipRef3 = storyFlowFaceMouthAnimationClipRef4;
						obj2 = null;
						goto IL_007d;
					case 4:
						storyFlowFaceMouthAnimationClipRef3 = storyFlowFaceMouthAnimationClipRef4;
						obj2 = ((Slate.ActionClip)(this)).actor;
						goto IL_007d;
					case 0:
					{
						StoryFlowFaceMouthAnimationClipRef storyFlowFaceMouthAnimationClipRef5 = storyFlowFaceMouthAnimationClipRef2;
						if (!isOwningActorLayer)
						{
							storyFlowFaceMouthAnimationClipRef4 = storyFlowFaceMouthAnimationClipRef5;
							num = 1;
						}
						else
						{
							storyFlowFaceMouthAnimationClipRef4 = storyFlowFaceMouthAnimationClipRef5;
							num = 4;
						}
						break;
					}
					case 2:
						return;
					default:
					{
						StoryFlowFaceMouthAnimationClipRef animationClipRef = parameters.animationClipRef;
						if (animationClipRef == null)
						{
							storyFlowFaceMouthAnimationClipRef2 = animationClipRef;
							num = 2;
						}
						else
						{
							storyFlowFaceMouthAnimationClipRef2 = animationClipRef;
							num = 0;
						}
						break;
					}
					case 3:
						{
							((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowFaceMouthAnimationClipRef)).AppendDependencyKey((GameObject)(obj), (List<string>)(lstRes));
							return;
						}
						IL_007d:
						obj = obj2;
						storyFlowFaceMouthAnimationClipRef = storyFlowFaceMouthAnimationClipRef3;
						num = 3;
						break;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowFaceMouthAnimationParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
