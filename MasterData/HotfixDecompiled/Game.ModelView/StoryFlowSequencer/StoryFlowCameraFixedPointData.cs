namespace StoryFlowSequencer
{
	[Serializable]
	public struct StoryFlowCameraFixedPointData
	{
		[InspectorName("局部位置")]
		public Vector3 localPosition;

		[InspectorName("局部旋转Euler")]
		public Vector3 localRotationEuler;

		public static StoryFlowCameraFixedPointData Default => default;
	}
}
