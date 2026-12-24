namespace StoryFlowSequencer
{
	internal sealed class StoryFlowIKAdditiveTransition : StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>
	{
		private StoryFlowIKAdditiveTransitionTarget _transitionTarget;

		private float _originStrength;

		private StoryFlowIKAdditiveParams _originOffsets;

		public float strength { get; private set; }

		public StoryFlowIKAdditiveParams offsets { get; private set; }

		public StoryFlowIKAdditiveTransition()
		{
			((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).SetChannelLabel((string)("IK.Additive"));
		}

		public void SubmitLayerState(in StoryFlowIKAdditiveTransitionTarget target, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).SubmitTarget((target), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
		}

		public void AdvanceLayer()
		{
			((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).AdvanceTransition();
		}

		protected unsafe override bool ShouldIgnoreSubmission(StoryFlowIKAdditiveTransitionTarget target, StoryFlowTransitionMode transitionMode)
		{
						goto __obf_state_97_default;
			__obf_state_97_4:
				{
					ref readonly StoryFlowIKAdditiveParams reference = ref target.offsets;
					StoryFlowIKAdditiveTransitionTarget storyFlowIKAdditiveTransitionTarget = ((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).currentOutput;
					return ((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->Equals(in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveTransitionTarget.offsets)));
				}
			__obf_state_97_1:
				if (Mathf.Approximately((target.strength), (((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).currentOutput.strength)))
				{
					goto __obf_state_97_4;
				}
				goto IL_0026;
			__obf_state_97_default:
				if (((StoryFlowTransitionMode)((int)transitionMode)).IsContinuous())
				{
					goto __obf_state_97_0;
				}
				goto IL_0026;
			__obf_state_97_0:
				if (!((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).isTransitioning)
				{
					goto __obf_state_97_3;
				}
				goto IL_0026;
			__obf_state_97_3:
				if (((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).hasProducedOutput)
				{
					goto __obf_state_97_1;
				}
				goto IL_0026;
			__obf_state_97_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0026:
				goto __obf_state_97_2;


		}

		protected override bool HasTransitionOrigin(StoryFlowIKAdditiveTransitionTarget target)
		{
			return (byte)(1) != 0;
		}

		protected override void CaptureTransitionOrigin(StoryFlowIKAdditiveTransitionTarget target, bool wasTransitioning)
		{
			_originStrength = ((StoryFlowIKAdditiveTransition)(this)).strength;
			_originOffsets = ((StoryFlowIKAdditiveTransition)(this)).offsets;
		}

		protected override bool TryAdoptTransitionTarget(StoryFlowIKAdditiveTransitionTarget target, bool isNewTransition)
		{
			_transitionTarget = target;
			return (byte)(1) != 0;
		}

		protected unsafe override string DescribeTargetForDebug(StoryFlowIKAdditiveTransitionTarget target)
		{
			float num = target.strength;
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("strength="), (string)(num.ToString("0.###")), (string)(" maxOffset="), (string)(((StoryFlowIKAdditiveParams*)((nint)(&target.offsets)))->MaxPositionOffset.ToString("0.###")));
		}

		protected override void ApplyTargetImmediately(StoryFlowIKAdditiveTransitionTarget target, bool wasTransitioning)
		{
			((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).SetCurrentOutput((target));
			((StoryFlowIKAdditiveTransition)(this)).strength = (target.strength);
			((StoryFlowIKAdditiveTransition)(this)).offsets = (target.offsets);
		}

		protected unsafe override void PublishTransitionOutput(float weight, bool isComplete)
		{
			((StoryFlowIKAdditiveTransition)(this)).strength = (Mathf.LerpUnclamped((_originStrength), (_transitionTarget.strength), (weight)));
			((StoryFlowIKAdditiveTransition)(this)).offsets = (StoryFlowIKAdditiveParams.LerpUnclamped(in *(StoryFlowIKAdditiveParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _originOffsets)), in *(StoryFlowIKAdditiveParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _transitionTarget.offsets)), (weight)));
		}

		protected override void CommitTransitionTargetAsStable()
		{
			((StoryFlowTransitionPipeline<StoryFlowIKAdditiveTransitionTarget>)(this)).SetCurrentOutput((_transitionTarget));
		}
	}
}
