namespace StoryFlowSequencer
{
	internal static class StoryFlowAnimationPlaybackPolicy
	{
		public static StoryFlowAnimationTimelineInteractionKind ResolveInteractionKind(StoryFlowTimelineGuiInteractionKind guiInteractionKind, StoryFlowTransitionResolution transition)
		{
			int num = 3;
			StoryFlowTransitionTrigger trigger = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (StoryFlowAnimationTimelineInteractionKind)(1);
				default:
					num = ((guiInteractionKind == (StoryFlowTimelineGuiInteractionKind)2) ? 4 : 2);
					break;
				case 2:
					trigger = transition.trigger;
					if (trigger == (StoryFlowTransitionTrigger)2)
					{
						return (StoryFlowAnimationTimelineInteractionKind)2;
					}
					num = 1;
					break;
				case 1:
					if (trigger != (StoryFlowTransitionTrigger)3)
					{
						num = 0;
						break;
					}
					return (StoryFlowAnimationTimelineInteractionKind)3;
				case 0:
					return (StoryFlowAnimationTimelineInteractionKind)ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		public static bool ShouldMuteLayerForInteraction(StoryFlowAnimationTimelineInteractionKind interactionKind, StoryFlowAnimationLayerDescriptor layerDescriptor)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return layerDescriptor.muteWhenScrubbing;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((interactionKind != (StoryFlowAnimationTimelineInteractionKind)(1)) ? 1 : 0);
			}
		}
	}
}
