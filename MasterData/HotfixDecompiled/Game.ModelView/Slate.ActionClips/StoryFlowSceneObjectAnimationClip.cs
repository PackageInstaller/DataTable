namespace Slate.ActionClips
{
	[Name("StoryFlow 物体动画Clip")]
	[Description("使用 AnimationClip 驱动普通场景物体（非角色）的姿态，支持源区间控制与重叠混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowSceneObjectAnimationTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowSceneObjectAnimationClip : StoryFlowSourceSampledActorActionClip, IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>, ICutscenePreload
	{
		[SerializeField]
		public StoryFlowActorPolymorphicConfig<StoryFlowSceneObjectAnimationClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowSceneObjectAnimationClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowSceneObjectAnimationClipParams> polymorphicConfig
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

		public override string info
		{
			get
			{
				int num = 2;
				AnimationClip animationClip = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Slate.ActionClip)(this)).info;
					case 0:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					animationClip = ((StoryFlowConfigurableAssetRef<AnimationClip>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>)(this)).GetCfg().animationClipRef)).ResolveAsset();
					num = ((!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null)) ? 1 : 0);
				}
			}
		}

		public override bool isValid
		{
			get
			{
				AnimationClip animationClip = default;
								goto __obf_state_697_default;
				__obf_state_697_2:
					return (((AnimationClip)(animationClip)).legacy ? 1 : 0) == 0;
				__obf_state_697_1:
					if (((Slate.ActionClip)(this)).root != null)
					{
						goto __obf_state_697_4;
					}
					goto IL_0062;
				__obf_state_697_4:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_697_2;
					}
					goto IL_0062;
				__obf_state_697_default:
					animationClip = ((StoryFlowConfigurableAssetRef<AnimationClip>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>)(this)).GetCfg().animationClipRef)).ResolveAsset();
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_697_1;
					}
					goto IL_0062;
				__obf_state_697_3:
					{
						return (byte)(0) != 0;
					}
				IL_0062:
					goto __obf_state_697_3;


			}
		}

		protected override UnityEngine.Object sourceAsset => ((StoryFlowConfigurableAssetRef<AnimationClip>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>)(this)).GetCfg().animationClipRef)).ResolveAsset();

		protected override float sourceAssetLength
		{
			get
			{
				int num = 1;
				AnimationClip animationClip = default;
				while (true)
				{
					switch (num)
					{
					default:
						animationClip = ((StoryFlowConfigurableAssetRef<AnimationClip>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>)(this)).GetCfg().animationClipRef)).ResolveAsset();
						if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((AnimationClip)(animationClip)).length;
					}
					num = 0;
				}
			}
		}

		internal StoryFlowClipIdentity CreateClipIdentity()
		{
			return StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((Slate.ActionClip)(this)).root), (Slate.IDirectable)(((Slate.ActionClip)(this)).parent), (Slate.IDirectable)(this));
		}

		public StoryFlowAnimationClipState SampleClipState(StoryFlowClipIdentity clipIdentity, float localTime)
		{
			int num = 1;
			AnimationClip animationClip = default;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				default:
					animationClip = ((StoryFlowConfigurableAssetRef<AnimationClip>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>)(this)).GetCfg().animationClipRef)).ResolveAsset();
					if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num3 = 1913848805;
						goto IL_006a;
					}
					num = 0;
					break;
				case 0:
					num3 = ((StoryFlowSourceSampledActorActionClip)(this)).GetSourceTime((localTime));
					goto IL_006a;
				case 2:
					{
						float time = num2;
						return new StoryFlowAnimationClipState(clipIdentity, animationClip, time, ((StoryFlowActorActionClipBase)(this)).EvaluateFadeWeight((localTime)));
					}
					IL_006a:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowSceneObjectAnimationClipParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowSceneObjectAnimationClipParams>)((Action<bool, StoryFlowSceneObjectAnimationClipParams>)((bool isOwningActorLayer, StoryFlowSceneObjectAnimationClipParams parameters) =>
			{
				int num = 2;
				StoryFlowSceneObjectAnimationClipRef storyFlowSceneObjectAnimationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						StoryFlowSceneObjectAnimationClipRef animationClipRef = parameters.animationClipRef;
						if (animationClipRef == null)
						{
							storyFlowSceneObjectAnimationClipRef = animationClipRef;
							num = 0;
						}
						else
						{
							storyFlowSceneObjectAnimationClipRef = animationClipRef;
							num = 1;
						}
						break;
					}
					case 0:
						return;
					case 1:
						((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowSceneObjectAnimationClipRef)).AppendDependencyKey((List<string>)(lstRes));
						return;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowSceneObjectAnimationClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
