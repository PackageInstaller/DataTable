namespace StoryFlowSequencer
{
	public abstract class StoryFlowClipStateTransitionBase : StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>
	{
		protected static readonly StoryFlowAnimationClipState[] EmptyStates = new StoryFlowAnimationClipState[0];

		private readonly List<StoryFlowAnimationClipState> _transitionToStates = new List<StoryFlowAnimationClipState>();

		private StoryFlowPendingGraphOp _pendingGraphOp;

		public StoryFlowPendingGraphOp pendingGraphOp => _pendingGraphOp;

		public void SetPoseStates(IList<StoryFlowAnimationClipState> states, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			int num = 1;
			IList<StoryFlowAnimationClipState> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = states;
					if (list == null)
					{
						list = EmptyStates;
					}
					break;
				case 0:
					((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).SubmitTarget((IList<StoryFlowAnimationClipState>)(list), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
					return;
				}
				num = 0;
			}
		}

		public void FlushToGraph()
		{
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).AdvanceTransition();
		}

		public void MarkStablePoseDirty()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_pendingGraphOp = (StoryFlowPendingGraphOp)(1);
					return;
				}
				if (!((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).isTransitioning)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected void ClearClipStateTransition()
		{
			_transitionToStates.Clear();
			_pendingGraphOp = (StoryFlowPendingGraphOp)(0);
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).ClearProducedOutput();
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).ClearTransitionState();
		}

		protected void ResyncAfterGraphRebuilt()
		{
			int num = 1;
			StoryFlowClipStateTransitionBase storyFlowClipStateTransitionBase3 = default;
			StoryFlowClipStateTransitionBase storyFlowClipStateTransitionBase = default;
			int num2 = default;
			while (true)
			{
				StoryFlowClipStateTransitionBase storyFlowClipStateTransitionBase2;
				int num3;
				switch (num)
				{
				case 0:
					storyFlowClipStateTransitionBase2 = storyFlowClipStateTransitionBase3;
					num3 = 0;
					goto IL_0074;
				case 2:
					storyFlowClipStateTransitionBase2 = storyFlowClipStateTransitionBase3;
					num3 = 2;
					goto IL_0074;
				case 3:
					{
						storyFlowClipStateTransitionBase._pendingGraphOp = (StoryFlowPendingGraphOp)num2;
						return;
					}
					IL_0074:
					num2 = num3;
					storyFlowClipStateTransitionBase = storyFlowClipStateTransitionBase2;
					num = 3;
					continue;
				}
				((StoryFlowClipStateTransitionBase)(this)).WriteStablePoseToGraph((IList<StoryFlowAnimationClipState>)(((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput));
				if (!((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).isTransitioning)
				{
					storyFlowClipStateTransitionBase3 = this;
					num = 0;
				}
				else
				{
					storyFlowClipStateTransitionBase3 = this;
					num = 2;
				}
			}
		}

		protected abstract bool HasGraphPose();

		protected abstract void WriteStablePoseToGraph(IList<StoryFlowAnimationClipState> states);

		protected abstract void BeginGraphTransition(IList<StoryFlowAnimationClipState> toStates);

		protected abstract void UpdateGraphTransitionTarget(IList<StoryFlowAnimationClipState> toStates);

		protected abstract void SetGraphTransitionWeight(float weight);

		protected override IList<StoryFlowAnimationClipState> CloneForStorage(IList<StoryFlowAnimationClipState> target)
		{
			if (target != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return new List<StoryFlowAnimationClipState>(target);
					}
					if (target.Count == 0)
					{
						break;
					}
					num = 0;
				}
			}
			return EmptyStates;
		}

		protected override bool ShouldIgnoreSubmission(IList<StoryFlowAnimationClipState> target, StoryFlowTransitionMode transitionMode)
		{
						goto __obf_state_248_default;
			__obf_state_248_2:
				if (!((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).isTransitioning)
				{
					goto __obf_state_248_1;
				}
				goto IL_0050;
			__obf_state_248_default:
				if (((StoryFlowTransitionMode)((int)transitionMode)).IsContinuous())
				{
					goto __obf_state_248_2;
				}
				goto IL_0050;
			__obf_state_248_1:
				if (((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput != null)
				{
					goto __obf_state_248_4;
				}
				goto IL_0050;
			__obf_state_248_4:
				return StoryFlowAnimationStateUtility.AreStatesEquivalent((IList<StoryFlowAnimationClipState>)(target), (IList<StoryFlowAnimationClipState>)(((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			__obf_state_248_0:
				{
					return (byte)(0) != 0;
				}
			IL_0050:
				goto __obf_state_248_0;


		}

		protected override bool HasTransitionOrigin(IList<StoryFlowAnimationClipState> target)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((StoryFlowClipStateTransitionBase)(this)).HasGraphPose();
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).hasProducedOutput) ? 1 : 0);
			}
		}

		protected override void CaptureTransitionOrigin(IList<StoryFlowAnimationClipState> target, bool wasTransitioning)
		{
			if (!wasTransitioning)
			{
				return;
			}
						goto __obf_state_249_default;
			__obf_state_249_default:
				if (_pendingGraphOp == (StoryFlowPendingGraphOp)2)
				{
					goto __obf_state_249_0;
				}
				goto IL_0065;
			__obf_state_249_0:
				((StoryFlowClipStateTransitionBase)(this)).BeginGraphTransition((IList<StoryFlowAnimationClipState>)(_transitionToStates));
				_pendingGraphOp = (StoryFlowPendingGraphOp)(0);
				goto IL_0065;
			__obf_state_249_2:
				{
					((StoryFlowClipStateTransitionBase)(this)).SetGraphTransitionWeight((((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).transitionWeight));
					return;
				}
			IL_0065:
				goto __obf_state_249_2;


		}

		protected override bool TryAdoptTransitionTarget(IList<StoryFlowAnimationClipState> target, bool isNewTransition)
		{
			int num = (isNewTransition ? 1 : 2);
						goto __obf_state_250_default;
			__obf_state_250_0:
				_pendingGraphOp = (StoryFlowPendingGraphOp)3;
				goto IL_00d0;
			__obf_state_250_2:
				if (!StoryFlowAnimationStateUtility.AreStatesEquivalent((IList<StoryFlowAnimationClipState>)(target), (IList<StoryFlowAnimationClipState>)(_transitionToStates), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
				{
					goto __obf_state_250_4;
				}
				goto IL_00d0;
			__obf_state_250_default:
				StoryFlowAnimationStateUtility.CopyStates((IList<StoryFlowAnimationClipState>)(target), (List<StoryFlowAnimationClipState>)(_transitionToStates));
				_pendingGraphOp = (StoryFlowPendingGraphOp)2;
				return (byte)(1) != 0;
			__obf_state_250_4:
				StoryFlowAnimationStateUtility.CopyStates((IList<StoryFlowAnimationClipState>)(target), (List<StoryFlowAnimationClipState>)(_transitionToStates));
				if (_pendingGraphOp != (StoryFlowPendingGraphOp)2)
				{
					goto __obf_state_250_0;
				}
				goto IL_00d0;
			__obf_state_250_3:
				{
					return (byte)(1) != 0;
				}
			IL_00d0:
				goto __obf_state_250_3;


		}

		protected override void ApplyTargetImmediately(IList<StoryFlowAnimationClipState> target, bool wasTransitioning)
		{
						goto __obf_state_251_default;
			__obf_state_251_0:
				if (StoryFlowAnimationStateUtility.AreStatesEquivalent((IList<StoryFlowAnimationClipState>)(target), (IList<StoryFlowAnimationClipState>)(((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
				{
					return;
				}
				goto IL_0059;
			__obf_state_251_default:
				_transitionToStates.Clear();
				if (!wasTransitioning)
				{
					goto __obf_state_251_0;
				}
				goto IL_0059;
			__obf_state_251_1:
				{
					((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).SetCurrentOutput((IList<StoryFlowAnimationClipState>)(target));
					_pendingGraphOp = (StoryFlowPendingGraphOp)(1);
					return;
				}
			IL_0059:
				goto __obf_state_251_1;


		}

		protected override void PublishTransitionOutput(float weight, bool isComplete)
		{
			int num = 2;
			StoryFlowPendingGraphOp storyFlowPendingGraphOp = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowClipStateTransitionBase)(this)).BeginGraphTransition((IList<StoryFlowAnimationClipState>)(_transitionToStates));
					goto IL_0073;
				case 3:
					((StoryFlowClipStateTransitionBase)(this)).UpdateGraphTransitionTarget((IList<StoryFlowAnimationClipState>)(_transitionToStates));
					goto IL_0073;
				default:
					storyFlowPendingGraphOp = _pendingGraphOp;
					num = ((storyFlowPendingGraphOp != (StoryFlowPendingGraphOp)2) ? 4 : 0);
					break;
				case 4:
					if (storyFlowPendingGraphOp != (StoryFlowPendingGraphOp)3)
					{
						goto IL_0073;
					}
					num = 3;
					break;
				case 1:
					{
						_pendingGraphOp = (StoryFlowPendingGraphOp)(0);
						((StoryFlowClipStateTransitionBase)(this)).SetGraphTransitionWeight((weight));
						return;
					}
					IL_0073:
					num = 1;
					break;
				}
			}
		}

		protected override void CommitTransitionTargetAsStable()
		{
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).SetCurrentOutput((IList<StoryFlowAnimationClipState>)(_transitionToStates));
			((StoryFlowClipStateTransitionBase)(this)).WriteStablePoseToGraph((IList<StoryFlowAnimationClipState>)(((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput));
			_pendingGraphOp = (StoryFlowPendingGraphOp)(0);
		}

		protected override void PublishStableOutput()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_pendingGraphOp != (StoryFlowPendingGraphOp)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					break;
				case 1:
					((StoryFlowClipStateTransitionBase)(this)).WriteStablePoseToGraph((IList<StoryFlowAnimationClipState>)(((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput));
					_pendingGraphOp = (StoryFlowPendingGraphOp)ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				num = 1;
			}
		}
	}
}
