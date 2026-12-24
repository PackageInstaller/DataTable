namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCameraSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousRootTime, string displayName, IList<StoryFlowCameraClipState> states, StoryFlowCameraTransitionRequest transitionRequest) : IStoryFlowSubmission
	{
		public readonly StoryFlowFrameSourceId sourceId = sourceId;

		public readonly float rootTime = rootTime;

		public readonly float previousRootTime = previousRootTime;

		public readonly string displayName = displayName;

		public readonly IList<StoryFlowCameraClipState> states = states;

		public readonly StoryFlowCameraTransitionRequest transitionRequest = transitionRequest;

		StoryFlowFrameSourceId IStoryFlowSubmission.SourceId => sourceId;

		float IStoryFlowSubmission.RootTime => rootTime;

		float IStoryFlowSubmission.PreviousRootTime => previousRootTime;

		int IStoryFlowSubmission.Priority => ExprUtility.Multiply((-1691519837), (0));

		StoryFlowTransitionMode IStoryFlowSubmission.TransitionMode => transitionRequest.mode;

		float IStoryFlowSubmission.TransitionDuration => transitionRequest.duration;

		AnimationCurve IStoryFlowSubmission.TransitionCurve => transitionRequest.curve;

		string IStoryFlowSubmission.DisplayName => displayName;

		public StoryFlowCameraSubmission WithClonedStates()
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
					num = 2;
					break;
				case 2:
					obj2 = new List<StoryFlowCameraClipState>(states);
					goto IL_0044;
				case 1:
					{
						List<StoryFlowCameraClipState> list = (List<StoryFlowCameraClipState>)obj;
						return new StoryFlowCameraSubmission(sourceId, rootTime, previousRootTime, displayName, list, transitionRequest);
					}
					IL_0044:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		public StoryFlowCameraSubmission WithStates(IList<StoryFlowCameraClipState> newStates)
		{
			return new StoryFlowCameraSubmission(sourceId, rootTime, previousRootTime, displayName, newStates, transitionRequest);
		}
	}
}
