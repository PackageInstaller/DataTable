namespace StoryFlowSequencer
{
	public readonly struct StoryFlowTransitionResolveRequest(Slate.IDirector root, int trackInstanceId, float rootTime, float effectivePreviousTime, float timeDelta, bool hasSharedIdentityWithLastFrame, bool hasContentCoverage, float configuredTransitionDuration)
	{
		public readonly Slate.IDirector root = root;

		public readonly int trackInstanceId = trackInstanceId;

		public readonly float rootTime = rootTime;

		public readonly float effectivePreviousTime = effectivePreviousTime;

		public readonly float timeDelta = timeDelta;

		public readonly bool hasSharedIdentityWithLastFrame = hasSharedIdentityWithLastFrame;

		public readonly bool hasContentCoverage = hasContentCoverage;

		public readonly float configuredTransitionDuration = configuredTransitionDuration;
	}
}
