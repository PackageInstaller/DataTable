namespace StoryFlowSequencer
{
	public readonly struct StoryFlowManagedCameraDebugSnapshot(string cameraName, string ownerName, int priority, bool isActive, bool hasAnimation, AnimationClip animationClip, float sampleTime, bool isGroupMode = false, int groupMemberCount = 0, int groupFailedMemberCount = 0, string fixedPointSceneAnchorName = null, bool fixedPointSceneAnchorApplied = false)
	{
		public readonly string cameraName = cameraName;

		public readonly string ownerName = ownerName;

		public readonly int priority = priority;

		public readonly bool isActive = isActive;

		public readonly bool hasAnimation = hasAnimation;

		public readonly AnimationClip animationClip = animationClip;

		public readonly float sampleTime = sampleTime;

		public readonly bool isGroupMode = isGroupMode;

		public readonly int groupMemberCount = groupMemberCount;

		public readonly int groupFailedMemberCount = groupFailedMemberCount;

		public readonly string fixedPointSceneAnchorName = fixedPointSceneAnchorName;

		public readonly bool fixedPointSceneAnchorApplied = fixedPointSceneAnchorApplied;
	}
}
