namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransformRuntimeDebugSnapshot(bool hasCurrentState, Vector3 currentPosition, Quaternion currentRotation, bool hasOutputControl, Vector3 actorPosition, Quaternion actorRotation, bool hasLastResolvedFrame, int lastSubmitOrder, StoryFlowTransformLifecyclePolicy lifecyclePolicy, StoryFlowTransformSourceCategory sourceCategory, string sourceDisplayName, UnityEngine.Object sourceOwnerObject, bool hasContinuationState, int continuationVersion, Vector3 continuationAccumulatedPositionDelta, Quaternion continuationAccumulatedRotationDelta, Vector3 continuationVelocity, Quaternion continuationFacingRotation)
	{
		public readonly bool hasCurrentState = hasCurrentState;

		public readonly Vector3 currentPosition = currentPosition;

		public readonly Quaternion currentRotation = currentRotation;

		public readonly bool hasOutputControl = hasOutputControl;

		public readonly Vector3 actorPosition = actorPosition;

		public readonly Quaternion actorRotation = actorRotation;

		public readonly bool hasLastResolvedFrame = hasLastResolvedFrame;

		public readonly int lastSubmitOrder = lastSubmitOrder;

		public readonly StoryFlowTransformLifecyclePolicy lifecyclePolicy = lifecyclePolicy;

		public readonly StoryFlowTransformSourceCategory sourceCategory = sourceCategory;

		public readonly string sourceDisplayName = sourceDisplayName;

		public readonly UnityEngine.Object sourceOwnerObject = sourceOwnerObject;

		public readonly bool hasContinuationState = hasContinuationState;

		public readonly int continuationVersion = continuationVersion;

		public readonly Vector3 continuationAccumulatedPositionDelta = continuationAccumulatedPositionDelta;

		public readonly Quaternion continuationAccumulatedRotationDelta = continuationAccumulatedRotationDelta;

		public readonly Vector3 continuationVelocity = continuationVelocity;

		public readonly Quaternion continuationFacingRotation = continuationFacingRotation;
	}
}
