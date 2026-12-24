namespace StoryFlowSequencer
{
	[ExecuteAlways]
	public abstract class StoryFlowRuntimeBehaviourBase : MonoBehaviour
	{
		protected virtual bool automaticallyRefreshes => (byte)(1) != 0;

		internal bool usesAutomaticRefresh => ((StoryFlowRuntimeBehaviourBase)(this)).automaticallyRefreshes;

		protected virtual StoryFlowRuntimeRefreshLayer refreshLayer => (StoryFlowRuntimeRefreshLayer)(0);

		internal StoryFlowRuntimeRefreshLayer managedRefreshLayer => ((StoryFlowRuntimeBehaviourBase)(this)).refreshLayer;

		protected virtual void OnEnable()
		{
			StoryFlowRuntimeRefreshManager.RegisterRuntime((StoryFlowRuntimeBehaviourBase)(this));
		}

		protected virtual void OnDisable()
		{
			StoryFlowRuntimeRefreshManager.UnregisterRuntime((StoryFlowRuntimeBehaviourBase)(this));
		}

		internal void RefreshFromStoryFlowManager(StoryFlowRuntimeRefreshArgs args)
		{
			((StoryFlowRuntimeBehaviourBase)(this)).OnStoryFlowRuntimeRefresh((args));
		}

		protected virtual void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
		}
	}
}
