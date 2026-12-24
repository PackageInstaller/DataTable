namespace Slate.ActionClips
{
	public abstract class StoryFlowBlendableDirectorActionClip : DirectorActionClip, IStoryFlowBlendableTimelineClip, IStoryFlowTimelineClip
	{
		[SerializeField]
		[HideInInspector]
		protected float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		protected float _blendIn;

		[SerializeField]
		[HideInInspector]
		protected float _blendOut;

		[Tooltip("混入曲线样式：X 为 overlap 归一化时间，Y 为本 Clip 权重。选 Custom 后可手绘曲线。")]
		public StoryFlowCurveStyle blendInStyle = (StoryFlowCurveStyle)ExprUtility.Xor((-2097817526), (-2097817525));

		[FormerlySerializedAs("blendInCurve")]
		public AnimationCurve customBlendInCurve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));

		[Tooltip("混出曲线样式：X 为 overlap 归一化时间，Y 为本 Clip 权重，由 1 降到 0。选 Custom 后可手绘曲线。")]
		public StoryFlowCurveStyle blendOutStyle = (StoryFlowCurveStyle)(1);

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
				blendInStyle = StoryFlowCurvePresets.Match((AnimationCurve)(value), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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

		private bool showCustomBlendInCurve => blendInStyle == (StoryFlowCurveStyle)7;

		private bool showCustomBlendOutCurve => blendOutStyle == (StoryFlowCurveStyle)7;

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

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = Mathf.Clamp((value), (1913848805), (Mathf.Max((1913848805), (((Slate.ActionClip)(this)).length - ((Slate.ActionClip)(this)).blendOut))));
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = Mathf.Clamp((value), (1913848805), (Mathf.Max((1913848805), (ExprUtility.Subtract((((Slate.ActionClip)(this)).length), (((Slate.ActionClip)(this)).blendIn))))));
			}
		}

		public override bool canCrossBlend => (byte)(1) != 0;

		AnimationCurve IStoryFlowBlendableTimelineClip.blendInCurve => ((StoryFlowBlendableDirectorActionClip)(this)).blendInCurve;

		AnimationCurve IStoryFlowBlendableTimelineClip.blendOutCurve => ((StoryFlowBlendableDirectorActionClip)(this)).blendOutCurve;

		protected StoryFlowClipIdentity CreateClipIdentity()
		{
			return StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((Slate.ActionClip)(this)).root), (Slate.IDirectable)(((Slate.ActionClip)(this)).parent), (Slate.IDirectable)(this));
		}

		public float EvaluateWeight(float localTime)
		{
			return StoryFlowTimelineClipBlendUtility.EvaluateWeight((IStoryFlowBlendableTimelineClip)(this), (localTime));
		}

		public float GetActiveBlendDuration(float localTime)
		{
			return StoryFlowTimelineClipBlendUtility.GetActiveBlendDuration((IStoryFlowBlendableTimelineClip)(this), (localTime));
		}

		protected abstract void OnBlendableClipTick();

		protected override void OnEnter()
		{
			((StoryFlowBlendableDirectorActionClip)(this)).OnBlendableClipTick();
		}

		protected override void OnReverseEnter()
		{
			((StoryFlowBlendableDirectorActionClip)(this)).OnBlendableClipTick();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			((StoryFlowBlendableDirectorActionClip)(this)).OnBlendableClipTick();
		}

		protected override void OnReverse()
		{
			((StoryFlowBlendableDirectorActionClip)(this)).OnBlendableClipTick();
		}
	}
}
