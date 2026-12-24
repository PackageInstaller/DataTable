namespace StoryFlowSequencer
{
	public enum StoryFlowCameraMoveBlendStyle
	{
		[InspectorName("线性")]
		Linear,
		[InspectorName("缓入")]
		EaseIn,
		[InspectorName("缓出")]
		EaseOut,
		[InspectorName("缓入缓出")]
		EaseInOut,
		[InspectorName("自定义")]
		Custom
	}
}
