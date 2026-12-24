namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	internal sealed class StoryFlowCameraTransitionRuntime : StoryFlowRuntimeBehaviourBase
	{
		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowCameraManager)(StoryFlowSingletonManagerBase<StoryFlowCameraManager>.current)).RefreshCameraTransitions();
					return;
				}
				if (StoryFlowSingletonManagerBase<StoryFlowCameraManager>.hasInstance)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
