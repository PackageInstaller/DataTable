namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class BlendListItemIDPerform
	{
		[SerializeField]
		public int camID;

		[Header("镜头过渡")]
		[SerializeField]
		public CinemachineBlendDefinition.Style blendStyle = (CinemachineBlendDefinition.Style)ExprUtility.Xor((-2097817526), (-2097817525));

		public AnimationCurve customBlendCurve;

		[SerializeField]
		public float blendTime;

		[SerializeField]
		public float houldOnTime;

		[SerializeField]
		[Tooltip("过渡路径类型")]
		public CinemachineVirtualCameraBase.BlendHint blendHint;

		[Header("镜头跟随")]
		[SerializeField]
		public HangingPerformType followPerform;

		[Header("镜头看向")]
		[SerializeField]
		public HangingPerformType lookAtPerform;

		[SerializeField]
		public bool customLookAtTarget;

		[SerializeField]
		public float customLookATargetDistance;

		[Header("镜头参数偏移")]
		[SerializeField]
		public float FOVOffset;

		[SerializeField]
		public float screenRotateOffset;

		[SerializeField]
		public float screenHorizontalOffset;

		[SerializeField]
		public float screenVerticalOffset;

		[SerializeField]
		public float circleAngleOffset;

		[SerializeField]
		public float pitchOffset;

		[SerializeField]
		public float distanceOffset;

		[SerializeField]
		public Vector3 cameraPositionOffset;

		[Header("镜头抖动")]
		[SerializeField]
		public NoiseSettings camShakeType;

		[SerializeField]
		public float camShakeAmpli;

		[SerializeField]
		public float camShakeFreq;

		[Header("自动化俯仰")]
		[SerializeField]
		public bool autoPatch;

		[SerializeField]
		public float minHeight = 290790375;

		[SerializeField]
		public float maxHeight = 960791609;

		[SerializeField]
		public float minPatchOffset;

		[SerializeField]
		public float maxPatchOffset = 1657413863;
	}
}
