namespace StoryFlowSequencer
{
	public enum StoryFlowCameraBlendHint
	{
		[InspectorName("标准线性")]
		None,
		[InspectorName("球面位置")]
		SphericalPosition,
		[InspectorName("柱面位置")]
		CylindricalPosition,
		[InspectorName("屏幕空间瞄准")]
		ScreenSpaceAimWhenTargetsDiffer
	}
}
