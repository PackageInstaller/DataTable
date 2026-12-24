namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPostprocessTemplateDebugSnapshot(int templateID, string instanceName, bool isActive, int ownerCount)
	{
		public static readonly StoryFlowPostprocessTemplateDebugSnapshot[] Empty = new StoryFlowPostprocessTemplateDebugSnapshot[0];

		public readonly int templateID = templateID;

		public readonly string instanceName = instanceName;

		public readonly bool isActive = isActive;

		public readonly int ownerCount = ownerCount;
	}
}
