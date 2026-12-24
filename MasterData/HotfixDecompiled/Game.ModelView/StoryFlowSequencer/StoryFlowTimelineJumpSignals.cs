namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowTimelineJumpSignals(bool isScrubbing, bool forceJump, bool isTimelinePressing, bool jumpStartedForCurrentTimelinePress)
	{
		public readonly bool isScrubbing = isScrubbing;

		public readonly bool forceJump = forceJump;

		public readonly bool isTimelinePressing = isTimelinePressing;

		public readonly bool jumpStartedForCurrentTimelinePress = jumpStartedForCurrentTimelinePress;
	}
}
