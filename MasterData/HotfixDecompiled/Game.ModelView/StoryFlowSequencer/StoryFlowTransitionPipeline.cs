namespace StoryFlowSequencer
{
	public abstract class StoryFlowTransitionPipeline<TTarget>
	{
		private bool _isTransitioning;

		private StoryFlowTransitionProgress _progress;

		private int _transitionStartCount;

		private StoryFlowTransitionPipelineDebugSnapshot _debugSnapshot;

		private string _channelLabel;

		private bool _hasProducedOutput;

		private TTarget _currentOutput;

		public bool isTransitioning => _isTransitioning;

		public StoryFlowTransitionPipelineDebugSnapshot debugSnapshot => _debugSnapshot;

		protected unsafe float transitionWeight => ((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->weight;

		protected unsafe float transitionNormalizedTime => ((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->normalizedTime;

		public bool hasProducedOutput => _hasProducedOutput;

		public TTarget currentOutput => _currentOutput;

		protected StoryFlowTransitionPipeline()
		{
			_channelLabel = GetType().Name;
		}

		protected unsafe void SubmitTarget(TTarget target, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			if (ShouldIgnoreSubmission(target, transitionMode))
			{
				return;
			}
			bool flag = _isTransitioning;
			bool flag2 = HasTransitionOrigin(target);
			StoryFlowTransitionRoute storyFlowTransitionRoute = StoryFlowTransitionDecisionPolicy.ResolveRoute((StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
			if (StoryFlowTransitionDebugger.ShouldLogPipeline((0)))
			{
				string text = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("["), (string)(_channelLabel), (string)("] frame="), (Time.frameCount), (string)(" SUBMIT mode="), (string)(transitionMode.ToString()), (string)(" duration="), (string)(transitionDuration.ToString("0.###")));
				string text2 = DescribeTargetForDebug(target);
				if (!string.IsNullOrEmpty(text2))
				{
					text = StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)(" target="), (string)(text2));
				}
			}
			if (storyFlowTransitionRoute == (StoryFlowTransitionRoute)ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				CaptureTransitionOrigin(target, flag);
				if (TryAdoptTransitionTarget(target, (byte)(1) != 0))
				{
					_isTransitioning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->Start((transitionDuration), (AnimationCurve)(transitionCurve));
					_transitionStartCount += 1;
					return;
				}
				storyFlowTransitionRoute = (StoryFlowTransitionRoute)(0);
			}
			else if (storyFlowTransitionRoute == (StoryFlowTransitionRoute)2)
			{
				if (TryAdoptTransitionTarget(target, (byte)(0) != 0))
				{
					((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->UpdateCurve((AnimationCurve)(transitionCurve));
					return;
				}
				storyFlowTransitionRoute = (StoryFlowTransitionRoute)ExprUtility.Multiply((-1691519837), (0));
			}
			ApplyTargetImmediately(target, flag);
			_isTransitioning = (byte)(0) != 0;
			((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->CompleteImmediately((AnimationCurve)(transitionCurve));
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		private void RecordSubmissionForDebug(StoryFlowTransitionMode submittedMode, float submittedDuration, bool ignored, bool hasTransitionOrigin, bool wasTransitioning, StoryFlowTransitionRoute resolvedRoute, StoryFlowTransitionRoute executedRoute)
		{
			_debugSnapshot = new StoryFlowTransitionPipelineDebugSnapshot(submittedMode, submittedDuration, ignored, hasTransitionOrigin, wasTransitioning, resolvedRoute, executedRoute, _transitionStartCount, Time.frameCount);
		}

		protected unsafe void AdvanceTransition()
		{
			if (!_isTransitioning)
			{
				PublishStableOutput();
				return;
			}
			bool flag = ((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->isComplete;
			PublishTransitionOutput(((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->weight, flag);
			if (flag)
			{
				_isTransitioning = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				CommitTransitionTargetAsStable();
			}
		}

		protected unsafe void ClearTransitionState()
		{
			_isTransitioning = (byte)(0) != 0;
			((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->Clear();
		}

		protected void MarkProducedOutput()
		{
			_hasProducedOutput = (byte)(1) != 0;
		}

		protected void SetCurrentOutput(TTarget target)
		{
			_currentOutput = CloneForStorage(target);
			_hasProducedOutput = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected void ClearProducedOutput()
		{
			_hasProducedOutput = (byte)(0) != 0;
			_currentOutput = default;
		}

		protected virtual TTarget CloneForStorage(TTarget target)
		{
			return target;
		}

		protected virtual bool ShouldIgnoreSubmission(TTarget target, StoryFlowTransitionMode transitionMode)
		{
			return (byte)(0) != 0;
		}

		protected void SetChannelLabel(string label)
		{
			_channelLabel = (string.IsNullOrEmpty(label) ? GetType().Name : label);
		}

		protected virtual string DescribeTargetForDebug(TTarget target)
		{
			return null;
		}

		protected virtual bool HasTransitionOrigin(TTarget target)
		{
			return _hasProducedOutput;
		}

		protected abstract void CaptureTransitionOrigin(TTarget target, bool wasTransitioning);

		protected abstract bool TryAdoptTransitionTarget(TTarget target, bool isNewTransition);

		protected abstract void ApplyTargetImmediately(TTarget target, bool wasTransitioning);

		protected abstract void PublishTransitionOutput(float weight, bool isComplete);

		protected abstract void CommitTransitionTargetAsStable();

		protected virtual void PublishStableOutput()
		{
		}
	}
}
