namespace Slate.ActionClips
{
	[Name("StoryFlow 呼吸层Clip")]
	[Description("呼吸层 Clip，行为与普通动画 Clip 一致，可在专用呼吸层轨道中进行重叠、跳转和混合。")]
	[Attachable(new System.Type[] { typeof(StoryFlowBreathingAnimationTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowBreathingAnimationClip : StoryFlowBlendableAnimationClip, IStoryFlowPolymorphicActorActionClip<StoryFlowBreathingAnimationParams>, ICutscenePreload
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowBreathingAnimationParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowBreathingAnimationParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowBreathingAnimationParams> polymorphicConfig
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
				StoryFlowBreathingAnimationClipRef animationClipRef = default;
								goto __obf_state_661_default;
				__obf_state_661_2:
					{
						string text = StoryFlowSequencerConfigManager.GetBreathingAnimationDisplayName((animationClipRef.configId));
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
						goto IL_0069;
					}
				__obf_state_661_default:
					animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowBreathingAnimationParams>)(this)).GetCfg().animationClipRef;
					if (animationClipRef != null)
					{
						goto __obf_state_661_0;
					}
					goto IL_0069;
				__obf_state_661_0:
					if (((StoryFlowConfigurableAssetRef<AnimationClip>)(animationClipRef)).isConfigDriven)
					{
						goto __obf_state_661_2;
					}
					goto IL_0069;
				__obf_state_661_1:
					{
						return ((StoryFlowBlendableAnimationClip)(this)).info;
					}
				IL_0069:
					goto __obf_state_661_1;


			}
		}

		public override AnimationClip playableAnimationClip
		{
			get
			{
				int num = 1;
				StoryFlowBreathingAnimationClipRef animationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
						animationClipRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowBreathingAnimationParams>)(this)).GetCfg().animationClipRef;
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

		protected override bool timelineLengthControlsSourceRange => (byte)(0) != 0;

		protected override bool supportsExplicitFadeRegion => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override bool showSourceRangeControls => (byte)(0) != 0;

		protected override bool showSourcePlaybackModeControls => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool forceFullSourceRange => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override void ResolveRealtimeLoopRange(out float loopStartTime, out float loopDuration, out float sourceLength)
		{
			int num = 1;
			ref float reference3 = default;
			AnimationClip animationClip = default;
			ref float reference = default;
			float num2 = default;
			while (true)
			{
				ref float reference2;
				float num3;
				switch (num)
				{
				case 2:
					reference2 = ref reference3;
					num3 = 240918158;
					goto IL_007a;
				case 0:
					reference2 = ref reference3;
					num3 = Mathf.Max((240918158), (((AnimationClip)(animationClip)).length));
					goto IL_007a;
				case 3:
					{
						reference = num2;
						loopStartTime = 1913848805;
						loopDuration = sourceLength;
						return;
					}
					IL_007a:
					num2 = num3;
					reference = ref reference2;
					num = 3;
					continue;
				}
				animationClip = ((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip;
				if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					reference3 = ref sourceLength;
					num = 2;
				}
				else
				{
					reference3 = ref sourceLength;
					num = 0;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowBreathingAnimationParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowBreathingAnimationParams>)((Action<bool, StoryFlowBreathingAnimationParams>)((bool isOwningActorLayer, StoryFlowBreathingAnimationParams parameters) =>
			{
				int num = 1;
				StoryFlowBreathingAnimationClipRef storyFlowBreathingAnimationClipRef = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						StoryFlowBreathingAnimationClipRef animationClipRef = parameters.animationClipRef;
						if (animationClipRef == null)
						{
							storyFlowBreathingAnimationClipRef = animationClipRef;
							num = 2;
						}
						else
						{
							storyFlowBreathingAnimationClipRef = animationClipRef;
							num = 0;
						}
						break;
					}
					case 2:
						return;
					case 0:
						((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowBreathingAnimationClipRef)).AppendDependencyKey((List<string>)(lstRes));
						return;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowBreathingAnimationParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
