namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CameraPerformConfig
	{
		public CameraControllerData cameraControllerData;

		public HangingPerformType followPerform;

		public HangingPerformType lookAtPerform;

		public Vector3 followHangingOffset;

		public Vector3 lookAtHangingOffset;

		public CameraSwitchPerformConfig cameraSwitchPerform;

		public CameraAutoPerformConfig autoPerform;

		public float blendListHoldOnTime;

		public bool checkSimilar;
	}
}
