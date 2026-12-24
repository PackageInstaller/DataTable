namespace StoryFlowSequencer
{
	public readonly struct StoryFlowPlacementSlotOption(int slotId, string displayName)
	{
		public readonly int slotId = slotId;

		public readonly string displayName = displayName;
	}
}
