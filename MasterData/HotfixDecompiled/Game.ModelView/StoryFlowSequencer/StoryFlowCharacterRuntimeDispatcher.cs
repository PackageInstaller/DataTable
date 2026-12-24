namespace StoryFlowSequencer
{
	public static class StoryFlowCharacterRuntimeDispatcher
	{
		public static void RequestCommit(StoryFlowCharacterRuntimeContext context)
		{
			if (context != null)
			{
				switch (0)
				{
				}
				StoryFlowDeferredCommitDispatcher.RequestCommit((IStoryFlowDeferredCommitTarget)(context));
				StoryFlowRuntimeRefreshManager.RequestRefresh();
			}
		}

		public static void CancelCommit(StoryFlowCharacterRuntimeContext context)
		{
			StoryFlowDeferredCommitDispatcher.CancelCommit((IStoryFlowDeferredCommitTarget)(context));
		}
	}
}
