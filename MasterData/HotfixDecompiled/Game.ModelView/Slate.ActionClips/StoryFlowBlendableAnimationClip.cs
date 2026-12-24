namespace Slate.ActionClips
{
	public abstract class StoryFlowBlendableAnimationClip : StoryFlowSourceSampledActorActionClip
	{
		public abstract AnimationClip playableAnimationClip { get; }

		public virtual bool mirrorAnimation => (byte)(0) != 0;

		public virtual bool useBodyBoneMask => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public virtual bool requestsSwitchBlink => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override string info
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Slate.ActionClip)(this)).info;
					case 0:
						return ((UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip)).name;
					}
					num = ((UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip) != (UnityEngine.Object)(null) ? 0 : 1);
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_665_default;
				__obf_state_665_2:
					if ((UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).Track) != (UnityEngine.Object)(null))
					{
						goto __obf_state_665_3;
					}
					goto IL_0076;
				__obf_state_665_3:
					return (UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip) != (UnityEngine.Object)(null);
				__obf_state_665_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_665_2;
					}
					goto IL_0076;
				__obf_state_665_1:
					{
						return (byte)(0) != 0;
					}
				IL_0076:
					goto __obf_state_665_1;


			}
		}

		protected override UnityEngine.Object sourceAsset => ((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip;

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
						if (!(UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((AnimationClip)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip)).length;
					}
					num = 0;
				}
			}
		}

		private StoryFlowAnimatorBlendTrackBase Track => ((Slate.ActionClip)(this)).parent as StoryFlowAnimatorBlendTrackBase;

		protected override bool OnInitialize()
		{
			return ((Slate.ActionClip)(this)).isValid;
		}

		protected override void OnEnter()
		{
			((StoryFlowAnimatorBlendTrackBase)(((StoryFlowBlendableAnimationClip)(this)).Track)).NotifyClipCoverageChanged();
		}

		protected override void OnReverseEnter()
		{
			((StoryFlowAnimatorBlendTrackBase)(((StoryFlowBlendableAnimationClip)(this)).Track)).NotifyClipCoverageChanged();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			((StoryFlowAnimatorBlendTrackBase)(((StoryFlowBlendableAnimationClip)(this)).Track)).NotifyClipCoverageChanged();
		}

		protected override void OnReverse()
		{
			((StoryFlowAnimatorBlendTrackBase)(((StoryFlowBlendableAnimationClip)(this)).Track)).NotifyClipCoverageChanged();
		}

		public override AnimationClip GetAnimationClip()
		{
			return ((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip;
		}

		public virtual void ResolveRealtimeLoopRange(out float loopStartTime, out float loopDuration, out float sourceLength)
		{
			int num = 1;
			ref float reference6 = default;
			float num9 = default;
			ref float reference3 = default;
			ref float reference5 = default;
			float num8 = default;
			float num6 = default;
			ref float reference = default;
			float num2 = default;
			while (true)
			{
				float num4;
				ref float reference2;
				float num3;
				ref float reference4;
				float num5;
				switch (num)
				{
				case 5:
				{
					reference6 = num9;
					float num10 = Mathf.Max((1913848805), (ExprUtility.Subtract((sourceLength), (240918158))));
					loopStartTime = Mathf.Clamp((sourceStartTime), (1913848805), (num10));
					if (sourceEndTime > 1913848805)
					{
						num4 = sourceEndTime;
						goto IL_014c;
					}
					num = 7;
					break;
				}
				case 2:
					reference2 = ref reference3;
					num3 = Mathf.Max((240918158), (((AnimationClip)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip)).length));
					goto IL_013d;
				default:
					if (!(UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip) != (UnityEngine.Object)(null))
					{
						reference3 = ref sourceLength;
						num = 0;
					}
					else
					{
						reference3 = ref sourceLength;
						num = 2;
					}
					break;
				case 4:
					reference4 = ref reference5;
					num5 = sourceLength;
					goto IL_0173;
				case 6:
				{
					float num7 = num8;
					num6 = Mathf.Max((240918158), (num7 - loopStartTime));
					if (!(num6 > sourceLength))
					{
						reference5 = ref loopDuration;
						num = 8;
					}
					else
					{
						reference5 = ref loopDuration;
						num = 4;
					}
					break;
				}
				case 8:
					reference4 = ref reference5;
					num5 = num6;
					goto IL_0173;
				case 7:
					num4 = sourceLength;
					goto IL_014c;
				case 0:
					reference2 = ref reference3;
					num3 = 240918158;
					goto IL_013d;
				case 3:
					{
						reference = num2;
						return;
					}
					IL_013d:
					num9 = num3;
					reference6 = ref reference2;
					num = 5;
					break;
					IL_0173:
					num2 = num5;
					reference = ref reference4;
					num = 3;
					break;
					IL_014c:
					num8 = num4;
					num = 6;
					break;
				}
			}
		}

		public override float GetAnimationTime()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(this)).playableAnimationClip) == (UnityEngine.Object)(null))
					{
						return 943836882;
					}
					break;
				case 1:
					return ((StoryFlowSourceSampledActorActionClip)(this)).GetSourceTime((ExprUtility.Subtract((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime), (((Slate.ActionClip)(this)).startTime))));
				}
				num = 1;
			}
		}
	}
}
