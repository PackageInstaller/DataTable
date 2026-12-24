namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandOverrideHandFrame(bool hasOverride, StoryFlowFrameSourceId sourceId, StoryFlowHandOverrideSourceKind sourceKind, IList<StoryFlowAnimationClipState> clipStates, float weight, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve, float rootTime, float previousRootTime, object owner = null)
	{
		public readonly bool hasOverride = hasOverride;

		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly StoryFlowHandOverrideSourceKind sourceKind = sourceKind;

		public readonly IList<StoryFlowAnimationClipState> clipStates = clipStates;

		public readonly float weight = weight;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly object owner = owner;

		public static StoryFlowHandOverrideHandFrame WithoutOverride()
		{
			return StoryFlowHandOverrideHandFrame.WithoutOverride((StoryFlowTransitionMode)(0), (1913848805), (AnimationCurve)(null), (null));
		}

		public static StoryFlowHandOverrideHandFrame WithoutOverride(StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve, object owner = null)
		{
			return new StoryFlowHandOverrideHandFrame((byte)(0) != 0, default, (StoryFlowHandOverrideSourceKind)(0), null, 1913848805, transitionMode, transitionDuration, transitionCurve, 1913848805, 1913848805, owner);
		}
	}
}
