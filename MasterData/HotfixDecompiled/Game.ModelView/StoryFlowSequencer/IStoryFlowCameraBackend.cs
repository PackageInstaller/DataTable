namespace StoryFlowSequencer
{
	public interface IStoryFlowCameraBackend
	{
		string lastResolvedBrainSource { get; }

		int managedCameraCount { get; }

		int activeCameraCount { get; }

		bool hasActiveOverride { get; }

		IStoryFlowCameraBrain EnsureBrain(IList<StoryFlowCameraClipState> states);

		IStoryFlowCameraBrain ResolveBrain(bool allowCreate);

		void ResetBrainBlendSettings();

		void SetRoot(Transform root);

		void ApplyStates(object owner, IList<StoryFlowCameraClipState> states);

		void DisableOwnerEntries(object owner);

		bool HasActiveCameras();

		void ReleaseOwnerCameras(object owner);

		void PurgeUntrackedCameras();

		void DestroyAllCameras();

		bool TryGetCameraHandle(StoryFlowClipIdentity key, out IStoryFlowCameraHandle handle);

		bool IsSameCamera(IStoryFlowCameraHandle left, IStoryFlowCameraHandle right);

		bool TryGetMoveBaseCameraHandle(StoryFlowClipIdentity key, out IStoryFlowCameraHandle handle);

		IStoryFlowCameraHandle CreateMoveBlendTargetHandle();

		string GetHandleDisplayName(IStoryFlowCameraHandle handle);

		void GetManagedCameraDebugSnapshots(List<StoryFlowManagedCameraDebugSnapshot> results);

		void SetOverride(IStoryFlowCameraBrain brain, object owner, IStoryFlowCameraHandle camA, IStoryFlowCameraHandle camB, float weightB);

		void ReleaseOverride(object owner);

		void ReleaseOverrideIfDifferentOwnerOrBrain(object owner, IStoryFlowCameraBrain brain);

		void ReleaseAllOverride();

		IStoryFlowCameraHandle CaptureBrainSnapshot(IStoryFlowCameraBrain brain);

		IStoryFlowCameraHandle CreateBlendTargetHandle();

		void UpdateBlendTarget(IStoryFlowCameraHandle target, IStoryFlowCameraHandle camA, IStoryFlowCameraHandle camB, float weightB, IStoryFlowCameraBrain brain);

		void RefreshBrainAfterOverride(IStoryFlowCameraBrain brain);
	}
}
