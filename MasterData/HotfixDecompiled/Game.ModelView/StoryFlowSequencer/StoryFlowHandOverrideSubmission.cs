namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandOverrideSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowHandOverrideSourceKind sourceKind, StoryFlowHandOverrideTargets targetHands, IList<StoryFlowAnimationClipState> clipStates, float weight, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve) : IStoryFlowSubmission
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly StoryFlowHandOverrideSourceKind sourceKind = sourceKind;

		public readonly StoryFlowHandOverrideTargets targetHands = targetHands;

		public readonly IList<StoryFlowAnimationClipState> clipStates = clipStates;

		public readonly float weight = weight;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		public bool hasOverride
		{
			get
			{
								goto __obf_state_218_default;
				__obf_state_218_1:
					if (clipStates != null)
					{
						goto __obf_state_218_0;
					}
					goto IL_0062;
				__obf_state_218_0:
					return clipStates.Count > ExprUtility.Multiply((-1691519837), (0));
				__obf_state_218_default:
					if (targetHands != StoryFlowHandOverrideTargets.None)
					{
						goto __obf_state_218_1;
					}
					goto IL_0062;
				__obf_state_218_2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0062:
					goto __obf_state_218_2;


			}
		}

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => displayName;

		public static StoryFlowHandOverrideSubmission CreateNone(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, StoryFlowHandOverrideSourceKind sourceKind, StoryFlowTransitionMode transitionMode = StoryFlowTransitionMode.Continuous, float transitionDuration = 0f, AnimationCurve transitionCurve = null)
		{
			return new StoryFlowHandOverrideSubmission(sourceId, rootTime, previousRootTime, displayName, sourceKind, (StoryFlowHandOverrideTargets)ExprUtility.Multiply((-1691519837), (0)), null, 1913848805, transitionMode, transitionDuration, transitionCurve);
		}

		public StoryFlowHandOverrideSubmission WithClipStates(IList<StoryFlowAnimationClipState> states)
		{
			return new StoryFlowHandOverrideSubmission(sourceId, rootTime, previousRootTime, displayName, sourceKind, targetHands, states, weight, transitionMode, transitionDuration, transitionCurve);
		}
	}
}
