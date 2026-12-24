namespace Slate.ActionClips
{
	[Name("StoryFlow 手部覆写Clip")]
	[Description("使用 AnimationClip 覆写角色手部姿态（左手 / 右手由轨道决定），支持源区间控制、重叠混合与淡入淡出。")]
	[Attachable(new System.Type[]
	{
		typeof(StoryFlowHandOverrideRightTrack),
		typeof(StoryFlowHandOverrideLeftTrack)
	})]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowHandOverrideClip : StoryFlowSourceSampledActorActionClip, IStoryFlowPolymorphicActorActionClip<StoryFlowHandOverrideClipParams>, ICutscenePreload
	{
		[SerializeField]
		public StoryFlowActorPolymorphicConfig<StoryFlowHandOverrideClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowHandOverrideClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowHandOverrideClipParams> polymorphicConfig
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

		protected override bool supportsExplicitFadeRegion => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public AnimationClip handOverrideClip
		{
			get
			{
				int num = 1;
				StoryFlowBodyAnimationClipRef animationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
						animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowHandOverrideClipParams>)(this)).GetCfg().animationClipRef;
						if (animationClipRef == null)
						{
							return null;
						}
						break;
					case 0:
						return ((StoryFlowConfigurableAssetRef<AnimationClip>)(animationClipRef)).ResolveAsset();
					}
					num = 0;
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).info;
					case 1:
						return ((UnityEngine.Object)(((StoryFlowHandOverrideClip)(this)).handOverrideClip)).name;
					}
					num = ((!(UnityEngine.Object)(((StoryFlowHandOverrideClip)(this)).handOverrideClip) != (UnityEngine.Object)(null)) ? 2 : 1);
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_684_default;
				__obf_state_684_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_684_4;
					}
					goto IL_0022;
				__obf_state_684_2:
					if ((UnityEngine.Object)(((StoryFlowHandOverrideClip)(this)).handOverrideClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_684_0;
					}
					goto IL_0022;
				__obf_state_684_4:
					if (((Slate.ActionClip)(this)).root != null)
					{
						goto __obf_state_684_2;
					}
					goto IL_0022;
				__obf_state_684_0:
					return (((AnimationClip)(((StoryFlowHandOverrideClip)(this)).handOverrideClip)).legacy ? 1 : 0) == 0;
				__obf_state_684_1:
					{
						return (byte)(0) != 0;
					}
				IL_0022:
					goto __obf_state_684_1;


			}
		}

		protected override UnityEngine.Object sourceAsset => ((StoryFlowHandOverrideClip)(this)).handOverrideClip;

		protected override float sourceAssetLength
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((StoryFlowHandOverrideClip)(this)).handOverrideClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((AnimationClip)(((StoryFlowHandOverrideClip)(this)).handOverrideClip)).length;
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
			int num = 2;
			AnimationClip animationClip = default;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				default:
					animationClip = ((StoryFlowHandOverrideClip)(this)).handOverrideClip;
					if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num3 = 1913848805;
						goto IL_005b;
					}
					num = 0;
					break;
				case 0:
					num3 = ((StoryFlowSourceSampledActorActionClip)(this)).GetSampleTime((localTime));
					goto IL_005b;
				case 1:
					{
						float time = num2;
						return new StoryFlowAnimationClipState(clipIdentity, animationClip, time, ((StoryFlowActorActionClipBase)(this)).EvaluateFadeWeight((localTime)));
					}
					IL_005b:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowHandOverrideClipParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowHandOverrideClipParams>)((Action<bool, StoryFlowHandOverrideClipParams>)((bool isOwningActorLayer, StoryFlowHandOverrideClipParams parameters) =>
			{
				int num = 0;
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
							num = 1;
						}
						break;
					}
					case 2:
						return;
					case 1:
						((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowBodyAnimationClipRef)).AppendDependencyKey((List<string>)(lstRes));
						return;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowHandOverrideClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
