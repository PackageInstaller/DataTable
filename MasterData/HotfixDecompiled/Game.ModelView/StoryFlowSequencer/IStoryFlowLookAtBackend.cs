namespace StoryFlowSequencer
{
	internal interface IStoryFlowLookAtBackend
	{
		bool isInitialized { get; }

		Transform currentTarget { get; }

		float currentBodyLookAtStrength { get; }

		float currentEyesLookAtStrength { get; }

		bool hasLookAnimator { get; }

		bool hasEyeAnimator { get; }

		bool InitBackend(StoryFlowLookAtSetting setting, Animator animator);

		void DestroyBackend();

		void ApplyLookAtState(in StoryFlowResolvedLookAtFrame frame);

		void ResetLookAtState();

		void ExecuteManualUpdate();
	}
}
