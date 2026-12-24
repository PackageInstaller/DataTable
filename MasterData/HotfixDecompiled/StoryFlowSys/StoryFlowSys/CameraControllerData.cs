namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class CameraControllerData
	{
		public float FOVOffset;

		public float screenRotateOffset;

		public float screenHorizontalOffset;

		public float screenVerticalOffset;

		public float circleAngleOffset;

		public float pitchOffset;

		public float distanceOffset;

		public CinemachineVirtualCameraBase.BlendHint blendHint;

		public Vector3 cameraPositionOffset;

		public NoiseSettings camShakeType;

		public float camShakeAmpli;

		public float camShakeFreq;

		public bool customLookAtTarget;

		public float customLookATargetDistance;
	}
}
