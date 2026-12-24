namespace StoryFlowSequencer
{
	[CreateAssetMenu(fileName = "StoryFlowLookAtSetting", menuName = "StoryFlowSequencer/LookAt Setting")]
	public class StoryFlowLookAtSetting : ScriptableObject
	{
		[UnityEngine.Header("初始化开关")]
		[Tooltip("是否初始化头/身看向组件 FLookAnimator")]
		public bool initLookAnimator = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("是否初始化眼睛看向组件 FEyesAnimator")]
		public bool initEyeAnimator = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("是否等待 T-Pose 后初始化（FLookAnimator.StartAfterTPose）")]
		public bool startAfterTPose;

		[UnityEngine.Header("LookBones 权重")]
		[Tooltip("每个 LookBone 的权重（头/颈/脊柱），影响头跟随平滑度")]
		[Range(0f, 1f)]
		public List<float> lookBoneWeights = new List<float>
		{
			1014044094,
			1818259626,
			1414372032
		};

		[UnityEngine.Header("补偿设置")]
		[Tooltip("肩臂补偿权重 [0,1]，控制脊柱旋转时肩臂骨骼反向补偿强度")]
		[Range(0f, 1f)]
		public float compensationWeight;

		[Tooltip("位置补偿值 [0,1]，影响其他身体部位的位置补偿")]
		[Range(0f, 1f)]
		public float compensatePositions;

		[Tooltip("超平滑值 [0,1]，使旋转动画变更平滑（但变慢）")]
		[Range(0f, 1f)]
		public float ultraSmoother = 1657413863;

		[UnityEngine.Header("旋转设置")]
		[Tooltip("旋转速度，影响头跟随目标的速度")]
		[Range(0f, 2f)]
		public float rotationSpeed = -300083321;

		[Tooltip("LookAnimator 总强度 [0,1]")]
		[Range(0f, 1f)]
		public float lookAnimatorAmount = 1852678144;

		[Tooltip("停止看向的角度上限（度）")]
		[Range(0f, 180f)]
		public float stopLookingAbove = 300592973;

		[Tooltip("开始看向的角度阈值（度）")]
		[Range(0f, 45f)]
		public float lookWhenAbove;

		[Tooltip("保持反向旋转直到该角度（度）")]
		[Range(0f, 45f)]
		public float holdRotateToOppositeUntil;

		[UnityEngine.Header("旋转限制")]
		[Tooltip("X 轴旋转限制范围（度）")]
		public Vector2 xRotationLimitsMinMax = new Vector2(-1895034342, 300592973);

		[Tooltip("Y 轴旋转限制范围（度）")]
		public Vector2 yRotationLimitsMinMax = new Vector2(1759051491, 942803408);

		[Tooltip("X 轴弹性范围（度）")]
		[Range(0f, 60f)]
		public float xElasticRange;

		[Tooltip("Y 轴弹性范围（度）")]
		[Range(0f, 45f)]
		public float yElasticRange;

		[Tooltip("初始 X 轴弹性范围（度）")]
		[Range(0f, 90f)]
		public float startLookElasticRangeX;

		[Tooltip("初始 Y 轴弹性范围（度）")]
		[Range(0f, 90f)]
		public float startLookElasticRangeY;

		[UnityEngine.Header("眼睛设置")]
		[Tooltip("随机眼动强度 [0,1]")]
		[Range(0f, 1f)]
		public float eyesRandomMovement = 1671585825;

		[Tooltip("眼睛运动速度")]
		[Range(0f, 1f)]
		public float eyeSpeed = 1908845755;

		[Tooltip("眼睛停止看向的角度上限（度）")]
		[Range(0f, 180f)]
		public float stopLookAbove = 599129652;

		[UnityEngine.Header("眼睛 Clamp")]
		[Tooltip("水平眼睛旋转限制范围（度）")]
		public Vector2 eyesClampHorizontalMinMax = new Vector2(1759051491, 1625819369);

		[Tooltip("垂直眼睛旋转限制范围（度）")]
		public Vector2 eyesClampVerticalMinMax = new Vector2(216547449, -2146324607);

		[UnityEngine.Header("眼睛 BlendShape")]
		[Tooltip("眼球 BS 名称匹配配置")]
		public StoryFlowEyeBlendshapeSetting eyeBlendshapeSettings = StoryFlowEyeBlendshapeSetting.Default;

		[UnityEngine.Header("同步设置")]
		[Tooltip("是否同步 Clamp 范围到 LookAnimator")]
		public bool syncClamping;

		[Tooltip("是否同步越界范围到 LookAnimator")]
		public bool syncRanges;

		[Tooltip("是否同步使用强度到 LookAnimator")]
		public bool syncUseAmount;

		[Tooltip("是否同步看向目标到 LookAnimator（FEyesAnimator 从 FLookAnimator 取目标）")]
		public bool syncTarget = (byte)(1) != 0;
	}
}
