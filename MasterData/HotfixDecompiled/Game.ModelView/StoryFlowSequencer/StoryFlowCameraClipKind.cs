namespace StoryFlowSequencer
{
	public enum StoryFlowCameraClipKind
	{
		[InspectorName("固定镜头")]
		Fixed,
		[InspectorName("K帧镜头")]
		KeyFrame,
		[InspectorName("动画镜头")]
		Animation,
		[InspectorName("角色挂点镜头")]
		CharacterAnchor
	}
}
