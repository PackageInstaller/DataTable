namespace Slate
{
	public readonly struct StoryFlowTrackEvaluationSignals(float effectivePreviousTime, float timeDelta, StoryFlowTimelineGuiInteractionKind guiInteractionKind)
	{
		public readonly float effectivePreviousTime = effectivePreviousTime;

		public readonly float timeDelta = timeDelta;

		public readonly StoryFlowTimelineGuiInteractionKind guiInteractionKind = guiInteractionKind;
	}
}
