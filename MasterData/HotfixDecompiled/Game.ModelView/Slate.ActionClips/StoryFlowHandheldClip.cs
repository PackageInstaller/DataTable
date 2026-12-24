namespace Slate.ActionClips
{
	[Name("StoryFlow 手持物Clip")]
	[Description("配置一个手持物挂载到角色挂点（槽位由轨道决定），可携带手持物自身动画与手部覆写动画。")]
	[Attachable(new System.Type[] { typeof(StoryFlowHandheldTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowHandheldClip : StoryFlowSourceSampledActorActionClip, IStoryFlowPolymorphicActorActionClip<StoryFlowHandheldClipParams>, ICutscenePreload
	{
		[SerializeField]
		public StoryFlowActorPolymorphicConfig<StoryFlowHandheldClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowHandheldClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowHandheldClipParams> polymorphicConfig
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

		public override string info
		{
			get
			{
				StoryFlowHandheldClipParams storyFlowHandheldClipParams = default;
								goto __obf_state_677_default;
				__obf_state_677_1:
					{
						string text = StoryFlowSequencerConfigManager.GetHandheldDisplayName((storyFlowHandheldClipParams.handheldId));
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
						goto IL_0038;
					}
				__obf_state_677_default:
					storyFlowHandheldClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowHandheldClipParams>)(this)).GetCfg();
					if (storyFlowHandheldClipParams.assetSource == StoryFlowAssetRefSource.ConfigId)
					{
						goto __obf_state_677_0;
					}
					goto IL_0038;
				__obf_state_677_0:
					if (storyFlowHandheldClipParams.handheldId > 0)
					{
						goto __obf_state_677_1;
					}
					goto IL_0038;
				__obf_state_677_2:
					{
						return ((Slate.ActionClip)(this)).info;
					}
				IL_0038:
					goto __obf_state_677_2;


			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_678_default;
				__obf_state_678_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_678_0;
					}
					goto IL_0035;
				__obf_state_678_2:
					return ((StoryFlowHandheldClip)(this)).ResolveAsset().isValid;
				__obf_state_678_0:
					if (((Slate.ActionClip)(this)).root != null)
					{
						goto __obf_state_678_2;
					}
					goto IL_0035;
				__obf_state_678_3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0035:
					goto __obf_state_678_3;


			}
		}

		protected override UnityEngine.Object sourceAsset
		{
			get
			{
				int num = 1;
				StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = default;
				while (true)
				{
					switch (num)
					{
					default:
						resolvedHandheldAsset = ((StoryFlowHandheldClip)(this)).ResolveAsset();
						if (!resolvedHandheldAsset.isValid)
						{
							return null;
						}
						break;
					case 0:
						return resolvedHandheldAsset.objectAnimation;
					}
					num = 0;
				}
			}
		}

		protected override float sourceAssetLength
		{
			get
			{
				StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = default;
								goto __obf_state_679_default;
				__obf_state_679_0:
					if ((UnityEngine.Object)(resolvedHandheldAsset.objectAnimation) != (UnityEngine.Object)(null))
					{
						goto __obf_state_679_1;
					}
					goto IL_0022;
				__obf_state_679_default:
					resolvedHandheldAsset = ((StoryFlowHandheldClip)(this)).ResolveAsset();
					if (resolvedHandheldAsset.isValid)
					{
						goto __obf_state_679_0;
					}
					goto IL_0022;
				__obf_state_679_1:
					{
						return ((AnimationClip)(resolvedHandheldAsset.objectAnimation)).length;
					}
				IL_0022:
					return 1913848805;


			}
		}

		internal unsafe StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset ResolveAsset()
		{
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = default;
			return ((StoryFlowHandheldClip)(this)).ResolveAsset(out *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&resolvedHandheldAsset)));
		}

		internal unsafe StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset ResolveAsset(out StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset rawAsset)
		{
			StoryFlowHandheldClipParams storyFlowHandheldClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowHandheldClipParams>)(this)).GetCfg();
			rawAsset = ((StoryFlowHandheldClipParams)(storyFlowHandheldClipParams)).ResolveAssetRaw();
			return ((StoryFlowHandheldClipParams)(storyFlowHandheldClipParams)).ApplySecondPassConfig(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rawAsset)));
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowHandheldClipParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowHandheldClipParams>)((Action<bool, StoryFlowHandheldClipParams>)((bool isOwningActorLayer, StoryFlowHandheldClipParams parameters) =>
			{
				((StoryFlowHandheldClipParams)(parameters)).GetDependencies((List<string>)(lstRes));
			})));
		}

		internal StoryFlowClipIdentity CreateClipIdentity()
		{
			return StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((Slate.ActionClip)(this)).root), (Slate.IDirectable)(((Slate.ActionClip)(this)).parent), (Slate.IDirectable)(this));
		}

		internal StoryFlowAnimationClipState SampleObjectAnimationState(StoryFlowClipIdentity clipIdentity, StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset asset, float localTime, float weight)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(asset.objectAnimation) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_002e;
				default:
					if (asset.isValid)
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 3:
					num3 = ((StoryFlowSourceSampledActorActionClip)(this)).GetSampleTime((localTime), (((AnimationClip)(asset.objectAnimation)).length));
					goto IL_007a;
				case 1:
					{
						float time = num2;
						return new StoryFlowAnimationClipState(clipIdentity, asset.objectAnimation, time, weight);
					}
					IL_007a:
					num2 = num3;
					num = 1;
					break;
					IL_002e:
					num3 = 1913848805;
					goto IL_007a;
				}
			}
		}

		internal StoryFlowAnimationClipState SampleHandOverrideState(StoryFlowClipIdentity clipIdentity, StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset asset, float localTime, float weight)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (asset.isValid)
					{
						num = 0;
						break;
					}
					goto IL_002a;
				case 0:
					if (asset.overrideTargets == StoryFlowHandOverrideTargets.None)
					{
						goto IL_002a;
					}
					obj2 = asset.handOverrideAnimation;
					goto IL_0049;
				case 2:
					{
						AnimationClip clip = (AnimationClip)obj;
						return new StoryFlowAnimationClipState(clipIdentity, clip, localTime, weight);
					}
					IL_002a:
					obj2 = null;
					goto IL_0049;
					IL_0049:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowHandheldClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
