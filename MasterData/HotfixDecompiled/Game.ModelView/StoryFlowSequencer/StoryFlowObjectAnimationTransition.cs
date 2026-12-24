namespace StoryFlowSequencer
{
	internal sealed class StoryFlowObjectAnimationTransition : StoryFlowClipStateTransitionBase
	{
		private readonly StoryFlowObjectAnimationGraphRuntime _graphRuntime;

		public StoryFlowObjectAnimationTransition(StoryFlowObjectAnimationGraphRuntime graphRuntime, string channelLabel)
		{
			_graphRuntime = graphRuntime;
			((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).SetChannelLabel((string)(channelLabel));
		}

		public void ApplyToGraph()
		{
						goto __obf_state_180_default;
			__obf_state_180_2:
				if (((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).currentOutput == null)
				{
					goto __obf_state_180_4;
				}
				goto IL_006a;
			__obf_state_180_0:
				if (!((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).EnsureGraphBuilt())
				{
					return;
				}
				goto __obf_state_180_5;
			__obf_state_180_1:
				if (!((StoryFlowPlayableGraphRuntimeBase)(_graphRuntime)).hasGraph)
				{
					goto __obf_state_180_2;
				}
				goto IL_00b8;
			__obf_state_180_default:
				if ((UnityEngine.Object)(_graphRuntime) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_180_1;
			__obf_state_180_4:
				if (!((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(this)).isTransitioning)
				{
					return;
				}
				goto IL_006a;
			__obf_state_180_5:
				((StoryFlowClipStateTransitionBase)(this)).ResyncAfterGraphRebuilt();
				goto IL_00b8;
			__obf_state_180_6:
				{
					((StoryFlowClipStateTransitionBase)(this)).FlushToGraph();
					return;
				}
			IL_006a:
				goto __obf_state_180_0;
			IL_00b8:
				goto __obf_state_180_6;


		}

		public void Clear()
		{
			int num = 1;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).ClearPose();
					return;
				}
				((StoryFlowClipStateTransitionBase)(this)).ClearClipStateTransition();
				StoryFlowObjectAnimationGraphRuntime graphRuntime = _graphRuntime;
				if ((object)graphRuntime == null)
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 0;
				}
				else
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 2;
				}
			}
		}

		protected override bool HasGraphPose()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((StoryFlowObjectAnimationGraphRuntime)(_graphRuntime)).HasValidPose();
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!(UnityEngine.Object)(_graphRuntime) != (UnityEngine.Object)(null)) ? 0 : 1);
			}
		}

		protected override void WriteStablePoseToGraph(IList<StoryFlowAnimationClipState> states)
		{
			int num = 2;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).SetStablePose((IList<StoryFlowAnimationClipState>)(states));
					return;
				}
				StoryFlowObjectAnimationGraphRuntime graphRuntime = _graphRuntime;
				if ((object)graphRuntime == null)
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 0;
				}
				else
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 1;
				}
			}
		}

		protected override void BeginGraphTransition(IList<StoryFlowAnimationClipState> toStates)
		{
			int num = 1;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).BeginTransitionTo((IList<StoryFlowAnimationClipState>)(toStates));
					return;
				}
				StoryFlowObjectAnimationGraphRuntime graphRuntime = _graphRuntime;
				if ((object)graphRuntime == null)
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 0;
				}
				else
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 2;
				}
			}
		}

		protected override void UpdateGraphTransitionTarget(IList<StoryFlowAnimationClipState> toStates)
		{
			int num = 0;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).UpdateTransitionTarget((IList<StoryFlowAnimationClipState>)(toStates));
					return;
				}
				StoryFlowObjectAnimationGraphRuntime graphRuntime = _graphRuntime;
				if ((object)graphRuntime == null)
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 2;
				}
				else
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 1;
				}
			}
		}

		protected override void SetGraphTransitionWeight(float weight)
		{
			int num = 0;
			StoryFlowObjectAnimationGraphRuntime storyFlowObjectAnimationGraphRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((StoryFlowObjectAnimationGraphRuntime)(storyFlowObjectAnimationGraphRuntime)).SetTransitionWeight((weight));
					return;
				}
				StoryFlowObjectAnimationGraphRuntime graphRuntime = _graphRuntime;
				if ((object)graphRuntime == null)
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 2;
				}
				else
				{
					storyFlowObjectAnimationGraphRuntime = graphRuntime;
					num = 1;
				}
			}
		}
	}
}
