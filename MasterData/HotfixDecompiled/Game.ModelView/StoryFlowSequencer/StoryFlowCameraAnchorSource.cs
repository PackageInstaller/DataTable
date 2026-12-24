namespace StoryFlowSequencer
{
	public enum StoryFlowCameraAnchorSource
	{
		[InspectorName("不使用")]
		None,
		[InspectorName("直接 Transform")]
		Transform,
		[InspectorName("角色相机挂点")]
		CharacterCameraAnchor
	}
}
