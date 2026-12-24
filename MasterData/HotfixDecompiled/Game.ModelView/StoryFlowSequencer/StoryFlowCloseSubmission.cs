namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCloseSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowCloseKind closeKind, AnimationClip customClip, float customFrameTime, float halfCloseDegree, float fadeInTime, float fadeOutTime, float weight, bool isMuted = false, bool isNone = false) : IStoryFlowSubmission, IStoryFlowClipIdentified
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly StoryFlowClipIdentity clipKey = clipKey;

		public readonly StoryFlowCloseKind closeKind = closeKind;

		public readonly AnimationClip customClip = customClip;

		public readonly float customFrameTime = Mathf.Max((1913848805), (customFrameTime));

		public readonly float halfCloseDegree = Mathf.Clamp01((halfCloseDegree));

		public readonly float fadeInTime = Mathf.Max((1913848805), (fadeInTime));

		public readonly float fadeOutTime = Mathf.Max((1913848805), (fadeOutTime));

		public readonly float weight = Mathf.Clamp01((weight));

		public readonly bool isMuted = isMuted;

		public readonly bool isNone = isNone;

		public bool isNoneSubmission => isNone;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => ExprUtility.Multiply((-1691519837), (0));

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => (StoryFlowTransitionMode)ExprUtility.Multiply((-1691519837), (0));

		float IStoryFlowSubmission.TransitionDuration => 1913848805;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => null;

		string IStoryFlowSubmission.DisplayName => displayName;

		StoryFlowClipIdentity IStoryFlowClipIdentified.clipIdentity => clipKey;

		public static StoryFlowCloseSubmission CreateNone(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, bool isMuted = false)
		{
			return new StoryFlowCloseSubmission(sourceId, rootTime, previousRootTime, displayName, default, (StoryFlowCloseKind)(0), null, 1913848805, 1913848805, 1913848805, 1913848805, 1913848805, isMuted, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
		}
	}
}
