namespace StoryFlowSequencer
{
	internal sealed class StoryFlowManagedCameraEntry
	{
		public object owner;

		public StoryFlowClipIdentity key;

		public GameObject gameObject;

		public CinemachineVirtualCamera virtualCamera;

		public StoryFlowCameraPlayableGraphRuntime graphRuntime;

		public StoryFlowCharacterAnchorCameraRuntime characterAnchorRuntime;

		public CinemachineVirtualCamera moveBaseVirtualCamera;

		public StoryFlowCharacterAnchorCameraRuntime moveBaseAnchorRuntime;

		public CinemachineTargetGroup targetGroup;

		public Transform fixedPointTransform;

		public bool fixedPointSceneAnchorApplied;

		public int lastGroupFailedMemberCount;

		public string lastFixedPointSceneAnchorName;
	}
}
