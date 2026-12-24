namespace StoryFlowSequencer
{
	[Serializable]
	public sealed class StoryFlowPlacementPresetSlot
	{
		[InspectorName("Slot ID")]
		public int slotId;

		[InspectorName("世界位置")]
		public Vector3 position;

		[InspectorName("世界旋转Euler")]
		public Vector3 rotationEuler;

		public StoryFlowTransformState ToAnchorState()
		{
			return StoryFlowTransformState.PositionRotation((position), (Quaternion.Euler((rotationEuler))));
		}
	}
}
