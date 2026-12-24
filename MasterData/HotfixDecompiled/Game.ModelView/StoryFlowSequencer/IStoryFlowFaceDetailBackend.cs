namespace StoryFlowSequencer
{
	public interface IStoryFlowFaceDetailBackend
	{
		bool isInitialized { get; }

		string currentAssetKey { get; }

		int currentFaceDetailId { get; }

		float currentWeight { get; }

		string currentCharacterAssetName { get; }

		bool hasExpressionConfig { get; }

		bool InitBackend(Animator animator);

		void DestroyBackend();

		void ApplyFaceDetailState(int faceDetailId, string assetKey, in StoryFlowFaceDetailParams faceDetailParams);

		void ResetFaceDetailState();

		void ExecuteManualUpdate();
	}
}
