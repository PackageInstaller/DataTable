namespace StoryFlowSequencer
{
	internal readonly struct StoryFlowAnimationCommitFrame(int commitVersion, bool isEmpty, bool hasNewSubmission, IList<StoryFlowResolvedAnimationLayerFrame> frames)
	{
		public readonly int commitVersion = commitVersion;

		public readonly bool isEmpty = isEmpty;

		public readonly bool hasNewSubmission = hasNewSubmission;

		public readonly IList<StoryFlowResolvedAnimationLayerFrame> frames = frames;
	}
}
