namespace StoryFlowSequencer
{
	internal sealed class StoryFlowIKLayerTransition : StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>
	{
		private StoryFlowIKLayerTransitionTarget _transitionTarget;

		private float _originHeight;

		private float _originStrength;

		public float visibleHeight { get; private set; }

		public float strength { get; private set; }

		public StoryFlowIKLayerTransition(string channelLabel)
		{
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).SetChannelLabel((string)(channelLabel));
		}

		public void SubmitLayerState(in StoryFlowIKLayerTransitionTarget target, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).SubmitTarget((target), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
		}

		public void AdvanceLayer()
		{
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).AdvanceTransition();
		}

		public void ClearLayer()
		{
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).ClearProducedOutput();
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).ClearTransitionState();
			((StoryFlowIKLayerTransition)(this)).visibleHeight = (1913848805);
			((StoryFlowIKLayerTransition)(this)).strength = (1913848805);
			_transitionTarget = default;
			_originHeight = 1913848805;
			_originStrength = 1913848805;
		}

		protected override bool ShouldIgnoreSubmission(StoryFlowIKLayerTransitionTarget target, StoryFlowTransitionMode transitionMode)
		{
						goto __obf_state_105_default;
			__obf_state_105_1:
				return Mathf.Approximately((target.strength), (((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).currentOutput.strength));
			__obf_state_105_default:
				if (((StoryFlowTransitionMode)((int)transitionMode)).IsContinuous())
				{
					goto __obf_state_105_3;
				}
				goto IL_00a8;
			__obf_state_105_3:
				if (!((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).isTransitioning)
				{
					goto __obf_state_105_0;
				}
				goto IL_00a8;
			__obf_state_105_0:
				if (((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).hasProducedOutput)
				{
					goto __obf_state_105_4;
				}
				goto IL_00a8;
			__obf_state_105_4:
				if (Mathf.Approximately((target.visibleHeight), (((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).currentOutput.visibleHeight)))
				{
					goto __obf_state_105_1;
				}
				goto IL_00a8;
			__obf_state_105_5:
				{
					return (byte)(0) != 0;
				}
			IL_00a8:
				goto __obf_state_105_5;


		}

		protected override bool HasTransitionOrigin(StoryFlowIKLayerTransitionTarget target)
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected override void CaptureTransitionOrigin(StoryFlowIKLayerTransitionTarget target, bool wasTransitioning)
		{
			_originHeight = ((StoryFlowIKLayerTransition)(this)).visibleHeight;
			_originStrength = ((StoryFlowIKLayerTransition)(this)).strength;
		}

		protected override bool TryAdoptTransitionTarget(StoryFlowIKLayerTransitionTarget target, bool isNewTransition)
		{
			_transitionTarget = target;
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected override string DescribeTargetForDebug(StoryFlowIKLayerTransitionTarget target)
		{
			float num = target.visibleHeight;
			string text = num.ToString("0.###");
			num = target.strength;
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("height="), (string)(text), (string)(" strength="), (string)(num.ToString("0.###")));
		}

		protected override void ApplyTargetImmediately(StoryFlowIKLayerTransitionTarget target, bool wasTransitioning)
		{
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).SetCurrentOutput((target));
			((StoryFlowIKLayerTransition)(this)).visibleHeight = (target.visibleHeight);
			((StoryFlowIKLayerTransition)(this)).strength = (target.strength);
		}

		protected override void PublishTransitionOutput(float weight, bool isComplete)
		{
			((StoryFlowIKLayerTransition)(this)).visibleHeight = (Mathf.LerpUnclamped((_originHeight), (_transitionTarget.visibleHeight), (weight)));
			((StoryFlowIKLayerTransition)(this)).strength = (Mathf.LerpUnclamped((_originStrength), (_transitionTarget.strength), (weight)));
		}

		protected override void CommitTransitionTargetAsStable()
		{
			((StoryFlowTransitionPipeline<StoryFlowIKLayerTransitionTarget>)(this)).SetCurrentOutput((_transitionTarget));
		}
	}
}
