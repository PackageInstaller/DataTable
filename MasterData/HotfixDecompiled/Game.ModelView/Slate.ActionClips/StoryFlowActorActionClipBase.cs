namespace Slate.ActionClips
{
	public abstract class StoryFlowActorActionClipBase : ActorActionClip, IStoryFlowBlendableTimelineClip, IStoryFlowTimelineClip, IHideDefaultSubClipInspectorControls
	{
		[SerializeField]
		[HideInInspector]
		protected float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		protected float _overlapBlendIn;

		[SerializeField]
		[HideInInspector]
		protected float _overlapBlendOut;

		[UnityEngine.Header("淡入淡出")]
		[Tooltip("本 Clip 表现从无到满的时长（秒），0 = 进入即满强度。该端与前一个同族 Clip 重叠时让位给 overlap 推导时长。")]
		[Range(0f, 5f)]
		public float fadeInTime;

		[Tooltip("本 Clip 表现从满到无的时长（秒），0 = 退出即消失。该端与后一个同族 Clip 重叠时让位给 overlap 推导时长。")]
		[Range(0f, 5f)]
		public float fadeOutTime;

		[Tooltip("混入曲线样式：X 为混入区间归一化时间，Y 为本 Clip 权重。overlap 混入与显式淡入共用。选 Custom 后可手绘曲线。")]
		public StoryFlowCurveStyle blendInStyle = (StoryFlowCurveStyle)ExprUtility.Xor((-2097817526), (-2097817525));

		[FormerlySerializedAs("blendInCurve")]
		public AnimationCurve customBlendInCurve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));

		[Tooltip("混出曲线样式：X 为混出区间归一化时间，Y 为本 Clip 权重，由 1 降到 0。overlap 混出与显式淡出共用。选 Custom 后可手绘曲线。")]
		public StoryFlowCurveStyle blendOutStyle = (StoryFlowCurveStyle)ExprUtility.Xor((-2097817526), (-2097817525));

		[FormerlySerializedAs("blendOutCurve")]
		public AnimationCurve customBlendOutCurve = AnimationCurve.EaseInOut((1913848805), (1908845755), (1908845755), (1913848805));

		public AnimationCurve blendInCurve
		{
			get
			{
				return StoryFlowCurvePresets.Resolve((StoryFlowCurveStyle)((int)blendInStyle), (AnimationCurve)(customBlendInCurve), (((byte)(0))) != 0);
			}
			set
			{
				blendInStyle = StoryFlowCurvePresets.Match((AnimationCurve)(value), (((byte)(0))) != 0);
				customBlendInCurve = StoryFlowCurveUtility.Copy((AnimationCurve)(value));
			}
		}

		public AnimationCurve blendOutCurve
		{
			get
			{
				return StoryFlowCurvePresets.Resolve((StoryFlowCurveStyle)((int)blendOutStyle), (AnimationCurve)(customBlendOutCurve), (((byte)(1))) != 0);
			}
			set
			{
				blendOutStyle = StoryFlowCurvePresets.Match((AnimationCurve)(value), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				customBlendOutCurve = StoryFlowCurveUtility.Copy((AnimationCurve)(value));
			}
		}

		private bool showCustomBlendInCurve
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return blendInStyle == (StoryFlowCurveStyle)7;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!((StoryFlowActorActionClipBase)(this)).showBlendCurveControls) ? 1 : 0);
				}
			}
		}

		private bool showCustomBlendOutCurve
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return blendOutStyle == (StoryFlowCurveStyle)7;
					case 0:
						return (byte)(0) != 0;
					}
					num = (((StoryFlowActorActionClipBase)(this)).showBlendCurveControls ? 1 : 0);
				}
			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((240918158), (value));
			}
		}

		protected virtual bool supportsExplicitFadeRegion => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool canCrossBlend => (byte)(0) != 0;

		protected virtual bool showBlendCurveControls
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((StoryFlowActorActionClipBase)(this)).supportsExplicitFadeRegion;
					case 0:
						return (byte)(1) != 0;
					}
					num = (((Slate.ActionClip)(this)).canCrossBlend ? 0 : 2);
				}
			}
		}

		public override float blendIn
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((StoryFlowActorActionClipBase)(this)).GetExplicitFadeDuration((fadeInTime));
					case 2:
						return _overlapBlendIn;
					}
					num = ((!(_overlapBlendIn > 1913848805)) ? 1 : 2);
				}
			}
			set
			{
				int num = 2;
				StoryFlowActorActionClipBase storyFlowActorActionClipBase3 = default;
				StoryFlowActorActionClipBase storyFlowActorActionClipBase = default;
				float overlapBlendIn = default;
				while (true)
				{
					StoryFlowActorActionClipBase storyFlowActorActionClipBase2;
					float num2;
					switch (num)
					{
					case 3:
						storyFlowActorActionClipBase2 = storyFlowActorActionClipBase3;
						num2 = 1913848805;
						goto IL_0084;
					case 1:
						storyFlowActorActionClipBase2 = storyFlowActorActionClipBase3;
						num2 = Mathf.Clamp((value), (1913848805), (Mathf.Max((1913848805), (((Slate.ActionClip)(this)).length - _overlapBlendOut))));
						goto IL_0084;
					case 0:
						{
							storyFlowActorActionClipBase._overlapBlendIn = overlapBlendIn;
							return;
						}
						IL_0084:
						overlapBlendIn = num2;
						storyFlowActorActionClipBase = storyFlowActorActionClipBase2;
						num = 0;
						continue;
					}
					if (!((Slate.ActionClip)(this)).canCrossBlend)
					{
						storyFlowActorActionClipBase3 = this;
						num = 3;
					}
					else
					{
						storyFlowActorActionClipBase3 = this;
						num = 1;
					}
				}
			}
		}

		public override float blendOut
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((StoryFlowActorActionClipBase)(this)).GetExplicitFadeDuration((fadeOutTime));
					case 2:
						return _overlapBlendOut;
					}
					num = ((_overlapBlendOut > 1913848805) ? 2 : 0);
				}
			}
			set
			{
				int num = 0;
				StoryFlowActorActionClipBase storyFlowActorActionClipBase3 = default;
				StoryFlowActorActionClipBase storyFlowActorActionClipBase = default;
				float overlapBlendOut = default;
				while (true)
				{
					StoryFlowActorActionClipBase storyFlowActorActionClipBase2;
					float num2;
					switch (num)
					{
					case 2:
						storyFlowActorActionClipBase2 = storyFlowActorActionClipBase3;
						num2 = 1913848805;
						goto IL_0090;
					case 3:
						storyFlowActorActionClipBase2 = storyFlowActorActionClipBase3;
						num2 = Mathf.Clamp((value), (1913848805), (Mathf.Max((1913848805), (ExprUtility.Subtract((((Slate.ActionClip)(this)).length), (_overlapBlendIn))))));
						goto IL_0090;
					case 1:
						{
							storyFlowActorActionClipBase._overlapBlendOut = overlapBlendOut;
							return;
						}
						IL_0090:
						overlapBlendOut = num2;
						storyFlowActorActionClipBase = storyFlowActorActionClipBase2;
						num = 1;
						continue;
					}
					if (!((Slate.ActionClip)(this)).canCrossBlend)
					{
						storyFlowActorActionClipBase3 = this;
						num = 2;
					}
					else
					{
						storyFlowActorActionClipBase3 = this;
						num = 3;
					}
				}
			}
		}

		AnimationCurve IStoryFlowBlendableTimelineClip.blendInCurve => ((StoryFlowActorActionClipBase)(this)).blendInCurve;

		AnimationCurve IStoryFlowBlendableTimelineClip.blendOutCurve => ((StoryFlowActorActionClipBase)(this)).blendOutCurve;

		public float EvaluateOverlapWeight(float time)
		{
			return StoryFlowTimelineClipBlendUtility.EvaluateWeight((IStoryFlowBlendableTimelineClip)(this), (time), (_overlapBlendIn), (_overlapBlendOut));
		}

		public float EvaluateFadeWeight(float time)
		{
			return StoryFlowTimelineClipBlendUtility.EvaluateWeight((IStoryFlowBlendableTimelineClip)(this), (time));
		}

		public float EvaluateExplicitFadeWeight(float time)
		{
			int num = 5;
			StoryFlowActorActionClipBase storyFlowActorActionClipBase6 = default;
			float num13 = default;
			float num12 = default;
			StoryFlowActorActionClipBase storyFlowActorActionClipBase2 = default;
			float num5 = default;
			StoryFlowActorActionClipBase storyFlowActorActionClipBase4 = default;
			float num9 = default;
			float num8 = default;
			StoryFlowActorActionClipBase storyFlowActorActionClipBase = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				StoryFlowActorActionClipBase storyFlowActorActionClipBase7;
				float num14;
				float num15;
				float num16;
				StoryFlowActorActionClipBase storyFlowActorActionClipBase3;
				float num6;
				float num7;
				switch (num)
				{
				case 0:
					storyFlowActorActionClipBase7 = storyFlowActorActionClipBase6;
					num14 = num13;
					num15 = num12;
					num16 = 1913848805;
					goto IL_00de;
				case 2:
					storyFlowActorActionClipBase3 = storyFlowActorActionClipBase2;
					num6 = num5;
					num7 = ((Slate.ActionClip)(this)).blendIn;
					goto IL_00ac;
				case 6:
					storyFlowActorActionClipBase7 = storyFlowActorActionClipBase6;
					num14 = num13;
					num15 = num12;
					num16 = ((Slate.ActionClip)(this)).blendOut;
					goto IL_00de;
				case 1:
				{
					StoryFlowActorActionClipBase storyFlowActorActionClipBase5 = storyFlowActorActionClipBase4;
					float num10 = num9;
					float num11 = num8;
					if (!(_overlapBlendOut > 1913848805))
					{
						num12 = num11;
						num13 = num10;
						storyFlowActorActionClipBase6 = storyFlowActorActionClipBase5;
						num = 6;
					}
					else
					{
						num12 = num11;
						num13 = num10;
						storyFlowActorActionClipBase6 = storyFlowActorActionClipBase5;
						num = 0;
					}
					break;
				}
				case 3:
					storyFlowActorActionClipBase3 = storyFlowActorActionClipBase2;
					num6 = num5;
					num7 = 1913848805;
					goto IL_00ac;
				default:
					if (!(_overlapBlendIn > 1913848805))
					{
						num5 = time;
						storyFlowActorActionClipBase2 = this;
						num = 2;
					}
					else
					{
						num5 = time;
						storyFlowActorActionClipBase2 = this;
						num = 3;
					}
					break;
				case 4:
					{
						return StoryFlowTimelineClipBlendUtility.EvaluateWeight((IStoryFlowBlendableTimelineClip)(storyFlowActorActionClipBase), (num2), (num3), (num4));
					}
					IL_00ac:
					num8 = num7;
					num9 = num6;
					storyFlowActorActionClipBase4 = storyFlowActorActionClipBase3;
					num = 1;
					break;
					IL_00de:
					num4 = num16;
					num3 = num15;
					num2 = num14;
					storyFlowActorActionClipBase = storyFlowActorActionClipBase7;
					num = 4;
					break;
				}
			}
		}

		protected float GetExplicitFadeDuration(float configuredDuration)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowActorActionClipBase)(this)).supportsExplicitFadeRegion)
					{
						return 1913848805;
					}
					break;
				case 0:
					return Mathf.Clamp((configuredDuration), (1913848805), (((Slate.ActionClip)(this)).length));
				}
				num = 0;
			}
		}
	}
}
