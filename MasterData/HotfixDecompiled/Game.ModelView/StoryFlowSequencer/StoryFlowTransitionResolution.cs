namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransitionResolution(StoryFlowTransitionTrigger trigger, float transitionDuration)
	{
		public readonly StoryFlowTransitionMode mode = StoryFlowTransitionResolution.ResolveModeForTrigger((StoryFlowTransitionTrigger)((int)trigger));

		public readonly StoryFlowTransitionTrigger trigger = trigger;

		public readonly float transitionDuration = transitionDuration;

		public bool hasTargetSwitch => trigger == (StoryFlowTransitionTrigger)3;

		public bool isTimelineJump => trigger == (StoryFlowTransitionTrigger)2;

		public static StoryFlowTransitionMode ResolveModeForTrigger(StoryFlowTransitionTrigger trigger)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (StoryFlowTransitionMode)(1);
				case 2:
					return (StoryFlowTransitionMode)(0);
				}
				switch (trigger - (1))
				{
				default:
					num = 2;
					break;
				case StoryFlowTransitionTrigger.DragScrub:
				case StoryFlowTransitionTrigger.EditorAuthoringChange:
					return (StoryFlowTransitionMode)2;
				case StoryFlowTransitionTrigger.None:
				case StoryFlowTransitionTrigger.TargetSwitch:
				case StoryFlowTransitionTrigger.EditorPlaybackStart:
				case StoryFlowTransitionTrigger.EditorSeek:
				case StoryFlowTransitionTrigger.SegmentHandoff:
					num = 0;
					break;
				}
			}
		}
	}
}
