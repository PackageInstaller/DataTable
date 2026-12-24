namespace StoryFlowSequencer
{
	internal sealed class StoryFlowAnimationLayerTransition : StoryFlowClipStateTransitionBase
	{
		private readonly StoryFlowAnimationLayerType _layerType;

		private readonly IStoryFlowAnimationBackend _backend;

		public StoryFlowAnimationLayerTransition(StoryFlowAnimationLayerType layerType, IStoryFlowAnimationBackend backend)
		{
			_layerType = layerType;
			_backend = backend;
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).SetChannelLabel((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("AnimLayer:"), (string)(layerType.ToString()))));
		}

		public void SetActorDebugLabel(string actorName)
		{
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).SetChannelLabel((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("AnimLayer:"), (string)(actorName), (string)("/"), (string)(_layerType.ToString()))));
		}

		public void Clear()
		{
			((StoryFlowClipStateTransitionBase)(this)).ClearClipStateTransition();
		}

		protected override bool HasGraphPose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((IStoryFlowAnimationBackend)(_backend)).HasValidLayerPose((StoryFlowAnimationLayerType)((int)_layerType));
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((_backend == null) ? 1 : 2);
			}
		}

		protected override void WriteStablePoseToGraph(IList<StoryFlowAnimationClipState> states)
		{
			int num = 2;
			IStoryFlowAnimationBackend storyFlowAnimationBackend = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((IStoryFlowAnimationBackend)(storyFlowAnimationBackend)).SetLayerPoseStates((StoryFlowAnimationLayerType)((int)_layerType), (IList<StoryFlowAnimationClipState>)(states));
					return;
				}
				IStoryFlowAnimationBackend backend = _backend;
				if (backend == null)
				{
					storyFlowAnimationBackend = backend;
					num = 0;
				}
				else
				{
					storyFlowAnimationBackend = backend;
					num = 1;
				}
			}
		}

		protected override void BeginGraphTransition(IList<StoryFlowAnimationClipState> toStates)
		{
			int num = 2;
			IStoryFlowAnimationBackend storyFlowAnimationBackend = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((IStoryFlowAnimationBackend)(storyFlowAnimationBackend)).BeginLayerTransitionTo((StoryFlowAnimationLayerType)((int)_layerType), (IList<StoryFlowAnimationClipState>)(toStates));
					return;
				}
				IStoryFlowAnimationBackend backend = _backend;
				if (backend == null)
				{
					storyFlowAnimationBackend = backend;
					num = 0;
				}
				else
				{
					storyFlowAnimationBackend = backend;
					num = 1;
				}
			}
		}

		protected override void UpdateGraphTransitionTarget(IList<StoryFlowAnimationClipState> toStates)
		{
			int num = 2;
			IStoryFlowAnimationBackend storyFlowAnimationBackend = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((IStoryFlowAnimationBackend)(storyFlowAnimationBackend)).UpdateLayerTransitionTarget((StoryFlowAnimationLayerType)((int)_layerType), (IList<StoryFlowAnimationClipState>)(toStates));
					return;
				}
				IStoryFlowAnimationBackend backend = _backend;
				if (backend == null)
				{
					storyFlowAnimationBackend = backend;
					num = 1;
				}
				else
				{
					storyFlowAnimationBackend = backend;
					num = 0;
				}
			}
		}

		protected override void SetGraphTransitionWeight(float weight)
		{
			int num = 0;
			IStoryFlowAnimationBackend storyFlowAnimationBackend = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((IStoryFlowAnimationBackend)(storyFlowAnimationBackend)).SetLayerTransitionWeight((StoryFlowAnimationLayerType)((int)_layerType), (weight));
					return;
				}
				IStoryFlowAnimationBackend backend = _backend;
				if (backend == null)
				{
					storyFlowAnimationBackend = backend;
					num = 2;
				}
				else
				{
					storyFlowAnimationBackend = backend;
					num = 1;
				}
			}
		}
	}
}
