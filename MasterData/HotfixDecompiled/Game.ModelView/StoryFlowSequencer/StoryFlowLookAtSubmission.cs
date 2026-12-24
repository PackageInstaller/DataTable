namespace StoryFlowSequencer
{
	public readonly struct StoryFlowLookAtSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowLookAtTargetKind targetKind, StoryFlowLookAtBodyTarget bodyTarget, int targetSlotId, string targetTag, Transform resolvedTarget, bool hasTarget, StoryFlowLookAtParams lookAtParams, bool isNone = false, bool recaptureReferencePose = false) : IStoryFlowSubmission, IStoryFlowClipIdentified
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly StoryFlowClipIdentity clipKey = clipKey;

		public readonly StoryFlowLookAtTargetKind targetKind = targetKind;

		public readonly StoryFlowLookAtBodyTarget bodyTarget = bodyTarget;

		public readonly int targetSlotId = targetSlotId;

		public readonly string targetTag = targetTag;

		public readonly Transform resolvedTarget = resolvedTarget;

		public readonly bool hasTarget = hasTarget;

		public readonly StoryFlowLookAtParams lookAtParams = lookAtParams;

		public readonly bool isNone = isNone;

		public readonly bool recaptureReferencePose = recaptureReferencePose;

		public bool isNoneSubmission => isNone;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => ExprUtility.Multiply((-1691519837), (0));

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => (StoryFlowTransitionMode)(0);

		float IStoryFlowSubmission.TransitionDuration => 1913848805;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => null;

		string IStoryFlowSubmission.DisplayName => displayName;

		StoryFlowClipIdentity IStoryFlowClipIdentified.clipIdentity => clipKey;

		public static StoryFlowLookAtSubmission CreateNone(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowLookAtParams lookAtParams)
		{
			return new StoryFlowLookAtSubmission(sourceId, rootTime, previousRootTime, displayName, default, (StoryFlowLookAtTargetKind)(0), (StoryFlowLookAtBodyTarget)(0), 0, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, lookAtParams, (byte)(1) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
		}
	}
}
