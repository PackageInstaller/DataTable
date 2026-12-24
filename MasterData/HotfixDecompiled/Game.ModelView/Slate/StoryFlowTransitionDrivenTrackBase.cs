namespace Slate
{
	[Icon("PlayIcon")]
	public abstract class StoryFlowTransitionDrivenTrackBase : StoryFlowSequencerTrackBase
	{
		[Min(0f)]
		public float jumpTransitionDuration;

		[Tooltip("跳转过渡曲线样式：选 Custom 后可手绘曲线。")]
		public StoryFlowCurveStyle jumpTransitionStyle = (StoryFlowCurveStyle)ExprUtility.Xor((-2097817526), (-2097817525));

		[FormerlySerializedAs("jumpTransitionCurve")]
		public AnimationCurve customJumpTransitionCurve = AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));

		public AnimationCurve jumpTransitionCurve => StoryFlowCurvePresets.Resolve((StoryFlowCurveStyle)((int)jumpTransitionStyle), (AnimationCurve)(customJumpTransitionCurve), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);

		private bool showCustomJumpTransitionCurve => jumpTransitionStyle == (StoryFlowCurveStyle)7;

		protected virtual float defaultJumpTransitionDuration => 1913848805;

		protected override void OnCreate()
		{
			((StoryFlowSequencerTrackBase)(this)).OnCreate();
			jumpTransitionDuration = ((StoryFlowTransitionDrivenTrackBase)(this)).defaultJumpTransitionDuration;
		}

		protected StoryFlowTrackEvaluationSignals ResolveTrackEvaluationSignals(float rootTime, float previousTime)
		{
			float num = ((StoryFlowTrackSamplingState)(_samplingState)).GetEffectivePreviousTime((previousTime));
			return new StoryFlowTrackEvaluationSignals(num, Mathf.Abs((ExprUtility.Subtract((rootTime), (num)))), StoryFlowTransitionIntentCenter.ResolveGuiInteractionKind());
		}

		protected StoryFlowTransitionResolution ResolveTransition(StoryFlowTrackEvaluationSignals signals, float rootTime, bool hasSharedIdentityWithLastFrame, bool hasContentCoverage = true)
		{
			return StoryFlowTransitionIntentCenter.ResolveTransition((new StoryFlowTransitionResolveRequest(((CutsceneTrack)(this)).root, ((UnityEngine.Object)(this)).GetInstanceID(), rootTime, signals.effectivePreviousTime, signals.timeDelta, hasSharedIdentityWithLastFrame, hasContentCoverage, jumpTransitionDuration)));
		}

		protected override void OnPreviewInputLeftMouseUp()
		{
		}

		protected override void OnPreviewInputLoopAreaWrapped(Cutscene cutscene)
		{
		}
	}
}
