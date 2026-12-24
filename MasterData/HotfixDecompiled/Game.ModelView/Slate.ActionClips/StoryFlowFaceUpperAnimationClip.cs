namespace Slate.ActionClips
{
	[Name("StoryFlow 眉眼层Clip")]
	[Description("眉眼层 BlendShape 分区 Clip，承载一条眉眼 BS AnimationClip；同类型 Clip 可重叠并使用新版 transition mixer 过渡。")]
	[Attachable(new System.Type[] { typeof(StoryFlowFaceUpperAnimationTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowFaceUpperAnimationClip : StoryFlowBlendableAnimationClip, IStoryFlowPolymorphicActorActionClip<StoryFlowFaceUpperAnimationParams>, ICutscenePreload
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowFaceUpperAnimationParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowFaceUpperAnimationParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowFaceUpperAnimationParams> polymorphicConfig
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
				int num = 0;
				StoryFlowFaceUpperAnimationClipRef animationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
						animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceUpperAnimationParams>)(this)).GetCfg().animationClipRef;
						if (animationClipRef == null)
						{
							return null;
						}
						break;
					case 1:
						return ((StoryFlowConfigurableAssetRef<AnimationClip>)(animationClipRef)).ResolveAsset((GameObject)(((Slate.ActionClip)(this)).actor));
					}
					num = 1;
				}
			}
		}

		public override bool requestsSwitchBlink => (byte)(1) != 0;

		public override string info
		{
			get
			{
				StoryFlowFaceUpperAnimationClipRef animationClipRef = default;
								goto __obf_state_667_default;
				__obf_state_667_3:
					if (((StoryFlowConfigurableAssetRef<AnimationClip>)(animationClipRef)).isConfigDriven)
					{
						goto __obf_state_667_1;
					}
					goto IL_0035;
				__obf_state_667_default:
					animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceUpperAnimationParams>)(this)).GetCfg().animationClipRef;
					if (animationClipRef != null)
					{
						goto __obf_state_667_3;
					}
					goto IL_0035;
				__obf_state_667_1:
					{
						string text = StoryFlowSequencerConfigManager.GetFaceUpperAnimationDisplayName((animationClipRef.configId));
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
						goto IL_0035;
					}
				__obf_state_667_2:
					{
						return ((StoryFlowBlendableAnimationClip)(this)).info;
					}
				IL_0035:
					goto __obf_state_667_2;


			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowFaceUpperAnimationParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowFaceUpperAnimationParams>)((Action<bool, StoryFlowFaceUpperAnimationParams>)((bool isOwningActorLayer, StoryFlowFaceUpperAnimationParams parameters) =>
			{
				int num = 2;
				StoryFlowFaceUpperAnimationClipRef storyFlowFaceUpperAnimationClipRef3 = default;
				StoryFlowFaceUpperAnimationClipRef storyFlowFaceUpperAnimationClipRef5 = default;
				StoryFlowFaceUpperAnimationClipRef storyFlowFaceUpperAnimationClipRef = default;
				object obj = default;
				while (true)
				{
					StoryFlowFaceUpperAnimationClipRef storyFlowFaceUpperAnimationClipRef2;
					object obj2;
					switch (num)
					{
					case 3:
						storyFlowFaceUpperAnimationClipRef2 = storyFlowFaceUpperAnimationClipRef3;
						obj2 = null;
						goto IL_007d;
					default:
					{
						StoryFlowFaceUpperAnimationClipRef animationClipRef = parameters.animationClipRef;
						if (animationClipRef == null)
						{
							storyFlowFaceUpperAnimationClipRef5 = animationClipRef;
							num = 5;
						}
						else
						{
							storyFlowFaceUpperAnimationClipRef5 = animationClipRef;
							num = 4;
						}
						break;
					}
					case 4:
					{
						StoryFlowFaceUpperAnimationClipRef storyFlowFaceUpperAnimationClipRef4 = storyFlowFaceUpperAnimationClipRef5;
						if (!isOwningActorLayer)
						{
							storyFlowFaceUpperAnimationClipRef3 = storyFlowFaceUpperAnimationClipRef4;
							num = 3;
						}
						else
						{
							storyFlowFaceUpperAnimationClipRef3 = storyFlowFaceUpperAnimationClipRef4;
							num = 0;
						}
						break;
					}
					case 0:
						storyFlowFaceUpperAnimationClipRef2 = storyFlowFaceUpperAnimationClipRef3;
						obj2 = ((Slate.ActionClip)(this)).actor;
						goto IL_007d;
					case 5:
						return;
					case 1:
						{
							((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowFaceUpperAnimationClipRef)).AppendDependencyKey((GameObject)(obj), (List<string>)(lstRes));
							return;
						}
						IL_007d:
						obj = obj2;
						storyFlowFaceUpperAnimationClipRef = storyFlowFaceUpperAnimationClipRef2;
						num = 1;
						break;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowFaceUpperAnimationParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
