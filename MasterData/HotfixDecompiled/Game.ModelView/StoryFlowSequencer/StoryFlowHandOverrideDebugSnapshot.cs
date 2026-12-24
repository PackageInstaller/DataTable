namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandOverrideDebugSnapshot(bool rightHasOverride, StoryFlowHandOverrideSourceKind rightSourceKind, string rightClipName, bool leftHasOverride, StoryFlowHandOverrideSourceKind leftSourceKind, string leftClipName, int submissionCount)
	{
		public readonly bool rightHasOverride = rightHasOverride;

		public readonly StoryFlowHandOverrideSourceKind rightSourceKind = rightSourceKind;

		public readonly string rightClipName = rightClipName;

		public readonly bool leftHasOverride = leftHasOverride;

		public readonly StoryFlowHandOverrideSourceKind leftSourceKind = leftSourceKind;

		public readonly string leftClipName = leftClipName;

		public readonly int submissionCount = submissionCount;
	}
}
