namespace StoryFlowSequencer
{
	public enum StoryFlowCameraMoveType
	{
		[InspectorName("推镜头")]
		ZoomIn,
		[InspectorName("拉镜头")]
		ZoomOut,
		[InspectorName("摇镜头")]
		Pan,
		[InspectorName("移镜头")]
		Track,
		[InspectorName("环绕")]
		Circle,
		[InspectorName("希区柯克")]
		Hitchcock
	}
}
