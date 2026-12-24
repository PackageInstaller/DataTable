namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralMouthTransition : StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>
	{
		private object _transitionOwner;

		private StoryFlowProceduralMouthTarget _originSnapshot;

		private StoryFlowProceduralMouthTarget _currentTarget;

		private StoryFlowProceduralMouthTarget _visibleOutput;

		public StoryFlowProceduralMouthTarget currentVisibleOutput => _visibleOutput;

		public bool isTransitionActive => ((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).isTransitioning;

		public float transitionNormalizedTimeForDebug
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).isTransitioning)
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).transitionNormalizedTime;
					}
					num = 0;
				}
			}
		}

		public StoryFlowProceduralMouthTransition()
		{
			((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).SetChannelLabel((string)("ProceduralMouth"));
		}

		public void Submit(in StoryFlowProceduralMouthTarget target, StoryFlowTransitionMode mode, float duration, AnimationCurve curve)
		{
			((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).SubmitTarget((target), (StoryFlowTransitionMode)((int)mode), (duration), (AnimationCurve)(curve));
		}

		public void Advance()
		{
			((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).AdvanceTransition();
		}

		public bool IsActiveFor(object owner)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return object.Equals(_transitionOwner, owner);
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).isTransitioning) ? 1 : 2);
			}
		}

		public void ReleaseIfOwned(object owner)
		{
						goto __obf_state_115_default;
			__obf_state_115_2:
				if (object.Equals(_transitionOwner, owner))
				{
					goto __obf_state_115_1;
				}
				return;
			__obf_state_115_default:
				if (((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).isTransitioning)
				{
					goto __obf_state_115_2;
				}
				return;
			__obf_state_115_1:
				((StoryFlowProceduralMouthTransition)(this)).Clear();
				return;


		}

		public void Clear()
		{
			_transitionOwner = null;
			_originSnapshot = default;
			_currentTarget = default;
			((StoryFlowProceduralMouthTransition)(this)).ClearTargetState();
			((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).ClearTransitionState();
		}

		protected override string DescribeTargetForDebug(StoryFlowProceduralMouthTarget target)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 0:
					text = target.displayName;
					goto IL_0048;
				default:
					if (string.IsNullOrEmpty(target.displayName))
					{
						text = "<未命名轨道>";
						goto IL_0048;
					}
					num = 0;
					break;
				case 2:
					{
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)("#"), (string)(target.sourceId.ToString()));
					}
					IL_0048:
					obj = text;
					num = 2;
					break;
				}
			}
		}

		protected override void CaptureTransitionOrigin(StoryFlowProceduralMouthTarget target, bool wasTransitioning)
		{
			_originSnapshot = _visibleOutput;
			_transitionOwner = target.owner;
		}

		protected override bool TryAdoptTransitionTarget(StoryFlowProceduralMouthTarget target, bool isNewTransition)
		{
			_currentTarget = target;
			return (byte)(1) != 0;
		}

		protected override void ApplyTargetImmediately(StoryFlowProceduralMouthTarget target, bool wasTransitioning)
		{
			_transitionOwner = null;
			_originSnapshot = default;
			_currentTarget = default;
			((StoryFlowProceduralMouthTransition)(this)).ClearTargetState();
			((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).SetCurrentOutput((target));
			_visibleOutput = target;
		}

		protected unsafe override void PublishTransitionOutput(float weight, bool isComplete)
		{
			_visibleOutput = StoryFlowProceduralMouthTransition.LerpTarget(in *(StoryFlowProceduralMouthTarget*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _originSnapshot)), in *(StoryFlowProceduralMouthTarget*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _currentTarget)), (weight));
		}

		protected override void CommitTransitionTargetAsStable()
		{
			((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).SetCurrentOutput((_currentTarget));
			_visibleOutput = _currentTarget;
			_transitionOwner = null;
			_originSnapshot = default;
			_currentTarget = default;
			((StoryFlowProceduralMouthTransition)(this)).ClearTargetState();
		}

		protected override void PublishStableOutput()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_visibleOutput = ((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).currentOutput;
					return;
				}
				if (((StoryFlowTransitionPipeline<StoryFlowProceduralMouthTarget>)(this)).hasProducedOutput)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ClearTargetState()
		{
		}

		private static StoryFlowProceduralMouthTarget LerpTarget(in StoryFlowProceduralMouthTarget origin, in StoryFlowProceduralMouthTarget target, float weight)
		{
			return new StoryFlowProceduralMouthTarget
			{
				owner = target.owner,
				sourceId = target.sourceId,
				displayName = target.displayName,
				dialogueId = target.dialogueId,
				vowelRatioA = Mathf.Lerp((origin.vowelRatioA), (target.vowelRatioA), (weight)),
				vowelRatioI = Mathf.Lerp((origin.vowelRatioI), (target.vowelRatioI), (weight)),
				vowelRatioU = Mathf.Lerp((origin.vowelRatioU), (target.vowelRatioU), (weight)),
				vowelRatioE = Mathf.Lerp((origin.vowelRatioE), (target.vowelRatioE), (weight)),
				vowelRatioO = Mathf.Lerp((origin.vowelRatioO), (target.vowelRatioO), (weight)),
				volume = Mathf.Lerp((origin.volume), (target.volume), (weight)),
				weight = Mathf.Lerp((origin.weight), (target.weight), (weight)),
				hasOverride = target.hasOverride
			};
		}
	}
}
