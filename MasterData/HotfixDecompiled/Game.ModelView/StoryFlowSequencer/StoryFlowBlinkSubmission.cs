namespace StoryFlowSequencer
{
	public readonly struct StoryFlowBlinkSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowBlinkParams blinkParams, bool isMuted = false, bool isNone = false) : IStoryFlowSubmission, IStoryFlowClipIdentified
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly StoryFlowClipIdentity clipKey = clipKey;

		public readonly StoryFlowBlinkParams blinkParams = blinkParams;

		public readonly bool isMuted = isMuted;

		public readonly bool isNone = isNone;

		public bool isNoneSubmission => isNone;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0));

		float IStoryFlowSubmission.TransitionDuration => 1913848805;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => null;

		string IStoryFlowSubmission.DisplayName => displayName;

		StoryFlowClipIdentity IStoryFlowClipIdentified.clipIdentity => clipKey;

		public static StoryFlowBlinkSubmission CreateNone(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, bool isMuted = false)
		{
			return new StoryFlowBlinkSubmission(sourceId, rootTime, previousRootTime, displayName, default, default, isMuted, (byte)(1) != 0);
		}
	}
}
