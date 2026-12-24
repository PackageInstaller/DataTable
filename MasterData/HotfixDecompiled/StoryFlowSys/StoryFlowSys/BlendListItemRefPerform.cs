namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class BlendListItemRefPerform
	{
		public CinemachineVirtualCamera cam;

		public CinemachineBlendDefinition.Style blendStyle = (CinemachineBlendDefinition.Style)ExprUtility.Xor((-2097817526), (-2097817525));

		public AnimationCurve customBlendCurve;

		public float blendTime;

		public float houldOnTime;

		public HangingPerformType followPerform;

		public HangingPerformType lookAtPerform;

		public float FOVOffset;

		public float screenRotateOffset;

		public float screenHorizontalOffset;

		public float screenVerticalOffset;

		public float circleAngleOffset;

		public float pitchOffset;

		public float distanceOffset;

		public Vector3 cameraPositionOffset;

		public CinemachineVirtualCameraBase.BlendHint blendHint;

		public NoiseSettings camShakeType;

		public float camShakeAmpli;

		public float camShakeFreq;

		public bool autoPatch;

		public float minHeight;

		public float maxHeight;

		public float minPatchOffset;

		public float maxPatchOffset;

		public bool customLookAtTarget;

		public float customLookATargetDistance;
	}
}
