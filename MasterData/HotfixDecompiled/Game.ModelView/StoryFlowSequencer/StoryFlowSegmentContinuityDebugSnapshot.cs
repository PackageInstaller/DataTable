namespace StoryFlowSequencer
{
	public readonly struct StoryFlowSegmentContinuityDebugSnapshot(bool hasResolvedStartup, string lastStartupCutsceneName, bool lastStartupSegmentRegistered, bool lastStartupContinuesPreviousOutput, StoryFlowSegmentStartupReportKind lastStartupReportKind, bool lastStartupStationIdentityChanged, string lastStartupStationIdentitySummary, string lastStationIdentitySummary, int lastStartupFrame, int registeredSegmentCount, int staleSegmentCount, bool hasImplicitSuccessorCandidate, int implicitSuccessorCandidateFrame, int currentFrame, int implicitSuccessorMaxFrameGap)
	{
		public readonly bool hasResolvedStartup = hasResolvedStartup;

		public readonly string lastStartupCutsceneName = lastStartupCutsceneName;

		public readonly bool lastStartupSegmentRegistered = lastStartupSegmentRegistered;

		public readonly bool lastStartupContinuesPreviousOutput = lastStartupContinuesPreviousOutput;

		public readonly StoryFlowSegmentStartupReportKind lastStartupReportKind = lastStartupReportKind;

		public readonly bool lastStartupStationIdentityChanged = lastStartupStationIdentityChanged;

		public readonly string lastStartupStationIdentitySummary = lastStartupStationIdentitySummary;

		public readonly string lastStationIdentitySummary = lastStationIdentitySummary;

		public readonly int lastStartupFrame = lastStartupFrame;

		public readonly int registeredSegmentCount = registeredSegmentCount;

		public readonly int staleSegmentCount = staleSegmentCount;

		public readonly bool hasImplicitSuccessorCandidate = hasImplicitSuccessorCandidate;

		public readonly int implicitSuccessorCandidateFrame = implicitSuccessorCandidateFrame;

		public readonly int currentFrame = currentFrame;

		public readonly int implicitSuccessorMaxFrameGap = implicitSuccessorMaxFrameGap;
	}
}
