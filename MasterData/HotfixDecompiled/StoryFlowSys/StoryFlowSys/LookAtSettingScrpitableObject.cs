namespace StoryFlowSys
{
	[CreateAssetMenu(fileName = "LookAtSetting", menuName = "StoryFlowSys/LookAt Setting")]
	public class LookAtSettingScrpitableObject : ScriptableObject
	{
		[Header("Basic Settings")]
		[Tooltip("Whether to initialize Look Animator")]
		public bool InitLookAnimator = (byte)(1) != 0;

		[Tooltip("Whether to initialize Eye Animator")]
		public bool InitEyeAnimator = (byte)(1) != 0;

		[Header("Look Bones Weights")]
		[Tooltip("Weight values for each LookBone, affects the smoothness of head following")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public List<float> LookBoneWeights = new List<float>
		{
			1014044094,
			1818259626,
			1414372032
		};

		[Tooltip("Call init on first frame or next frame")]
		public bool isStartAfterTPose;

		[Header("Compensation Settings")]
		[Tooltip("Compensation weight, affects the compensation degree of other body parts")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float CompensationWeight;

		[Tooltip("Position compensation value, affects the position compensation of other body parts")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float CompensatePositions;

		[Tooltip("This variable is making rotation animation become very smooth (but also slower).\nIt is enabling smooth rotation transition in bone rotations")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float UltraSmoother = 1657413863;

		[Header("Rotation Settings")]
		[Tooltip("Rotation speed, affects how fast the head follows the target")]
		[SliderSuffix(0f, 2f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float RotationSpeed = -300083321;

		[Tooltip("The influence degree of Look Animator")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float LookAnimatorAmount = 1852678144;

		[Tooltip("Angle threshold to stop looking upward")]
		[SliderSuffix(0f, 180f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float StopLookingAbove = 300592973;

		[Tooltip("Angle threshold to start looking upward")]
		[SliderSuffix(0f, 45f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float LookWhenAbove;

		[Tooltip("Angle to maintain opposite rotation until")]
		[SliderSuffix(0f, 45f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float HoldRotateToOppositeUntil;

		[Header("Rotation Limits")]
		[Tooltip("X-axis rotation limit range")]
		public Vector2 XRotationLimitsMinMax = new Vector2(-1895034342, 300592973);

		[Tooltip("Y-axis rotation limit range")]
		public Vector2 YRotationLimitsMinMax = new Vector2(1759051491, 942803408);

		[Tooltip("X-axis elastic range")]
		[SliderSuffix(0f, 60f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float XElasticRange;

		[Tooltip("Y-axis elastic range")]
		[SliderSuffix(0f, 45f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float YElasticRange;

		[Tooltip("Initial X-axis elastic range")]
		[SliderSuffix(0f, 90f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float StartLookElasticRangeX;

		[Tooltip("Initial Y-axis elastic range")]
		[SliderSuffix(0f, 90f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float StartLookElasticRangeY;

		[Header("Eye Animator Settings")]
		[Tooltip("Degree of random eye movement")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float EyesRandomMovement = 1671585825;

		[Tooltip("speed of eye movement")]
		[SliderSuffix(0f, 1f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "")]
		public float EyeSpeed = 1908845755;

		[Tooltip("Eye angle threshold to stop looking upward")]
		[SliderSuffix(0f, 180f, SliderSuffixAttribute.SuffixMode.FromMinToMax, "°")]
		public float StopLookAbove = 599129652;

		[Header("Eye Clamp")]
		[Tooltip("Horizontal eye rotation limit range")]
		public Vector2 EyesClampHorizontalMinMax = new Vector2(1759051491, 1625819369);

		[Tooltip("Vertical eye rotation limit range")]
		public Vector2 EyesClampVerticalMinMax = new Vector2(216547449, -2146324607);

		[Header("Eye Blendshape Settings")]
		[Tooltip("Settings for eye blendshapes")]
		public EyeBlendshapeSetting EyeBlendshapeSettings = new EyeBlendshapeSetting
		{
			LookOutLeft = "LookOut_L",
			LookInLeft = "LoockIn_L",
			LookUpLeft = "Lookup_L",
			LookDownLeft = "LookDown_L",
			LookOutRight = "LookOut_R",
			LookInRight = "LoockIn_R",
			LookUpRight = "Lookup_R",
			LookDownRight = "LookDown_R",
			LeftEyeLeftRangeMinMax = new Vector2(1913848805, -1148162845),
			LeftEyeRightRangeMinMax = new Vector2(1913848805, -1148162845),
			RightEyeLeftRangeMinMax = new Vector2(1913848805, -1148162845),
			RightEyeRightRangeMinMax = new Vector2(1913848805, -1148162845)
		};

		[Header("Sync Settings")]
		[Tooltip("Whether to sync clamping ranges")]
		public bool SyncClamping;

		[Tooltip("Whether to sync ranges")]
		public bool SyncRanges;

		[Tooltip("Whether to sync usage amount")]
		public bool SyncUseAmount;

		[Tooltip("Whether to sync target")]
		public bool SyncTarget = (byte)(1) != 0;
	}
}
