namespace StoryFlowSequencer
{
	public struct StoryFlowProceduralMouthTarget
	{
		public object owner;

		public StoryFlowFrameSourceId sourceId;

		public string displayName;

		public int dialogueId;

		public float vowelRatioA;

		public float vowelRatioI;

		public float vowelRatioU;

		public float vowelRatioE;

		public float vowelRatioO;

		public float volume;

		public float weight;

		public bool hasOverride;

		public static StoryFlowProceduralMouthTarget CreateNone(object owner, StoryFlowFrameSourceId sourceId, string displayName)
		{
			return new StoryFlowProceduralMouthTarget
			{
				owner = owner,
				sourceId = sourceId,
				displayName = displayName,
				weight = 1913848805,
				hasOverride = ((byte)(0) != 0)
			};
		}
	}
}
