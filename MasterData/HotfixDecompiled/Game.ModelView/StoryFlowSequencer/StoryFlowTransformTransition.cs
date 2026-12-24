namespace StoryFlowSequencer
{
	internal sealed class StoryFlowTransformTransition : StoryFlowTransitionPipeline<StoryFlowTransformState>
	{
		private readonly StoryFlowTransformRuntime _runtime;

		private StoryFlowTransformState _from;

		private StoryFlowTransformState _target;

		private StoryFlowTransformState _visible;

		public StoryFlowTransformState target => _target;

		public StoryFlowTransformState visible => _visible;

		public StoryFlowTransformTransition(StoryFlowTransformRuntime runtime)
		{
			_runtime = runtime;
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).SetChannelLabel((string)("Transform"));
		}

		public void SetActorDebugLabel(string label)
		{
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).SetChannelLabel((string)(label));
		}

		public void SetTarget(StoryFlowTransformState targetState, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).SubmitTarget((targetState), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
		}

		public void Update()
		{
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).AdvanceTransition();
		}

		public void Clear()
		{
			_from = StoryFlowTransformState.Invalid;
			_target = StoryFlowTransformState.Invalid;
			_visible = StoryFlowTransformState.Invalid;
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).ClearProducedOutput();
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).ClearTransitionState();
		}

		protected override bool ShouldIgnoreSubmission(StoryFlowTransformState target, StoryFlowTransitionMode transitionMode)
		{
			return (target.isValid ? 1 : 0) == 0;
		}

		protected override void CaptureTransitionOrigin(StoryFlowTransformState target, bool wasTransitioning)
		{
			int num;
			if (wasTransitioning)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				_from = _visible;
				return;
			}
			((StoryFlowTransformTransition)(this)).Update();
			goto IL_002a;
		}

		protected override bool TryAdoptTransitionTarget(StoryFlowTransformState target, bool isNewTransition)
		{
			_target = target;
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).SetCurrentOutput((target));
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected override void ApplyTargetImmediately(StoryFlowTransformState target, bool wasTransitioning)
		{
			_target = target;
			_visible = target;
			_from = target;
			((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).SetCurrentOutput((target));
		}

		protected override void PublishTransitionOutput(float weight, bool isComplete)
		{
			if (isComplete)
			{
				return;
			}
			int num = 0;
			StoryFlowTransformRuntime storyFlowTransformRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((StoryFlowTransformRuntime)(storyFlowTransformRuntime)).ApplyTransformState((_visible));
					return;
				}
				_visible = StoryFlowTransformTransition.BlendStates((_from), (_target), (weight));
				StoryFlowTransformRuntime runtime = _runtime;
				if (runtime == null)
				{
					storyFlowTransformRuntime = runtime;
					num = 1;
				}
				else
				{
					storyFlowTransformRuntime = runtime;
					num = 2;
				}
			}
		}

		protected override void CommitTransitionTargetAsStable()
		{
			int num = 1;
			StoryFlowTransformRuntime storyFlowTransformRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((StoryFlowTransformRuntime)(storyFlowTransformRuntime)).ApplyTransformState((_target));
					return;
				}
				_visible = _target;
				((StoryFlowTransitionPipeline<StoryFlowTransformState>)(this)).SetCurrentOutput((_target));
				StoryFlowTransformRuntime runtime = _runtime;
				if (runtime == null)
				{
					storyFlowTransformRuntime = runtime;
					num = 2;
				}
				else
				{
					storyFlowTransformRuntime = runtime;
					num = 0;
				}
			}
		}

		protected override void PublishStableOutput()
		{
						goto __obf_state_128_default;
			__obf_state_128_default:
				if (_visible.isValid)
				{
					goto __obf_state_128_0;
				}
				return;
			__obf_state_128_0:
				if (_runtime != null)
				{
					goto __obf_state_128_2;
				}
				return;
			__obf_state_128_2:
				((StoryFlowTransformRuntime)(_runtime)).ApplyTransformState((_visible));
				return;


		}

		private unsafe static StoryFlowTransformState BlendStates(StoryFlowTransformState from, StoryFlowTransformState to, float weight)
		{
			int num = 1;
			StoryFlowTransformStateWeightedBlend storyFlowTransformStateWeightedBlend = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowTransformStateWeightedBlend = StoryFlowTransformStateWeightedBlend.Create();
					((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Accumulate((from), (1908845755 - weight));
					((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Accumulate((to), (weight));
					if (!((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->hasAnyContribution)
					{
						return to;
					}
					break;
				case 0:
					return ((StoryFlowTransformStateWeightedBlend*)((nint)(&storyFlowTransformStateWeightedBlend)))->Resolve();
				}
				num = 0;
			}
		}
	}
}
