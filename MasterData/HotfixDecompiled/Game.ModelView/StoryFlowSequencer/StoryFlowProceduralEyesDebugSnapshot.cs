namespace StoryFlowSequencer
{
	public readonly struct StoryFlowProceduralEyesDebugSnapshot(int submissionCount, bool channelActive, string closeOverrideSummary, string blinkPhase, float blinkWeight, string blinkIntervalSummary, string blinkParamSource, string proceduralBlinkSwitchesSummary, float animCloseValue, float leftEyeClosure, float rightEyeClosure, float pendingHalfCloseIntensity)
	{
		public readonly int submissionCount = submissionCount;

		public readonly bool channelActive = channelActive;

		public readonly string closeOverrideSummary = closeOverrideSummary;

		public readonly string blinkPhase = blinkPhase;

		public readonly float blinkWeight = blinkWeight;

		public readonly string blinkIntervalSummary = blinkIntervalSummary;

		public readonly string blinkParamSource = blinkParamSource;

		public readonly string proceduralBlinkSwitchesSummary = proceduralBlinkSwitchesSummary;

		public readonly float animCloseValue = animCloseValue;

		public readonly float leftEyeClosure = leftEyeClosure;

		public readonly float rightEyeClosure = rightEyeClosure;

		public readonly float pendingHalfCloseIntensity = pendingHalfCloseIntensity;
	}
}
