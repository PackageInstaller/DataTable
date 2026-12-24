namespace StoryFlowSequencer
{
	public readonly struct StoryFlowProceduralMouthSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, IList<StoryFlowProceduralMouthClipState> states, StoryFlowProceduralMouthConfigClaim configClaim, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve) : IStoryFlowSubmission
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly IList<StoryFlowProceduralMouthClipState> states = states;

		public readonly StoryFlowProceduralMouthConfigClaim configClaim = configClaim;

		public readonly StoryFlowTransitionMode transitionMode = transitionMode;

		public readonly float transitionDuration = transitionDuration;

		public readonly AnimationCurve transitionCurve = transitionCurve;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => 0;

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionMode;

		float IStoryFlowSubmission.TransitionDuration => transitionDuration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionCurve;

		string IStoryFlowSubmission.DisplayName => displayName;

		public StoryFlowProceduralMouthSubmission WithClonedStates()
		{
			int num = 0;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (states == null)
					{
						obj2 = null;
						goto IL_0044;
					}
					num = 1;
					break;
				case 1:
					obj2 = new List<StoryFlowProceduralMouthClipState>(states);
					goto IL_0044;
				case 2:
					{
						List<StoryFlowProceduralMouthClipState> list = (List<StoryFlowProceduralMouthClipState>)obj;
						return new StoryFlowProceduralMouthSubmission(sourceId, rootTime, previousRootTime, displayName, list, configClaim, transitionMode, transitionDuration, transitionCurve);
					}
					IL_0044:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public StoryFlowProceduralMouthSubmission WithStates(IList<StoryFlowProceduralMouthClipState> newStates)
		{
			return new StoryFlowProceduralMouthSubmission(sourceId, rootTime, previousRootTime, displayName, newStates, configClaim, transitionMode, transitionDuration, transitionCurve);
		}
	}
}
