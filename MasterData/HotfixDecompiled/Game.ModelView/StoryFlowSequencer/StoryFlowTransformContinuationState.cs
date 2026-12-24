namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransformContinuationState
	{
		public readonly bool isValid;

		public readonly StoryFlowTransformState finalState;

		public readonly bool hasAccumulatedPositionDelta;

		public readonly Vector3 accumulatedPositionDelta;

		public readonly bool hasAccumulatedRotationDelta;

		public readonly Quaternion accumulatedRotationDelta;

		public readonly Vector3 velocity;

		public readonly Quaternion facingRotation;

		public readonly int version;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public readonly StoryFlowTransformState sourceOriginState;

		public static StoryFlowTransformContinuationState Invalid => default;

		public StoryFlowTransformContinuationState(StoryFlowTransformState finalState, bool hasAccumulatedPositionDelta, Vector3 accumulatedPositionDelta, bool hasAccumulatedRotationDelta, Quaternion accumulatedRotationDelta, Vector3 velocity, Quaternion facingRotation, int version, StoryFlowTransformSourceInfo sourceInfo)
			: this(finalState, hasAccumulatedPositionDelta, accumulatedPositionDelta, hasAccumulatedRotationDelta, accumulatedRotationDelta, velocity, facingRotation, version, sourceInfo, StoryFlowTransformState.Invalid)
		{
		}

		public StoryFlowTransformContinuationState(StoryFlowTransformState finalState, bool hasAccumulatedPositionDelta, Vector3 accumulatedPositionDelta, bool hasAccumulatedRotationDelta, Quaternion accumulatedRotationDelta, Vector3 velocity, Quaternion facingRotation, int version, StoryFlowTransformSourceInfo sourceInfo, StoryFlowTransformState sourceOriginState)
		{
			isValid = finalState.isValid;
			this.finalState = finalState;
			this.hasAccumulatedPositionDelta = hasAccumulatedPositionDelta;
			this.accumulatedPositionDelta = accumulatedPositionDelta;
			this.hasAccumulatedRotationDelta = hasAccumulatedRotationDelta;
			this.accumulatedRotationDelta = accumulatedRotationDelta;
			this.velocity = velocity;
			this.facingRotation = facingRotation;
			this.version = version;
			this.sourceInfo = sourceInfo;
			this.sourceOriginState = sourceOriginState;
		}
	}
}
