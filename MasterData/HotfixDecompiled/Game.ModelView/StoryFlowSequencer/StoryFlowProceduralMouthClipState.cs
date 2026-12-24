namespace StoryFlowSequencer
{
	public readonly struct StoryFlowProceduralMouthClipState(StoryFlowClipIdentity clipKey, int dialogueId, float vowelRatioA, float vowelRatioI, float vowelRatioU, float vowelRatioE, float vowelRatioO, float volume, float weight) : IStoryFlowClipIdentified
	{
		public readonly StoryFlowClipIdentity clipKey = clipKey;

		public readonly int dialogueId = dialogueId;

		public readonly float vowelRatioA = Mathf.Clamp01((vowelRatioA));

		public readonly float vowelRatioI = Mathf.Clamp01((vowelRatioI));

		public readonly float vowelRatioU = Mathf.Clamp01((vowelRatioU));

		public readonly float vowelRatioE = Mathf.Clamp01((vowelRatioE));

		public readonly float vowelRatioO = Mathf.Clamp01((vowelRatioO));

		public readonly float volume = Mathf.Clamp01((volume));

		public readonly float weight = Mathf.Clamp01((weight));

		StoryFlowClipIdentity IStoryFlowClipIdentified.clipIdentity => clipKey;
	}
}
