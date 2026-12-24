namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationPlayableClipBinding : IStoryFlowClipIdentified
	{
		public readonly StoryFlowClipIdentity key;

		public readonly AnimationClip clip;

		public StoryFlowClipIdentity clipIdentity => key;

		public StoryFlowAnimationPlayableClipBinding(StoryFlowClipIdentity key, AnimationClip clip)
		{
			this.key = key;
			this.clip = clip;
		}
	}
}
