namespace StoryFlowSequencer
{
	public readonly struct StoryFlowHandheldAttachment(GameObject prefab, string anchorName, Vector3 positionOffset, Vector3 rotationOffset, Vector3 localScale)
	{
		public readonly GameObject prefab = prefab;

		public readonly string anchorName = anchorName;

		public readonly Vector3 positionOffset = positionOffset;

		public readonly Vector3 rotationOffset = rotationOffset;

		public readonly Vector3 localScale = localScale;

		public StoryFlowHandheldInstanceKey CreateInstanceKey()
		{
			return new StoryFlowHandheldInstanceKey(prefab, anchorName, positionOffset, rotationOffset, localScale);
		}
	}
}
