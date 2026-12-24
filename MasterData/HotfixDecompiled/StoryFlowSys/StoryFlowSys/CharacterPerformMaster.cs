namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CharacterPerformMaster : MonoBehaviour, IStoryFlowActorComponent
	{
		private struct HandIKBones
		{
			public Transform LeftHand;

			public Transform RightHand;

			public Transform LeftMiddle;

			public Transform RightMiddle;

			public Transform LeftElbow;

			public Transform RightElbow;

			public Transform LeftShoulder;

			public Transform RightShoulder;

			public Transform Spine;

			public Transform Hips;

			public Transform UpperChest;
		}

		[Header("Cinema状态监控")]
		private int _currentID = -1;

		[Header("组件")]
		public CharacterPerformGraph animSystem;

		public Animator animator;

		public EyeBlinkManager blinkManager;

		[Header("全局状态监控")]
		public MasterPlayMode MasterCurrentPlayMode;

		private MasterPlayMode _prevMasterPlayMode;

		public int CharacterID;

		public bool FreezeAnimTrans;

		[Header("延时过渡状态监控")]
		private bool _delayCinemaTrans;

		private bool _delayBodyTrans;

		private bool _delayEyebrowTrans;

		private bool _delayEyesTrans;

		private bool _delayMouthTrans;

		private bool _delayMouthBlankTrans;

		private bool _delayMouthRestoreTrans;

		private CinemaPerformConfigMeta _prevCinemaConfig = new CinemaPerformConfigMeta();

		private BodyPerformConfig _prevFullCharacterAnimConfig = new BodyPerformConfig();

		private BodyPerformConfig _prevBodyConfig = new BodyPerformConfig();

		private EyebrowPerformConfig _prevEyebrowConfig = new EyebrowPerformConfig();

		private EyesPerformConfig _prevEyesConfig = new EyesPerformConfig();

		private MouthPerformConfig _prevMouthConfig = new MouthPerformConfig();

		private bool _fullCharacterDelayEvaluateImmediately;

		private bool _bodyDelayEvaluateImmediately;

		private Action _cachedResetClothAction;

		private Action<int, bool> _bodyRelevantHandheldLoader;

		private int _animKey;

		private MasterPlayMode _reactiveMode;

		private bool _canLoadHandheld;

		private const int MaxIKBoneCount = 13;

		private static readonly RigIKChain[] IKLimbs;

		private RigConstraintHandler _rigIK;

		private IFullBodyIKTargetSource _fullBodyIKSource;

		private bool _fullBodyIKSolving;

		private readonly Transform[] _ikBones = new Transform[13];

		private readonly Vector3[] _ikBonePositions = new Vector3[13];

		private readonly Quaternion[] _ikBoneRotations = new Quaternion[13];

		private int _ikBoneCount;

		[HideInInspector]
		[SerializeField]
		[Tooltip("编辑器动作模式")]
		public MasterMode currentMode;

		[HideInInspector]
		[SerializeField]
		[Tooltip("启用自动化混合时长防穿模")]
		public bool useAutoTransTime;

		[HideInInspector]
		[SerializeField]
		[Tooltip("启用自动化镜像防穿模")]
		public bool useAutoMirror;

		private bool transRiskCalculateThrowHeadTailAway = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[HideInInspector]
		[SerializeField]
		[Tooltip("优化双臂贴近动作风险计算值")]
		public bool transRiskCalculateOptimizeArmApproachingPose = (byte)(1) != 0;

		[HideInInspector]
		[SerializeField]
		[Tooltip("穿模风险计算步进次数")]
		public int fullAutoTransCheckStep = 10;

		[HideInInspector]
		[SerializeField]
		[Tooltip("自动化混合时长范围")]
		public Vector2 TransTimeRange = new Vector2(-1889653745, 1908845755);

		[HideInInspector]
		[SerializeField]
		[Tooltip("使用面部骨骼动画")]
		public bool useFaceBone;

		[Header("坐姿IK矫正配置")]
		private bool _useIkFootOffset;

		private bool _useIKFootOffsetWhenBodyUp;

		private int _sitOffsetClearID;

		private bool prevUseFaceBone;

		private bool inProgramMouthAnim;

		private MouthPerformConfig _pendingMouthConfig;

		[Header("坐姿IK矫正运行时参数")]
		private float pelvisHeightOffset;

		private float _realPelvisHeightOffset;

		private float _transPelvisHeightDuration;

		private float _pelvisHeightTickRemainder;

		private const float SlotMoveThreshold = 0.001f;

		private const float SlotAngleThresholdDeg = 0.01f;

		[Header("Root控制相关状态监控")]
		private Vector3 actorSlotWorldPosition;

		private Quaternion actorSlotWorldRotation;

		private Vector3 prevActorSlotWorldPosition;

		private Quaternion prevActorSlotWorldRotation;

		private Vector3 actorOriWorldPosition;

		private Quaternion actorOriWorldRotation;

		private Vector3 actorInitWorldPosition;

		private Quaternion actorInitWorldRotation;

		private int currentTemplateID = -1;

		private int prevTemplateID = -1;

		private bool hasInitRootmotion;

		private bool hasTriggerContinue;

		private Vector3 rightHandPrevPosition;

		private Vector3 leftHandPrevPosition;

		private Vector3 rightElbowPrevPosition;

		private Vector3 leftElbowPrevPosition;

		private HandRelativeArmPosition rightHandCurrentRelativePosition;

		private HandRelativeArmPosition leftHandCurrentRelativePosition;

		private HandRelativeArmPosition rightHandPrevRelativePosition;

		private HandRelativeArmPosition leftHandPrevRelativePosition;

		private bool armPositionInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[HideInInspector]
		[SerializeField]
		[Tooltip("手臂空间位置X值范围")]
		public Vector2 XRange;

		[HideInInspector]
		[SerializeField]
		[Tooltip("手臂空间位置Y值范围")]
		public Vector2 YRange;

		[HideInInspector]
		[SerializeField]
		[Tooltip("手臂空间位置Z值范围")]
		public Vector2 ZRange;

		[HideInInspector]
		[SerializeField]
		[Tooltip("前胸局部空间X轴网格划分值")]
		public float[] XClipLine;

		[HideInInspector]
		[SerializeField]
		[Tooltip("前胸局部空间Y轴网格划分值")]
		public float[] YClipLine;

		[HideInInspector]
		[SerializeField]
		[Tooltip("前胸局部空间Z轴网格划分值")]
		public float[] ZClipLine;

		[HideInInspector]
		[SerializeField]
		[Tooltip("右手位置组件")]
		public Transform rightHandPosition;

		[HideInInspector]
		[SerializeField]
		[Tooltip("左手位置组件")]
		public Transform leftHandPosition;

		[HideInInspector]
		[SerializeField]
		[Tooltip("右手肘位置组件")]
		public Transform rightElbowPosition;

		[HideInInspector]
		[SerializeField]
		[Tooltip("左手肘位置组件")]
		public Transform leftElbowPosition;

		private bool autoCalculateTags;

		private bool prevAutoCalculateTags;

		private bool animBeginRefresh;

		private bool animRefreshed;

		[HideInInspector]
		[SerializeField]
		[Tooltip("显示自动化防穿Debug网格")]
		public bool showGrid;

		[HideInInspector]
		[SerializeField]
		[Tooltip("左视图")]
		public bool viewLeft;

		[HideInInspector]
		[SerializeField]
		[Tooltip("逐步显示过渡过程")]
		public bool showDebugStep;

		[HideInInspector]
		[SerializeField]
		[Tooltip("步进位置")]
		public int debugStep = ExprUtility.Add((-201418147), (201418157));

		[HideInInspector]
		[SerializeField]
		[Tooltip("debug可视化Object")]
		public DebugShowScript debugObject;

		[HideInInspector]
		[SerializeField]
		[Tooltip("debug相机Object")]
		public GameObject CameraHolder;

		[HideInInspector]
		[SerializeField]
		[Tooltip("前视debug网格Object")]
		public GameObject FrontGrid;

		[HideInInspector]
		[SerializeField]
		[Tooltip("左视debug网格Object")]
		public GameObject LeftGrid;

		private bool debug;

		private bool prevDebug;

		private bool prevShowGrid;

		private bool prevViewLeft;

		private int prevDebugStep = ExprUtility.Add((-201418147), (201418157));

		private bool prevShowDebugStep;

		[Tooltip("enable hand IK clipping fix")]
		public bool useIKHandFix;

		public EHandIKControlType ikControlType;

		[Tooltip("The weight of the IK")]
		[Range(0f, 1f)]
		public float weight = 1908845755;

		[Tooltip("The offset of the collision center from the breast")]
		public Vector3 breastColliCenterOffset = Vector3.zero;

		[Tooltip("The radius of the breast collision area")]
		[Range(0f, 0.2f)]
		public float breastColliRadius = 1657413863;

		[Tooltip("The offset of the collision center from the spine")]
		public Vector3 waistColliCenterOffset = Vector3.zero;

		[Tooltip("The radius of the waist collision area")]
		[Range(0f, 0.2f)]
		public float waistColliRadius = 1657413863;

		[Tooltip("The offset of the collision center from the hips")]
		public Vector3 skirtColliCenterOffset = Vector3.zero;

		[Tooltip("The radius of the skirt collision area")]
		[Range(0f, 0.2f)]
		public float skirtColliRadius;

		public Vector3 handOffsetLeft = Vector3.zero;

		[FormerlySerializedAs("elbowTargetLeft")]
		[Range(-1f, 1f)]
		public float elbowTargetOffsetLeft;

		public Vector3 handOffsetRight = Vector3.zero;

		[Range(-1f, 1f)]
		public float elbowTargetOffsetRight;

		[Tooltip("DrawDebugInfo")]
		public bool drawDebugInfo;

		[Space(10f)]
		[HideInInspector]
		private bool _spacer;

		private HandIKResult _leftHandCache = HandIKResult.Empty;

		private HandIKResult _rightHandCache = HandIKResult.Empty;

		private const float HandIKBlendDuration = 0.5f;

		private float _handIKWeightTarget;

		private bool _handIKYielded;

		private RigConstraintHandler _handIKBoneSource;

		private HandIKBones _handIKBones;

		private bool _handIKBonesValid;

		private bool _handIKBoneResolved;

		private bool _handIKBoneWarned;

		private readonly List<object> _handIKClipOwners = new List<object>();

		private bool _handIKCloseDeferred;

		private bool _handIKCloseImmediate;

		private HandIKConfig _configFrom;

		private HandIKConfig _configTarget;

		private float _configTransitionDuration;

		private float _configBlend = 1908845755;

		public bool ApplyRootMotionControl { get; set; } = (byte)(1) != 0;

		public bool RevertSitOffsetWhenStoryEnd { get; set; } = (byte)(1) != 0;

		public bool useEyesOverwriteAnim { get; set; }

		public bool useBodySwitchBlink { get; set; }

		public int currentEmo { get; set; }

		public float pelvisHeightBlendTime { get; private set; }

		public bool canNextClearRecordRootmotion { get; set; }

		public Vector3 rightHandCurrectPosition { get; set; }

		public Vector3 leftHandCurrectPosition { get; set; }

		public Vector3 rightElbowCurrectPosition { get; set; }

		public Vector3 leftElbowCurrectPosition { get; set; }

		private bool InitCinemaAnimSystem()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00bc;
				case 2:
					num = ((!((CharacterPerformGraph)(animSystem)).InitAndStartCharacterPerformSystemCinema()) ? 8 : 1);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00bc;
				case 0:
					if (MasterCurrentPlayMode == (MasterPlayMode)(1))
					{
						num = 2;
						break;
					}
					goto IL_00bc;
				default:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("CinemaStoryMaster InitAnimSystem"))), (((byte)(0))) != 0);
					((CharacterPerformMaster)(this)).InitReferComponents();
					num = ((!((CharacterPerformGraph)(animSystem)).CinemaLevelGraphIsValid()) ? 3 : 7);
					break;
				case 1:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("InitAndStartCharacterPerformSystemCinema Done"))), (((byte)(0))) != 0);
					return (byte)(1) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
					{
						StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("InitAndStartCharacterPerformSystemCinema False, (animSystem != null = "), (((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0, (string)(")(animator != null = "), (((UnityEngine.Object)(animator) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0, (string)(")(masterCurrentPlayMode = "), (string)(MasterCurrentPlayMode.ToString()), (string)(")"))), (((byte)(1))) != 0);
						return (byte)(0) != 0;
					}
					IL_00bc:
					num = 6;
					break;
				}
			}
		}

		private void UpdateCinemaSystem()
		{
					goto __obf_state_9_default;
			__obf_state_9_0:
				if (_delayCinemaTrans)
				{
					goto __obf_state_9_1;
				}
				return;
			__obf_state_9_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_9_0;
				}
				return;
			__obf_state_9_1:
				if (((CharacterPerformMaster)(this)).DelayCinemaLevelTransAnim((CinemaPerformConfigMeta)(_prevCinemaConfig)))
				{
					goto __obf_state_9_2;
				}
				return;
			__obf_state_9_2:
				_delayCinemaTrans = (byte)(0) != 0;
				return;


		}

		public void CinemaLevelTransAnim(CinemaPerformConfigMeta cinemaPerformConfig)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" CinemaLevelTransAnim Delay"))), (((byte)(0))) != 0);
					_delayCinemaTrans = (byte)(1) != 0;
					_prevCinemaConfig = cinemaPerformConfig;
					return;
				case 3:
					if ((UnityEngine.Object)(cinemaPerformConfig.animationClip) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 6:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						goto IL_009e;
					}
					goto IL_00d6;
				case 7:
					((CharacterPerformMaster)(this)).ExecuteCinemaTransAnim((CinemaPerformConfigMeta)(cinemaPerformConfig));
					return;
				case 0:
					StoryFlowActorLifecycle.Wake((LogicPerformGraphBase)(animSystem));
					num = (((CharacterPerformGraph)(animSystem)).CheckExecuteCinemaTransValid() ? 2 : 5);
					break;
				case 1:
					MasterCurrentPlayMode = (MasterPlayMode)(1);
					((CharacterPerformMaster)(this)).InitMasterAnimSys();
					goto IL_009e;
				case 2:
					if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				default:
					{
						if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_00d6;
					}
					IL_00d6:
					num = 1;
					break;
					IL_009e:
					num = 0;
					break;
				}
			}
		}

		private bool DelayCinemaLevelTransAnim(CinemaPerformConfigMeta cinemaPerformConfig)
		{
					goto __obf_state_10_default;
			__obf_state_10_0:
				if (!((CharacterPerformGraph)(animSystem)).CheckExecuteCinemaTransValid())
				{
					goto IL_006b;
				}
				goto __obf_state_10_2;
			__obf_state_10_default:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_10_1;
				}
				goto IL_006b;
			__obf_state_10_4:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_10_1:
				if (((CharacterPerformGraph)(animSystem)).CinemaLevelGraphIsValid())
				{
					goto __obf_state_10_0;
				}
				goto IL_006b;
			__obf_state_10_2:
				{
					((CharacterPerformMaster)(this)).ExecuteCinemaTransAnim((CinemaPerformConfigMeta)(cinemaPerformConfig));
					return (byte)(1) != 0;
				}
			IL_006b:
				goto __obf_state_10_4;


		}

		private void ExecuteCinemaTransAnim(CinemaPerformConfigMeta cinemaPerformConfig)
		{
			((CharacterPerformMaster)(this)).SetReactiveCinemaTransState((MasterPlayMode)(1), (BlendType)((int)cinemaPerformConfig.transABBlendType), (cinemaPerformConfig.transABFullTime));
			_currentID = ((CharacterPerformGraph)(animSystem)).CinemaLevelAnimTrans((CinemaPerformConfigMeta)(cinemaPerformConfig));
		}

		public void SetCinemaLevelAnimTime(float time, bool pause = true, bool reverse = false)
		{
					goto __obf_state_11_default;
			__obf_state_11_default:
				if (MasterCurrentPlayMode != (MasterPlayMode)(1))
				{
					return;
				}
				goto __obf_state_11_3;
			__obf_state_11_3:
				if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_11_1;
			__obf_state_11_1:
				if (((CharacterPerformGraph)(animSystem)).CinemaLevelGraphIsValid())
				{
					goto __obf_state_11_0;
				}
				return;
			__obf_state_11_0:
				((CharacterPerformGraph)(animSystem)).SetCinemaLevelAnimTime((_currentID), (time), ((pause ? ((byte)1) : ((byte)0))) != 0, ((reverse ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public void Stop()
		{
					goto __obf_state_12_default;
			__obf_state_12_default:
				if (MasterCurrentPlayMode == (MasterPlayMode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_12_2;
				}
				return;
			__obf_state_12_3:
				if (!((CharacterPerformGraph)(animSystem)).CinemaLevelGraphIsValid())
				{
					return;
				}
				goto __obf_state_12_1;
			__obf_state_12_2:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_12_3;
				}
				return;
			__obf_state_12_1:
				((CharacterPerformGraph)(animSystem)).StopCinemaLevelAnim();
				return;


		}

		void IStoryFlowActorComponent.OnActorSleep()
		{
		}

		void IStoryFlowActorComponent.OnActorWake()
		{
		}

		private void Awake()
		{
			MasterCurrentPlayMode = (MasterPlayMode)(0);
			_prevMasterPlayMode = (MasterPlayMode)(0);
			hasInitRootmotion = (byte)(0) != 0;
			hasTriggerContinue = (byte)(0) != 0;
			armPositionInit = (byte)(1) != 0;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
			_delayCinemaTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayBodyTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayEyebrowTrans = (byte)(0) != 0;
			_delayEyesTrans = (byte)(0) != 0;
			_delayMouthTrans = (byte)(0) != 0;
			_delayMouthBlankTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayMouthRestoreTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			inProgramMouthAnim = (byte)(0) != 0;
			_prevMouthConfig = new MouthPerformConfig();
			_pendingMouthConfig = null;
			_fullCharacterDelayEvaluateImmediately = (byte)(0) != 0;
			_bodyDelayEvaluateImmediately = (byte)(0) != 0;
		}

		private void Update()
		{
					goto __obf_state_13_default;
			__obf_state_13_1:
				if (MasterCurrentPlayMode != (MasterPlayMode)3)
				{
					goto __obf_state_13_3;
				}
				goto IL_0065;
			__obf_state_13_3:
				if (MasterCurrentPlayMode == (MasterPlayMode)2)
				{
					goto IL_0065;
				}
				goto __obf_state_13_2;
			__obf_state_13_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_13_4;
				}
				goto IL_0075;
			__obf_state_13_0:
				((CharacterPerformMaster)(this)).UpdateReactiveSystem();
				return;
			__obf_state_13_5:
				((CharacterPerformMaster)(this)).UpdateCinemaSystem();
				return;
			__obf_state_13_4:
				if (((LogicPerformGraphBase)(animSystem)).IsDormant)
				{
					return;
				}
				goto IL_0075;
			__obf_state_13_2:
				{
					if (MasterCurrentPlayMode == (MasterPlayMode)(1))
					{
						goto __obf_state_13_5;
					}
					return;
				}
			IL_0065:
				goto __obf_state_13_0;
			IL_0075:
				goto __obf_state_13_1;


		}

		public bool InitMasterAnimSys()
		{
					goto __obf_state_14_default;
			__obf_state_14_7:
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto IL_0049;
				}
				goto __obf_state_14_1;
			__obf_state_14_0:
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("InitAndStartCharacterPerformSystemCinema Done"))), (((byte)(0))) != 0);
				goto IL_018d;
			__obf_state_14_9:
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("InitAndStartCharacterPerformSystemReactive"))), (((byte)(0))) != 0);
				((CharacterPerformGraph)(animSystem)).ModifyPlayableGraphStructFaceBone(((useFaceBone ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0069;
			__obf_state_14_3:
				return (byte)(0) != 0;
			__obf_state_14_5:
				if (((CharacterPerformGraph)(animSystem)).InitAndStartCharacterPerformSystemCinema())
				{
					goto __obf_state_14_0;
				}
				goto IL_018d;
			__obf_state_14_default:
				((CharacterPerformMaster)(this)).InitReferComponents();
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_14_7;
				}
				goto IL_0049;
			__obf_state_14_2:
				if (!((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_14_4;
				}
				goto IL_0069;
			__obf_state_14_1:
				if (!((CharacterPerformGraph)(animSystem)).CinemaLevelGraphIsValid())
				{
					goto __obf_state_14_5;
				}
				goto IL_018d;
			__obf_state_14_4:
				if (((CharacterPerformGraph)(animSystem)).InitAndStartCharacterPerformSystemReactive())
				{
					goto __obf_state_14_9;
				}
				goto IL_0069;
			__obf_state_14_6:
				{
					return ((CharacterPerformGraph)(animSystem)).FullGraphIsValid();
				}
			IL_0069:
				goto __obf_state_14_6;
			IL_018d:
				goto __obf_state_14_2;
			IL_0049:
				goto __obf_state_14_3;


		}

		void IStoryFlowActorComponent.OnActorSessionEnd()
		{
			((CharacterPerformMaster)(this)).ClearSitPelvisHeightOffset((((byte)(0))) != 0, (0));
			((CharacterPerformMaster)(this)).ResetFullBodyIKForPoolReturn();
			MasterCurrentPlayMode = (MasterPlayMode)(0);
			_prevMasterPlayMode = (MasterPlayMode)(0);
			FreezeAnimTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((CharacterPerformMaster)(this)).canNextClearRecordRootmotion = (((byte)(0))) != 0;
			armPositionInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_cachedResetClothAction = null;
			_bodyRelevantHandheldLoader = null;
			_canLoadHandheld = (byte)(0) != 0;
			_animKey = ExprUtility.Multiply((-1691519837), (0));
			_reactiveMode = (MasterPlayMode)(0);
			_prevCinemaConfig = new CinemaPerformConfigMeta();
			_prevFullCharacterAnimConfig = new BodyPerformConfig();
			_prevBodyConfig = new BodyPerformConfig();
			_prevEyebrowConfig = new EyebrowPerformConfig();
			_prevEyesConfig = new EyesPerformConfig();
			inProgramMouthAnim = (byte)(0) != 0;
			_prevMouthConfig = new MouthPerformConfig();
			_pendingMouthConfig = null;
			_delayCinemaTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayBodyTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayEyebrowTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayEyesTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayMouthTrans = (byte)(0) != 0;
			_delayMouthBlankTrans = (byte)(0) != 0;
			_delayMouthRestoreTrans = (byte)(0) != 0;
			_fullCharacterDelayEvaluateImmediately = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_bodyDelayEvaluateImmediately = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_currentID = -1;
			currentTemplateID = -1;
			prevTemplateID = -1;
			hasInitRootmotion = (byte)(0) != 0;
			hasTriggerContinue = (byte)(0) != 0;
		}

		private void InitReferComponents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
					goto IL_0031;
				case 1:
					if ((UnityEngine.Object)(blinkManager) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 7:
					animSystem = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CharacterPerformGraph>();
					break;
				case 6:
					animSystem = ((UnityEngine.Component)(this)).GetComponent<CharacterPerformGraph>();
					goto IL_0079;
				case 5:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0079;
				case 4:
					{
						blinkManager = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<EyeBlinkManager>();
						return;
					}
					IL_0031:
					num = 1;
					continue;
					IL_0079:
					num = 5;
					continue;
				}
				num = 3;
			}
		}

		private void SetReactiveCinemaTransState(MasterPlayMode currentPlayMode, BlendType blendType, float blendTime)
		{
			MasterCurrentPlayMode = currentPlayMode;
			((CharacterPerformMaster)(this)).UpdateReactiveCinemaSystemState((ABTransConfigMeta)(new ABTransConfigMeta
			{
				transABBlendType = blendType,
				transABFullTime = blendTime
			}));
		}

		private void UpdateReactiveCinemaSystemState(ABTransConfigMeta config)
		{
			int num = 20;
			uLipSyncBlendShape uLipSyncBlendShape2 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((CharacterPerformGraph)(animSystem)).ReactiveJustInit)
					{
						num = 16;
						break;
					}
					goto IL_00e5;
				case 14:
					config.transABFullTime = 1913848805;
					goto IL_018c;
				case 22:
					uLipSyncBlendShape2 = (uLipSyncBlendShape)obj;
					if ((UnityEngine.Object)(uLipSyncBlendShape2) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_027e;
				case 15:
					switch (_prevMasterPlayMode)
					{
					case MasterPlayMode.None:
						num = 23;
						goto end_IL_0009;
					case MasterPlayMode.Cinema:
						num = 18;
						goto end_IL_0009;
					}
					goto IL_055c;
				case 4:
					((CharacterPerformGraph)(animSystem)).UseProgramCharacterAnim = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_0138;
				case 8:
					switch (MasterCurrentPlayMode)
					{
					case MasterPlayMode.Cinema:
						num = 2;
						goto end_IL_0009;
					case MasterPlayMode.None:
						return;
					case MasterPlayMode.Reactive:
						num = 15;
						goto end_IL_0009;
					case MasterPlayMode.ReactiveCinema:
						num = 9;
						goto end_IL_0009;
					}
					goto IL_0138;
				case 23:
					((CharacterPerformMaster)(this)).CinemaTransToReactive((ABTransConfigMeta)(new ABTransConfigMeta
					{
						transABBlendType = (BlendType)ExprUtility.Multiply((-1691519837), (0)),
						transABFullTime = 1913848805
					}));
					((CharacterPerformGraph)(animSystem)).SetReactiveAnimStateToJustInit();
					goto IL_055c;
				case 18:
					if (((CharacterPerformGraph)(animSystem)).ReactiveJustInit)
					{
						num = 17;
						break;
					}
					goto IL_01fa;
				case 1:
					if (((CharacterPerformGraph)(animSystem)).CinemaJustInit)
					{
						num = 14;
						break;
					}
					goto IL_018c;
				case 21:
					((CharacterPerformMaster)(this)).CinemaTransToReactive((ABTransConfigMeta)(config));
					((CharacterPerformGraph)(animSystem)).SetReactiveAnimStateToJustInit();
					goto IL_03b2;
				case 6:
					if (((CharacterPerformGraph)(animSystem)).CinemaJustInit)
					{
						num = 10;
						break;
					}
					goto IL_043f;
				case 2:
					switch (_prevMasterPlayMode)
					{
					case MasterPlayMode.ReactiveCinema:
						num = 6;
						goto end_IL_0009;
					case MasterPlayMode.Reactive:
						num = 1;
						goto end_IL_0009;
					case MasterPlayMode.None:
						num = 0;
						goto end_IL_0009;
					}
					goto IL_02a7;
				case 13:
					((CharacterPerformMaster)(this)).ClearSitPelvisHeightOffset((((byte)(0))) != 0, (0));
					((CharacterPerformGraph)(animSystem)).UseProgramCharacterAnim = (((byte)(0))) != 0;
					goto IL_0138;
				case 10:
					config.transABFullTime = 1913848805;
					goto IL_043f;
				case 9:
					switch (_prevMasterPlayMode)
					{
					case MasterPlayMode.None:
						num = 7;
						goto end_IL_0009;
					case MasterPlayMode.Cinema:
						num = 12;
						goto end_IL_0009;
					}
					goto IL_03b2;
				case 17:
					config.transABFullTime = 1913848805;
					goto IL_01fa;
				case 24:
					((CharacterPerformMaster)(this)).CinemaTransToReactive((ABTransConfigMeta)(config));
					((CharacterPerformGraph)(animSystem)).SetReactiveAnimStateToJustInit();
					goto IL_055c;
				default:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					if (!((CharacterPerformGraph)(animSystem)).CharacterGraphValid())
					{
						return;
					}
					num = 8;
					break;
				case 3:
				{
					LipSyncManager lipSyncManager = ((CharacterPerformGraph)(animSystem)).LipSyncManagerInst;
					obj = ((UnityEngine.Object)(lipSyncManager) != (UnityEngine.Object)(null) ? lipSyncManager.sULipSyncBlendShape : null);
					num = 22;
					break;
				}
				case 27:
					((CharacterPerformGraph)(animSystem)).UseProgramCharacterAnim = (((byte)(0))) != 0;
					goto IL_0138;
				case 11:
					((uLipSyncBlendShape)(uLipSyncBlendShape2)).UseStyleCloseMouth = ((((CharacterPerformGraph)(animSystem)).UseProgramCharacterAnim ? ((byte)1) : ((byte)0))) != 0;
					goto IL_027e;
				case 0:
					((CharacterPerformMaster)(this)).ReactiveTransToCinema((ABTransConfigMeta)(new ABTransConfigMeta
					{
						transABBlendType = (BlendType)(0),
						transABFullTime = 1913848805
					}));
					((CharacterPerformGraph)(animSystem)).SetCinemaAnimStateToJustInit();
					goto IL_02a7;
				case 16:
					config.transABFullTime = 1913848805;
					goto IL_00e5;
				case 7:
					((CharacterPerformMaster)(this)).CinemaTransToReactive((ABTransConfigMeta)(new ABTransConfigMeta
					{
						transABBlendType = (BlendType)(0),
						transABFullTime = 1913848805
					}));
					((CharacterPerformGraph)(animSystem)).SetReactiveAnimStateToJustInit();
					goto IL_03b2;
				case 26:
					((CharacterPerformMaster)(this)).ReactiveTransToCinema((ABTransConfigMeta)(config));
					((CharacterPerformGraph)(animSystem)).SetCinemaAnimStateToJustInit();
					goto IL_02a7;
				case 25:
					((CharacterPerformMaster)(this)).ReactiveTransToCinema((ABTransConfigMeta)(config));
					((CharacterPerformGraph)(animSystem)).SetCinemaAnimStateToJustInit();
					goto IL_02a7;
				case 19:
					{
						_prevMasterPlayMode = MasterCurrentPlayMode;
						return;
					}
					IL_055c:
					num = 4;
					break;
					IL_00e5:
					num = 21;
					break;
					IL_027e:
					num = 19;
					break;
					IL_02a7:
					num = 13;
					break;
					IL_043f:
					num = 26;
					break;
					IL_03b2:
					num = 27;
					break;
					IL_018c:
					num = 25;
					break;
					IL_01fa:
					num = 24;
					break;
					IL_0138:
					num = 3;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private void ReactiveTransToCinema(ABTransConfigMeta abTransConfig)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PureTransUnit)(((CharacterPerformGraph)(animSystem)).CinemaReactiveTransUnit)).inA)
					{
						break;
					}
					return;
				case 1:
					((CharacterPerformGraph)(animSystem)).ReactiveTransToCinema((ABTransConfigMeta)(abTransConfig));
					return;
				}
				num = 1;
			}
		}

		private void CinemaTransToReactive(ABTransConfigMeta abTransConfig)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PureTransUnit)(((CharacterPerformGraph)(animSystem)).CinemaReactiveTransUnit)).inB)
					{
						break;
					}
					return;
				case 1:
					((CharacterPerformGraph)(animSystem)).CinemaTransToReactive((ABTransConfigMeta)(abTransConfig), (Action)(new Action(SetInitRootMotion)));
					return;
				}
				num = 1;
			}
		}

		private void CinemaTransToReactiveNotSetInitRoot(ABTransConfigMeta abTransConfig)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CharacterPerformGraph)(animSystem)).CinemaTransToReactive((ABTransConfigMeta)(abTransConfig), (Action)(null));
					return;
				}
				if (!((PureTransUnit)(((CharacterPerformGraph)(animSystem)).CinemaReactiveTransUnit)).inB)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetFullBodyIKSource(IFullBodyIKTargetSource source)
		{
			_fullBodyIKSource = source;
		}

		public void ClearFullBodyIKSource(IFullBodyIKTargetSource source)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_fullBodyIKSource == source)
					{
						break;
					}
					return;
				case 0:
					_fullBodyIKSource = null;
					return;
				}
				num = 0;
			}
		}

		public RigConstraintHandler GetRigIKHandler()
		{
					goto __obf_state_15_default;
			__obf_state_15_2:
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_15_0;
				}
				goto IL_0048;
			__obf_state_15_default:
				if ((UnityEngine.Object)(_rigIK) == (UnityEngine.Object)(null))
				{
					goto __obf_state_15_2;
				}
				goto IL_0048;
			__obf_state_15_0:
				_rigIK = ((UnityEngine.Component)(animator)).GetComponent<RigConstraintHandler>();
				goto IL_0048;
			__obf_state_15_3:
				{
					return _rigIK;
				}
			IL_0048:
				goto __obf_state_15_3;


		}

		public void ResetFullBodyIKForPoolReturn()
		{
			((CharacterPerformMaster)(this)).ResetHandIKForPoolReturn();
			_fullBodyIKSource = null;
			((CharacterPerformMaster)(this)).StopFullBodyIK();
		}

		public void RestoreFullBodyIKBones()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_ikBones[num2] = null;
					num2 += 1;
					goto IL_00b9;
				default:
					num2 = 0;
					goto IL_00b9;
				case 2:
					((Transform)(_ikBones[num2])).SetLocalPositionAndRotation((_ikBonePositions[num2]), (_ikBoneRotations[num2]));
					goto IL_004d;
				case 3:
					if ((UnityEngine.Object)(_ikBones[num2]) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_004d;
				case 4:
					num = ((num2 < _ikBoneCount) ? 3 : 1);
					break;
				case 1:
					{
						_ikBoneCount = 0;
						return;
					}
					IL_00b9:
					num = 4;
					break;
					IL_004d:
					num = 5;
					break;
				}
			}
		}

		public unsafe void SolveFullBodyIK()
		{
			int num = 3;
			int num8 = default;
			RigConstraintHandler rigConstraintHandler = default;
			CharacterPerformMaster characterPerformMaster3 = default;
			int num6 = default;
			HandIKResult handIKResult = default;
			HandIKResult handIKResult2 = default;
			Vector3 vector = default;
			CharacterPerformMaster characterPerformMaster = default;
			FullBodyIKChainTarget fullBodyIKChainTarget = default;
			int num2 = default;
			while (true)
			{
				int num3;
				int num4;
				CharacterPerformMaster characterPerformMaster2;
				int num5;
				switch (num)
				{
				case 16:
					((CharacterPerformMaster)(this)).StopFullBodyIK();
					return;
				case 2:
					num3 = 0;
					goto IL_0319;
				case 17:
					if (!useIKHandFix)
					{
						num = 7;
						break;
					}
					goto IL_01dc;
				default:
					((CharacterPerformMaster)(this)).AdvanceSitPelvisHeightOffset((StoryFlowAnimCore.StoryDeltaTime));
					if (_realPelvisHeightOffset == 1913848805)
					{
						num = 17;
						break;
					}
					goto IL_01dc;
				case 14:
					if (!_useIkFootOffset)
					{
						goto IL_0092;
					}
					num = 13;
					break;
				case 18:
					num3 = (_useIKFootOffsetWhenBodyUp ? 1 : 0);
					goto IL_0319;
				case 7:
					num4 = ((_fullBodyIKSource != null) ? 1 : 0);
					goto IL_02df;
				case 13:
					num3 = 1;
					goto IL_0319;
				case 15:
				{
					int num7 = num8;
					rigConstraintHandler = ((CharacterPerformMaster)(this)).GetRigIKHandler();
					if (num7 != 0)
					{
						num = 10;
						break;
					}
					goto IL_0226;
				}
				case 4:
					((CharacterPerformMaster)(characterPerformMaster3)).SetHandIKYielded((((byte)num6)) != 0);
					((CharacterPerformMaster)(this)).EvaluateHandIK(out *(HandIKResult*)((UIntPtr)(&handIKResult)), out *(HandIKResult*)((UIntPtr)(&handIKResult2)));
					vector = new Vector3(1913848805, _realPelvisHeightOffset, 1913848805);
					if (_realPelvisHeightOffset < 1913848805)
					{
						num = 14;
						break;
					}
					goto IL_0092;
				case 12:
					if (!((RigConstraintHandler)(rigConstraintHandler)).SetManualEvaluation((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						goto IL_00de;
					}
					num = 0;
					break;
				case 1:
					characterPerformMaster2 = characterPerformMaster;
					num5 = 1;
					goto IL_0309;
				case 5:
					characterPerformMaster2 = characterPerformMaster;
					num5 = (((CharacterPerformMaster)(this)).TryGetTrackTarget((RigIKChain)(2), out *(FullBodyIKChainTarget*)((UIntPtr)(&fullBodyIKChainTarget))) ? 1 : 0);
					goto IL_0309;
				case 11:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02df;
				case 10:
					if (!(UnityEngine.Object)(rigConstraintHandler) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0226;
				case 8:
					if (((RigConstraintHandler)(rigConstraintHandler)).EnsureSceneIK())
					{
						num = 12;
						break;
					}
					goto IL_00de;
				case 0:
					_fullBodyIKSolving = (byte)(1) != 0;
					if (!((CharacterPerformMaster)(this)).TryGetTrackTarget((RigIKChain)(1), out *(FullBodyIKChainTarget*)((UIntPtr)(&fullBodyIKChainTarget))))
					{
						characterPerformMaster = this;
						num = 5;
					}
					else
					{
						characterPerformMaster = this;
						num = 1;
					}
					break;
				case 6:
					num = ((!(_realPelvisHeightOffset > 1913848805)) ? 2 : 18);
					break;
				case 9:
					_fullBodyIKSolving = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 19:
					{
						bool flag = (byte)num2 != 0;
						((CharacterPerformMaster)(this)).SetPelvis((RigConstraintHandler)(rigConstraintHandler), (vector));
						((CharacterPerformMaster)(this)).SetHand((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(1), (handIKResult), (vector));
						((CharacterPerformMaster)(this)).SetHand((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(2), (handIKResult2), (vector));
						((CharacterPerformMaster)(this)).SetFoot((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(3), ((flag ? ((byte)1) : ((byte)0))) != 0);
						((CharacterPerformMaster)(this)).SetFoot((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(ExprUtility.Add((2018297415), (-2018297411))), ((flag ? ((byte)1) : ((byte)0))) != 0);
						((CharacterPerformMaster)(this)).CaptureIKBones((RigConstraintHandler)(rigConstraintHandler));
						((RigConstraintHandler)(rigConstraintHandler)).SetIKWeight((1908845755));
						((RigConstraintHandler)(rigConstraintHandler)).ManualEvaluate((StoryFlowAnimCore.StoryDeltaTime));
						return;
					}
					IL_0092:
					num = 6;
					break;
					IL_0319:
					num2 = num3;
					num = 19;
					break;
					IL_0309:
					num6 = num5;
					characterPerformMaster3 = characterPerformMaster2;
					num = 4;
					break;
					IL_00de:
					num = 9;
					break;
					IL_01dc:
					num = 11;
					break;
					IL_0226:
					num = 16;
					break;
					IL_02df:
					num8 = num4;
					num = 15;
					break;
				}
			}
		}

		private unsafe void SetPelvis(RigConstraintHandler ik, Vector3 sit)
		{
			int num = 3;
			FullBodyIKChainTarget fullBodyIKChainTarget = default;
			Pose pose = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((RigConstraintHandler)(ik)).SetChainWeight((RigIKChain)(0), (fullBodyIKChainTarget.Weight));
					return;
				case 2:
					pose.position = Vector3.Lerp((pose.position), (fullBodyIKChainTarget.Pose.position), (fullBodyIKChainTarget.Weight));
					pose.rotation = Quaternion.Slerp((pose.rotation), (fullBodyIKChainTarget.Pose.rotation), (fullBodyIKChainTarget.Weight));
					num2 = 1908845755;
					goto IL_00c6;
				case 5:
					num2 = num3;
					if (((CharacterPerformMaster)(this)).TryGetTrackTarget((RigIKChain)(0), out *(FullBodyIKChainTarget*)((UIntPtr)(&fullBodyIKChainTarget))))
					{
						num = 1;
						break;
					}
					goto IL_00c6;
				default:
					pose = CharacterPerformMaster.ReadBone((RigConstraintHandler)(ik), (RigIKChain)(0));
					num3 = ((!(sit) == (Vector3.zero)) ? 1908845755 : 1913848805);
					num = 5;
					break;
				case 1:
					num = (fullBodyIKChainTarget.HasPose ? 2 : 4);
					break;
				case 0:
					{
						((RigConstraintHandler)(ik)).SetTargetWorldPose((RigIKChain)(0), ((pose.position) + (sit)), (pose.rotation));
						((RigConstraintHandler)(ik)).SetChainWeight((RigIKChain)(0), (num2));
						return;
					}
					IL_00c6:
					num = 0;
					break;
				}
			}
		}

		private unsafe void SetHand(RigConstraintHandler ik, RigIKChain chain, HandIKResult fix, Vector3 sit)
		{
			int num = 0;
			FullBodyIKChainTarget fullBodyIKChainTarget = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (1913848805), (1913848805), (1913848805));
					return;
				case 3:
					((RigConstraintHandler)(ik)).SetTargetWorldPose((RigIKChain)((int)chain), ((fullBodyIKChainTarget.Pose.position) + (sit)), (fullBodyIKChainTarget.Pose.rotation));
					goto IL_0138;
				case 5:
				{
					Pose pose = CharacterPerformMaster.ReadBone((RigConstraintHandler)(ik), (RigIKChain)((int)chain));
					Vector3 vector = (Vector3.Lerp((pose.position), (fix.IKPosition), (fix.PositionWeight))) + (sit);
					((RigConstraintHandler)(ik)).SetTargetWorldPose((RigIKChain)((int)chain), (vector), (pose.rotation));
					if (fix.HintWeight > 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_0062;
				}
				default:
					num = ((!((CharacterPerformMaster)(this)).TryGetTrackTarget((RigIKChain)((int)chain), out *(FullBodyIKChainTarget*)((UIntPtr)(&fullBodyIKChainTarget)))) ? 6 : 7);
					break;
				case 6:
					num = (fix.HasResult ? 5 : 1);
					break;
				case 4:
					((RigConstraintHandler)(ik)).SetHintWorldPosition((RigIKChain)((int)chain), ((fix.HintPosition) + (sit)), (fix.HintWeight));
					goto IL_0062;
				case 7:
					if (fullBodyIKChainTarget.HasPose)
					{
						num = 3;
						break;
					}
					goto IL_0138;
				case 8:
					((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (fullBodyIKChainTarget.Weight), (fullBodyIKChainTarget.Weight), (1913848805));
					return;
				case 2:
					{
						((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (1908845755), (1913848805), (fix.HintWeight));
						return;
					}
					IL_0062:
					num = 2;
					break;
					IL_0138:
					num = 8;
					break;
				}
			}
		}

		private unsafe void SetFoot(RigConstraintHandler ik, RigIKChain chain, bool pin)
		{
			int num = 2;
			FullBodyIKChainTarget fullBodyIKChainTarget = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (1913848805), (1913848805), (1913848805));
					return;
				default:
					if (((CharacterPerformMaster)(this)).TryGetTrackTarget((RigIKChain)((int)chain), out *(FullBodyIKChainTarget*)((UIntPtr)(&fullBodyIKChainTarget))))
					{
						num = 0;
					}
					else
					{
						num = (pin ? 1 : 4);
					}
					break;
				case 5:
					((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (fullBodyIKChainTarget.Weight), (fullBodyIKChainTarget.Weight), (1913848805));
					return;
				case 3:
					((RigConstraintHandler)(ik)).SetTargetWorldPose((RigIKChain)((int)chain), (fullBodyIKChainTarget.Pose.position), (fullBodyIKChainTarget.Pose.rotation));
					goto IL_0043;
				case 0:
					if (fullBodyIKChainTarget.HasPose)
					{
						num = 3;
						break;
					}
					goto IL_0043;
				case 1:
					{
						Pose pose = CharacterPerformMaster.ReadBone((RigConstraintHandler)(ik), (RigIKChain)((int)chain));
						((RigConstraintHandler)(ik)).SetTargetWorldPose((RigIKChain)((int)chain), (pose.position), (pose.rotation));
						((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (1908845755), (1913848805), (1913848805));
						return;
					}
					IL_0043:
					num = 5;
					break;
				}
			}
		}

		private void StopFullBodyIK()
		{
					goto __obf_state_16_default;
			__obf_state_16_0:
				_fullBodyIKSolving = (byte)(0) != 0;
				((CharacterPerformMaster)(this)).SetHandIKYielded((((byte)(0))) != 0);
				if ((UnityEngine.Object)(_rigIK) != (UnityEngine.Object)(null))
				{
					goto __obf_state_16_1;
				}
				return;
			__obf_state_16_1:
				((RigConstraintHandler)(_rigIK)).CleanupFullBodyIK();
				return;
			__obf_state_16_default:
				((CharacterPerformMaster)(this)).RestoreFullBodyIKBones();
				if (_fullBodyIKSolving)
				{
					goto __obf_state_16_0;
				}
				return;


		}

		private unsafe void CaptureIKBones(RigConstraintHandler ik)
		{
			int num2 = default;
			Transform transform = default;
			Transform transform2 = default;
			Transform transform3 = default;
			Transform transform4 = default;
					goto __obf_state_17_default;
			__obf_state_17_3:
				num2 += 1;
				goto IL_0087;
			__obf_state_17_6:
				num2 = 0;
				goto IL_0087;
			__obf_state_17_0:
				if (((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)((int)IKLimbs[num2]), out *(Transform*)((UIntPtr)(&transform)), out *(Transform*)((UIntPtr)(&transform2)), out *(Transform*)((UIntPtr)(&transform3))))
				{
					goto __obf_state_17_4;
				}
				goto IL_0107;
			__obf_state_17_5:
				((CharacterPerformMaster)(this)).CaptureIKBone((Transform)(transform4));
				goto IL_007e;
			__obf_state_17_default:
				_ikBoneCount = ExprUtility.Multiply((-1691519837), (0));
				if (((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)(ExprUtility.Multiply((-1691519837), (0))), out *(Transform*)((UIntPtr)(&transform4))))
				{
					goto __obf_state_17_5;
				}
				goto IL_007e;
			__obf_state_17_4:
				((CharacterPerformMaster)(this)).CaptureIKBone((Transform)(transform));
				((CharacterPerformMaster)(this)).CaptureIKBone((Transform)(transform2));
				((CharacterPerformMaster)(this)).CaptureIKBone((Transform)(transform3));
				goto IL_0107;
			__obf_state_17_2:
				{
					if (num2 < IKLimbs.Length)
					{
						goto __obf_state_17_0;
					}
					return;
				}
			IL_007e:
				goto __obf_state_17_6;
			IL_0087:
				goto __obf_state_17_2;
			IL_0107:
				goto __obf_state_17_3;


		}

		private unsafe void CaptureIKBone(Transform bone)
		{
			_ikBones[_ikBoneCount] = bone;
			((Transform)(bone)).GetLocalPositionAndRotation(out _ikBonePositions[_ikBoneCount], out _ikBoneRotations[_ikBoneCount]);
			_ikBoneCount += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		private unsafe bool TryGetTrackTarget(RigIKChain chain, out FullBodyIKChainTarget target)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((IFullBodyIKTargetSource)(_fullBodyIKSource)).TryGetChainTarget((RigIKChain)((int)chain), out target);
				case 2:
					return (byte)(0) != 0;
				}
				target = default;
				num = ((_fullBodyIKSource != null) ? 1 : 2);
			}
		}

		private unsafe static Pose ReadBone(RigConstraintHandler ik, RigIKChain chain)
		{
			int num = 2;
			Transform transform = default;
			Vector3 position = default;
			Quaternion rotation = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return Pose.identity;
				default:
					num = (((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))) ? 1 : 0);
					break;
				case 1:
					((Transform)(transform)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&position)), out *(Quaternion*)((UIntPtr)(&rotation)));
					return new Pose(position, rotation);
				}
			}
		}

		private void UpdateReactiveSystem()
		{
					goto __obf_state_18_default;
			__obf_state_18_4:
				if (((CharacterPerformMaster)(this)).DelayRestoreMouthAnimState())
				{
					goto __obf_state_18_1;
				}
				return;
			__obf_state_18_18:
				if (_delayMouthBlankTrans)
				{
					goto __obf_state_18_8;
				}
				goto IL_01a2;
			__obf_state_18_12:
				_delayEyesTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_0201;
			__obf_state_18_17:
				if (((CharacterPerformMaster)(this)).DelayMouthTransAnim((MouthPerformConfig)(_pendingMouthConfig)))
				{
					goto __obf_state_18_2;
				}
				goto IL_017c;
			__obf_state_18_11:
				_delayBodyTrans = (byte)(0) != 0;
				goto IL_0110;
			__obf_state_18_13:
				if (_delayMouthTrans)
				{
					goto __obf_state_18_17;
				}
				goto IL_017c;
			__obf_state_18_1:
				_delayMouthRestoreTrans = (byte)(0) != 0;
				return;
			__obf_state_18_8:
				if (((CharacterPerformMaster)(this)).DelayMouthToBlank())
				{
					goto __obf_state_18_14;
				}
				goto IL_01a2;
			__obf_state_18_10:
				if (((CharacterPerformMaster)(this)).DelayBodyTransAnim((BodyPerformConfig)(_prevBodyConfig), ((_bodyDelayEvaluateImmediately ? ((byte)1) : ((byte)0))) != 0))
				{
					goto __obf_state_18_11;
				}
				goto IL_0110;
			__obf_state_18_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_18_7;
				}
				return;
			__obf_state_18_15:
				if (_delayMouthRestoreTrans)
				{
					goto __obf_state_18_4;
				}
				return;
			__obf_state_18_14:
				_delayMouthBlankTrans = (byte)(0) != 0;
				goto IL_01a2;
			__obf_state_18_0:
				if (_delayEyesTrans)
				{
					goto __obf_state_18_16;
				}
				goto IL_0201;
			__obf_state_18_2:
				_delayMouthTrans = (byte)(0) != 0;
				_pendingMouthConfig = null;
				goto IL_017c;
			__obf_state_18_3:
				if (((CharacterPerformMaster)(this)).DelayEyebrowTransAnim((EyebrowPerformConfig)(_prevEyebrowConfig)))
				{
					goto __obf_state_18_5;
				}
				goto IL_01d6;
			__obf_state_18_7:
				if (_delayBodyTrans)
				{
					goto __obf_state_18_10;
				}
				goto IL_0110;
			__obf_state_18_5:
				_delayEyebrowTrans = (byte)(0) != 0;
				goto IL_01d6;
			__obf_state_18_9:
				if (_delayEyebrowTrans)
				{
					goto __obf_state_18_3;
				}
				goto IL_01d6;
			__obf_state_18_16:
				{
					if (((CharacterPerformMaster)(this)).DelayEyesTransAnim((EyesPerformConfig)(_prevEyesConfig)))
					{
						goto __obf_state_18_12;
					}
					goto IL_0201;
				}
			IL_0110:
				goto __obf_state_18_9;
			IL_01d6:
				goto __obf_state_18_0;
			IL_01a2:
				goto __obf_state_18_15;
			IL_017c:
				goto __obf_state_18_18;
			IL_0201:
				goto __obf_state_18_13;


		}

		public bool ForceInitReactiveAnimSystem()
		{
			MasterCurrentPlayMode = (MasterPlayMode)3;
			return ((CharacterPerformMaster)(this)).InitReactiveAnimSystem();
		}

		private bool InitReactiveAnimSystem()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((CharacterPerformGraph)(animSystem)).InitAndStartCharacterPerformSystemReactive() ? 2 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					if (MasterCurrentPlayMode == (MasterPlayMode)3)
					{
						num = 0;
						break;
					}
					goto IL_005e;
				case 1:
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_005e;
				default:
					((CharacterPerformMaster)(this)).InitReferComponents();
					if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_005e;
				case 2:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("InitAndStartCharacterPerformSystemReactive"))), (((byte)(0))) != 0);
					((CharacterPerformGraph)(animSystem)).ModifyPlayableGraphStructFaceBone(((useFaceBone ? ((byte)1) : ((byte)0))) != 0);
					return (byte)(1) != 0;
				case 5:
					{
						StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("InitAndStartCharacterPerformSystemReactive False, (animSystem != null = "), (((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0, (string)(")(animator != null = "), (((UnityEngine.Object)(animator) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0, (string)(")(masterCurrentPlayMode = "), (string)(MasterCurrentPlayMode.ToString()), (string)(")"))), (((byte)(1))) != 0);
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_005e:
					num = 5;
					break;
				}
			}
		}

		public void BodyTransAnim(BodyPerformConfig bodyConfig, Action<int, bool> bodyRelevantHandheldLoader, int animKey, MasterPlayMode reactiveMode, bool canLoadHandheld, bool evaluateImmediately)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" BodyTransAnim "), (string)(((UnityEngine.Object)(bodyConfig.bodyPerformConfig.animationClip)).name), (string)(" startTime: "), (bodyConfig.bodyPerformConfig.startCutTime))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01a7;
				case 3:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						goto IL_00d2;
					}
					goto IL_01a7;
				case 2:
					MasterCurrentPlayMode = reactiveMode;
					((CharacterPerformMaster)(this)).InitMasterAnimSys();
					goto IL_00d2;
				case 1:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" BodyTransAnim Delay"))), (((byte)(0))) != 0);
					_delayBodyTrans = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_bodyDelayEvaluateImmediately = evaluateImmediately;
					_prevBodyConfig = bodyConfig;
					_bodyRelevantHandheldLoader = bodyRelevantHandheldLoader;
					_animKey = animKey;
					_reactiveMode = reactiveMode;
					_canLoadHandheld = canLoadHandheld;
					((CharacterPerformGraph)(animSystem)).PrepareDelayBodyTrans((BodyPerformConfig)(bodyConfig));
					return;
				case 5:
					num = (((CharacterPerformGraph)(animSystem)).CheckExecuteBodyTransValid() ? 4 : 1);
					break;
				case 4:
					{
						((CharacterPerformMaster)(this)).ExecuteBodyTransAnim((BodyPerformConfig)(bodyConfig), (Action<int, bool>)(bodyRelevantHandheldLoader), (animKey), (MasterPlayMode)((int)reactiveMode), ((canLoadHandheld ? ((byte)1) : ((byte)0))) != 0, ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01a7:
					num = 2;
					break;
					IL_00d2:
					num = 5;
					break;
				}
			}
		}

		private bool DelayBodyTransAnim(BodyPerformConfig bodyConfig, bool evaluateImmediately)
		{
					goto __obf_state_19_default;
			__obf_state_19_4:
				if (!((CharacterPerformGraph)(animSystem)).CheckExecuteBodyTransValid())
				{
					goto IL_0036;
				}
				goto __obf_state_19_3;
			__obf_state_19_1:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_19_4;
				}
				goto IL_0036;
			__obf_state_19_2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_19_default:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_19_1;
				}
				goto IL_0036;
			__obf_state_19_3:
				{
					((CharacterPerformMaster)(this)).ExecuteBodyTransAnim((BodyPerformConfig)(bodyConfig), (Action<int, bool>)(_bodyRelevantHandheldLoader), (_animKey), (MasterPlayMode)((int)_reactiveMode), ((_canLoadHandheld ? ((byte)1) : ((byte)0))) != 0, ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
					_bodyRelevantHandheldLoader = null;
					_animKey = 0;
					_canLoadHandheld = (byte)(0) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0036:
				goto __obf_state_19_2;


		}

		private unsafe void ExecuteBodyTransAnim(BodyPerformConfig bodyConfig, Action<int, bool> bodyRelevantHandheldLoader, int bodyAnimKey, MasterPlayMode reactiveMode, bool canLoadHandheld, bool evaluateImmediately)
		{
			int num = 5;
			float transABFullTime = default;
			bool mirror = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return;
				case 0:
					((CharacterPerformMaster)(this)).CalculateAutoTransParam((bodyConfig.bodyPerformConfig.transABFullTime), ((bodyConfig.bodyPerformConfig.mirror ? ((byte)1) : ((byte)0))) != 0, out *(float*)((UIntPtr)(&transABFullTime)), out *(bool*)((UIntPtr)(&mirror)));
					bodyConfig.bodyPerformConfig.transABFullTime = transABFullTime;
					bodyConfig.bodyPerformConfig.mirror = mirror;
					((CharacterPerformMaster)(this)).SetReactiveCinemaTransState((MasterPlayMode)((int)reactiveMode), (BlendType)((int)bodyConfig.bodyPerformConfig.transABBlendType), (bodyConfig.bodyPerformConfig.transABFullTime));
					((CharacterPerformGraph)(animSystem)).BodyTransAnim((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
					if (bodyRelevantHandheldLoader != null)
					{
						num = 3;
						break;
					}
					goto IL_01c9;
				case 6:
					if (((CharacterPerformMaster)(this)).useBodySwitchBlink)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					bodyRelevantHandheldLoader(bodyAnimKey, canLoadHandheld);
					return;
				case 10:
					((EyeBlinkManager)(blinkManager)).TryProceduralBlink((ProceduralBlinkTrigger)(0));
					return;
				default:
					num = ((!FreezeAnimTrans) ? 1 : 9);
					break;
				case 1:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 9:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" ExecuteBodyTransAnim "), (string)(((UnityEngine.Object)(bodyConfig.bodyPerformConfig.animationClip)).name), (string)("Has been frozen."))), (((byte)(0))) != 0);
					return;
				case 8:
					switch (ExprUtility.Subtract(((int)reactiveMode), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 2:
						num = 0;
						break;
					default:
						return;
					case 1:
						num = 2;
						break;
					case 0:
						return;
					}
					break;
				case 2:
					((CharacterPerformMaster)(this)).SetReactiveCinemaTransState((MasterPlayMode)((int)reactiveMode), (BlendType)((int)bodyConfig.bodyPerformConfig.transABBlendType), (bodyConfig.bodyPerformConfig.transABFullTime));
					((CharacterPerformGraph)(animSystem)).BodyTransAnim((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
					if (bodyRelevantHandheldLoader != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					{
						bodyRelevantHandheldLoader(bodyAnimKey, canLoadHandheld);
						goto IL_01c9;
					}
					IL_01c9:
					num = 6;
					break;
				}
			}
		}

		private void CalculateAutoTransParam(float oriTransABFullTime, bool oriMirror, out float transABFullTime, out bool mirror)
		{
			int num = 13;
			ref Vector2 reference = default;
			float y = default;
			ref Vector2 reference3 = default;
			ref Vector2 reference5 = default;
			ref Vector2 reference6 = default;
			float x = default;
			float num4 = default;
			float num3 = default;
			while (true)
			{
				ref Vector2 reference2;
				float num2;
				ref Vector2 reference4;
				float num5;
				switch (num)
				{
				case 8:
					reference.y = y;
					transABFullTime = Mathf.Lerp((TransTimeRange.y), (TransTimeRange.x), (((CharacterPerformMaster)(this)).CalculateArmCrossPossibility((fullAutoTransCheckStep), ((int)(XRange.y - XRange.x + 1908845755)), ((int)ExprUtility.Add((YRange.y - YRange.x), (1908845755))), ((int)ExprUtility.Add((ZRange.y - ZRange.x), (1908845755))), ((int)XRange.x), ((int)YRange.x), ((int)ZRange.x), ((debug ? ((byte)1) : ((byte)0))) != 0)));
					goto IL_0526;
				case 5:
					if (!useAutoMirror)
					{
						num = 7;
						break;
					}
					goto IL_0526;
				case 1:
					reference2 = ref reference3;
					num2 = TransTimeRange.y;
					goto IL_05bd;
				case 3:
					reference4 = ref reference5;
					num5 = 1913848805;
					goto IL_0594;
				case 15:
					reference2 = ref reference3;
					num2 = 1913848805;
					goto IL_05bd;
				case 16:
					if (autoCalculateTags)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					animBeginRefresh = (byte)(1) != 0;
					return;
				case 11:
				{
					reference6.x = x;
					ref Vector2 transTimeRange2 = ref TransTimeRange;
					if (!(TransTimeRange.y >= 1913848805))
					{
						reference3 = ref transTimeRange2;
						num = 15;
					}
					else
					{
						reference3 = ref transTimeRange2;
						num = 1;
					}
					break;
				}
				case 6:
				{
					mirror = (oriMirror ? 1 : 0) == 0;
					((CharacterPerformMaster)(this)).rightHandCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).leftHandCurrectPosition)));
					((CharacterPerformMaster)(this)).leftHandCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).rightHandCurrectPosition)));
					((CharacterPerformMaster)(this)).rightElbowCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).leftElbowCurrectPosition)));
					((CharacterPerformMaster)(this)).leftElbowCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).rightElbowCurrectPosition)));
					HandRelativeArmPosition handRelativeArmPosition = rightHandCurrentRelativePosition;
					rightHandCurrentRelativePosition = leftHandCurrentRelativePosition;
					leftHandCurrentRelativePosition = handRelativeArmPosition;
					transABFullTime = Mathf.Lerp((TransTimeRange.y), (TransTimeRange.x), (num4));
					goto IL_01a3;
				}
				case 14:
					if ((double)num4 < 148753800)
					{
						num = 6;
						break;
					}
					goto IL_0340;
				case 10:
					mirror = (byte)(0) != 0;
					goto IL_01a3;
				case 7:
				{
					ref Vector2 transTimeRange = ref TransTimeRange;
					if (!(TransTimeRange.x >= 1913848805))
					{
						reference5 = ref transTimeRange;
						num = 3;
					}
					else
					{
						reference5 = ref transTimeRange;
						num = 0;
					}
					break;
				}
				case 12:
					transABFullTime = Mathf.Lerp((TransTimeRange.y), (TransTimeRange.x), (num3));
					goto IL_01a3;
				case 0:
					reference4 = ref reference5;
					num5 = TransTimeRange.x;
					goto IL_0594;
				case 4:
					num3 = ((CharacterPerformMaster)(this)).CalculateArmCrossPossibility((fullAutoTransCheckStep), ((int)(ExprUtility.Subtract((XRange.y), (XRange.x)) + 1908845755)), ((int)ExprUtility.Add((YRange.y - YRange.x), (1908845755))), ((int)ExprUtility.Add((ExprUtility.Subtract((ZRange.y), (ZRange.x))), (1908845755))), ((int)XRange.x), ((int)YRange.x), ((int)ZRange.x), (((byte)(0))) != 0);
					num4 = ((CharacterPerformMaster)(this)).CalculateArmCrossPossibility((((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).leftHandCurrectPosition))), (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).leftElbowCurrectPosition))), (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).rightHandCurrectPosition))), (((CharacterPerformMaster)(this)).GetMirrorPosition((((CharacterPerformMaster)(this)).rightElbowCurrectPosition))), (fullAutoTransCheckStep), ((int)(XRange.y - XRange.x + 1908845755)), ((int)(YRange.y - YRange.x + 1908845755)), ((int)(ZRange.y - ZRange.x + 1908845755)), ((int)XRange.x), ((int)YRange.x), ((int)ZRange.x), (((byte)(0))) != 0);
					if (num4 < num3)
					{
						num = 14;
						break;
					}
					goto IL_0340;
				default:
					transABFullTime = oriTransABFullTime;
					mirror = oriMirror;
					num = ((currentMode == (MasterMode)2) ? 10 : 9);
					break;
				case 17:
					if (useAutoMirror)
					{
						num = 4;
						break;
					}
					goto IL_01a3;
				case 9:
					{
						if (useAutoTransTime)
						{
							num = 5;
							break;
						}
						goto IL_0526;
					}
					IL_0594:
					x = num5;
					reference6 = ref reference4;
					num = 11;
					break;
					IL_05bd:
					y = num2;
					reference = ref reference2;
					num = 8;
					break;
					IL_0340:
					num = 12;
					break;
					IL_01a3:
					num = 16;
					break;
					IL_0526:
					num = 17;
					break;
				}
			}
		}

		public void EyebrowTransAnim(EyebrowPerformConfig eyebrowConfig)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!((CharacterPerformGraph)(animSystem)).CheckExecuteEyebrowTransValid()) ? 0 : 1);
					break;
				case 0:
					_delayEyebrowTrans = (byte)(1) != 0;
					_prevEyebrowConfig = eyebrowConfig;
					return;
				case 3:
					((CharacterPerformMaster)(this)).InitMasterAnimSys();
					goto IL_0052;
				default:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0089;
				case 4:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						goto IL_0052;
					}
					goto IL_0089;
				case 1:
					{
						((CharacterPerformMaster)(this)).ExecuteEyebrowTransAnim((EyebrowPerformConfig)(eyebrowConfig));
						return;
					}
					IL_0089:
					num = 3;
					break;
					IL_0052:
					num = 2;
					break;
				}
			}
		}

		private bool DelayEyebrowTransAnim(EyebrowPerformConfig eyebrowConfig)
		{
					goto __obf_state_20_default;
			__obf_state_20_4:
				if (!((CharacterPerformGraph)(animSystem)).CheckExecuteEyebrowTransValid())
				{
					goto IL_0036;
				}
				goto __obf_state_20_1;
			__obf_state_20_default:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_20_0;
				}
				goto IL_0036;
			__obf_state_20_0:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_20_4;
				}
				goto IL_0036;
			__obf_state_20_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_20_1:
				{
					((CharacterPerformMaster)(this)).ExecuteEyebrowTransAnim((EyebrowPerformConfig)(eyebrowConfig));
					return (byte)(1) != 0;
				}
			IL_0036:
				goto __obf_state_20_3;


		}

		private void ExecuteEyebrowTransAnim(EyebrowPerformConfig eyebrowConfig)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" ExecuteEyebrowTransAnim "), (string)(((UnityEngine.Object)(eyebrowConfig.eyebrowPerformConfig.animationClip)).name), (string)("Has been frozen."))), (((byte)(0))) != 0);
					return;
				default:
					num = ((!FreezeAnimTrans) ? 0 : 3);
					break;
				case 1:
					((CharacterPerformGraph)(animSystem)).EyebrowTransAnim((EyebrowPerformConfig)(eyebrowConfig));
					return;
				}
			}
		}

		public void EyesTransAnim(EyesPerformConfig eyesConfig)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CharacterPerformMaster)(this)).InitMasterAnimSys();
					goto IL_0026;
				default:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0036;
				case 5:
					_delayEyesTrans = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_prevEyesConfig = eyesConfig;
					return;
				case 1:
					num = (((CharacterPerformGraph)(animSystem)).CheckExecuteEyesTransValid() ? 4 : 5);
					break;
				case 0:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						goto IL_0026;
					}
					goto IL_0036;
				case 4:
					{
						((CharacterPerformMaster)(this)).ExecuteEyesTransAnim((EyesPerformConfig)(eyesConfig));
						return;
					}
					IL_0036:
					num = 2;
					break;
					IL_0026:
					num = 1;
					break;
				}
			}
		}

		private bool DelayEyesTransAnim(EyesPerformConfig eyesConfig)
		{
					goto __obf_state_21_default;
			__obf_state_21_4:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_21_2;
				}
				goto IL_0052;
			__obf_state_21_2:
				if (!((CharacterPerformGraph)(animSystem)).CheckExecuteEyesTransValid())
				{
					goto IL_0052;
				}
				goto __obf_state_21_0;
			__obf_state_21_default:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_21_4;
				}
				goto IL_0052;
			__obf_state_21_3:
				return (byte)(0) != 0;
			__obf_state_21_0:
				{
					((CharacterPerformMaster)(this)).ExecuteEyesTransAnim((EyesPerformConfig)(eyesConfig));
					return (byte)(1) != 0;
				}
			IL_0052:
				goto __obf_state_21_3;


		}

		private void ExecuteEyesTransAnim(EyesPerformConfig eyesConfig)
		{
			int num = 2;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					flag = ((EyeBlinkManager)(blinkManager)).TryProceduralBlink((ProceduralBlinkTrigger)(ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0077;
				case 4:
					if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0077;
				default:
					num = (FreezeAnimTrans ? 3 : 1);
					break;
				case 1:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 3:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" ExecuteEyesTransAnim "), (string)(((UnityEngine.Object)(eyesConfig.eyesPerformConfig.animationClip)).name), (string)("Has been frozen."))), (((byte)(0))) != 0);
					return;
				case 0:
					flag = (byte)(0) != 0;
					if (((CharacterPerformMaster)(this)).useEyesOverwriteAnim)
					{
						num = 4;
						break;
					}
					goto IL_0077;
				case 5:
					{
						((CharacterPerformGraph)(animSystem)).EyesTransAnim((EyesPerformConfig)(eyesConfig), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0077:
					num = 5;
					break;
				}
			}
		}

		public bool BlinkOnce(EyesOverwritePerformConfig blinkConfig)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
					{
						goto IL_0099;
					}
					num = 1;
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0099;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!blinkConfig.eyesOverwriteConfig.useEyesOverwriteAnim) ? 2 : 3);
					break;
				case 1:
					{
						return ((CharacterPerformGraph)(animSystem)).ExecuteBlink((EyesOverwritePerformConfig)(blinkConfig));
					}
					IL_0099:
					num = 4;
					break;
				}
			}
		}

		public bool CloseEyes(EyesOverwritePerformConfig eyeCloseConfig)
		{
					goto __obf_state_22_default;
			__obf_state_22_0:
				return ((CharacterPerformGraph)(animSystem)).ExecuteCloseEyes((EyesOverwritePerformConfig)(eyeCloseConfig));
			__obf_state_22_3:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_22_0;
				}
				goto IL_0069;
			__obf_state_22_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_22_3;
				}
				goto IL_0069;
			__obf_state_22_2:
				{
					return (byte)(0) != 0;
				}
			IL_0069:
				goto __obf_state_22_2;


		}

		public bool OpenEyes()
		{
					goto __obf_state_23_default;
			__obf_state_23_2:
				return ((CharacterPerformGraph)(animSystem)).ExecuteOpenEye();
			__obf_state_23_3:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_23_2;
				}
				goto IL_0026;
			__obf_state_23_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_23_3;
				}
				goto IL_0026;
			__obf_state_23_0:
				{
					return (byte)(0) != 0;
				}
			IL_0026:
				goto __obf_state_23_0;


		}

		public bool CheckInCloseEyes()
		{
					goto __obf_state_24_default;
			__obf_state_24_1:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_24_2;
				}
				goto IL_0032;
			__obf_state_24_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_24_1;
				}
				goto IL_0032;
			__obf_state_24_2:
				return ((CharacterPerformGraph)(animSystem)).CheckInCloseEyes();
			__obf_state_24_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0032:
				goto __obf_state_24_0;


		}

		public void ResetMouthProgramState()
		{
			inProgramMouthAnim = (byte)(0) != 0;
			_prevMouthConfig = new MouthPerformConfig();
			_pendingMouthConfig = null;
			_delayMouthTrans = (byte)(0) != 0;
			_delayMouthBlankTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_delayMouthRestoreTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void MouthTransAnim(MouthPerformConfig mouthConfig)
		{
			int num = 0;
			object obj7 = default;
			object obj6 = default;
			object obj5 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj4;
				string text2;
				switch (num)
				{
				case 2:
					num = (((CharacterPerformGraph)(animSystem)).CheckExecuteMouthTransValid() ? 7 : 9);
					break;
				case 8:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(obj7), (string)(obj6), (string)(obj5))), (((byte)(0))) != 0);
					_prevMouthConfig = mouthConfig;
					return;
				case 4:
					obj3 = obj2;
					obj4 = obj;
					text2 = "null";
					goto IL_01ab;
				case 1:
					obj3 = obj2;
					obj4 = obj;
					text2 = ((UnityEngine.Object)(mouthConfig.mouthPerformConfig.animationClip)).name;
					goto IL_01ab;
				case 3:
					num = ((!inProgramMouthAnim) ? 2 : 10);
					break;
				case 5:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						goto IL_00bd;
					}
					goto IL_0121;
				case 9:
					_delayMouthTrans = (byte)(1) != 0;
					_pendingMouthConfig = mouthConfig;
					return;
				default:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0121;
				case 6:
					((CharacterPerformMaster)(this)).InitMasterAnimSys();
					goto IL_00bd;
				case 10:
				{
					string text = ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name;
					if (!(UnityEngine.Object)(mouthConfig.mouthPerformConfig.animationClip) != (UnityEngine.Object)(null))
					{
						obj = " MouthTransAnim swallowed by program mouth, clip: ";
						obj2 = text;
						num = 4;
					}
					else
					{
						obj = " MouthTransAnim swallowed by program mouth, clip: ";
						obj2 = text;
						num = 1;
					}
					break;
				}
				case 7:
					{
						((CharacterPerformMaster)(this)).ExecuteMouthTransAnim((MouthPerformConfig)(mouthConfig));
						return;
					}
					IL_01ab:
					obj5 = text2;
					obj6 = obj4;
					obj7 = obj3;
					num = 8;
					break;
					IL_0121:
					num = 6;
					break;
					IL_00bd:
					num = 3;
					break;
				}
			}
		}

		private bool DelayMouthTransAnim(MouthPerformConfig mouthConfig)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0042;
				case 4:
					if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
					{
						num = 6;
						break;
					}
					goto IL_0042;
				case 6:
					if (((CharacterPerformGraph)(animSystem)).CheckExecuteMouthTransValid())
					{
						num = 2;
						break;
					}
					goto IL_0042;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (inProgramMouthAnim ? 5 : 0);
					break;
				case 2:
					{
						((CharacterPerformMaster)(this)).ExecuteMouthTransAnim((MouthPerformConfig)(mouthConfig));
						return (byte)(1) != 0;
					}
					IL_0042:
					num = 3;
					break;
				}
			}
		}

		private void ExecuteMouthTransAnim(MouthPerformConfig mouthConfig)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" ExecuteMouthTransAnim "), (string)(((UnityEngine.Object)(mouthConfig.mouthPerformConfig.animationClip)).name), (string)("Has been frozen."))), (((byte)(0))) != 0);
					return;
				default:
					num = (FreezeAnimTrans ? 1 : 0);
					break;
				case 3:
					((CharacterPerformGraph)(animSystem)).MouthTransAnim((MouthPerformConfig)(mouthConfig));
					return;
				}
			}
		}

		public void TransMouthToBlank()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CharacterPerformMaster)(this)).InitMasterAnimSys();
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0094;
				case 0:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						num = 8;
						break;
					}
					goto IL_0103;
				case 8:
					num = ((!((CharacterPerformGraph)(animSystem)).CheckExecuteMouthTransValid()) ? 4 : 5);
					break;
				default:
					if (inProgramMouthAnim)
					{
						return;
					}
					num = 7;
					break;
				case 4:
					_delayMouthBlankTrans = (byte)(1) != 0;
					return;
				case 7:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0103;
				case 2:
					if (((CharacterPerformGraph)(animSystem)).FullGraphIsValid())
					{
						return;
					}
					goto IL_0094;
				case 6:
					_delayMouthBlankTrans = (byte)(1) != 0;
					return;
				case 5:
					{
						((CharacterPerformMaster)(this)).ExecuteMouthToBlank();
						return;
					}
					IL_0103:
					num = 1;
					break;
					IL_0094:
					num = 6;
					break;
				}
			}
		}

		private bool DelayMouthToBlank()
		{
					goto __obf_state_25_default;
			__obf_state_25_default:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_25_1;
				}
				goto IL_0022;
			__obf_state_25_2:
				return (byte)(0) != 0;
			__obf_state_25_4:
				if (((CharacterPerformGraph)(animSystem)).CheckExecuteMouthTransValid())
				{
					goto __obf_state_25_3;
				}
				goto IL_0022;
			__obf_state_25_1:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_25_4;
				}
				goto IL_0022;
			__obf_state_25_3:
				{
					((CharacterPerformMaster)(this)).ExecuteMouthToBlank();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0022:
				goto __obf_state_25_2;


		}

		private unsafe void ExecuteMouthToBlank()
		{
			MouthPerformConfig prevMouthConfig = default;
					goto __obf_state_26_default;
			__obf_state_26_2:
				if (((CharacterPerformGraph)(animSystem)).TransMouthToBlank(out *(MouthPerformConfig*)((UIntPtr)(&prevMouthConfig))))
				{
					goto __obf_state_26_0;
				}
				return;
			__obf_state_26_0:
				_prevMouthConfig = prevMouthConfig;
				inProgramMouthAnim = (byte)(1) != 0;
				return;
			__obf_state_26_default:
				if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_26_2;


		}

		public void RestoreMouthAnimState()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
					{
						goto IL_006f;
					}
					num = 5;
					break;
				case 4:
					_delayMouthBlankTrans = (byte)(0) != 0;
					return;
				case 8:
					_delayMouthRestoreTrans = (byte)(1) != 0;
					return;
				case 1:
					_delayMouthRestoreTrans = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 5:
					num = ((!((CharacterPerformGraph)(animSystem)).CheckExecuteMouthTransValid()) ? 1 : 3);
					break;
				default:
					num = (inProgramMouthAnim ? 0 : 4);
					break;
				case 7:
					if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_006f;
				case 0:
					if (_prevMouthConfig == null)
					{
						return;
					}
					num = 7;
					break;
				case 3:
					{
						((CharacterPerformMaster)(this)).ExecuteRestoreMouthAnimState();
						return;
					}
					IL_006f:
					num = 8;
					break;
				}
			}
		}

		private bool DelayRestoreMouthAnimState()
		{
					goto __obf_state_27_default;
			__obf_state_27_1:
				if (!((CharacterPerformGraph)(animSystem)).CheckExecuteMouthTransValid())
				{
					goto IL_0083;
				}
				goto __obf_state_27_0;
			__obf_state_27_default:
				if (!(UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_27_3;
				}
				goto IL_0083;
			__obf_state_27_3:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_27_1;
				}
				goto IL_0083;
			__obf_state_27_4:
				return (byte)(0) != 0;
			__obf_state_27_0:
				{
					((CharacterPerformMaster)(this)).ExecuteRestoreMouthAnimState();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0083:
				goto __obf_state_27_4;


		}

		private void ExecuteRestoreMouthAnimState()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(animSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_delayMouthBlankTrans = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_prevMouthConfig.mouthPerformConfig.startCutTime = _prevMouthConfig.mouthPerformConfig.endCutTime;
					_prevMouthConfig.mouthPerformConfig.playingMode = (PlayingMode)ExprUtility.Multiply((-1691519837), (0));
					_prevMouthConfig.mouthPerformConfig.transABBlendType = (BlendType)(1);
					_prevMouthConfig.mouthPerformConfig.transABFullTime = -1530698754;
					_prevMouthConfig.mouthPerformConfig.transStaticBlendType = (BlendType)(1);
					_prevMouthConfig.mouthPerformConfig.transStaticFullTime = 1913848805;
					((CharacterPerformGraph)(animSystem)).MouthTransAnim((MouthPerformConfig)(_prevMouthConfig));
					inProgramMouthAnim = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}

		public void OverwriteRightHand(bool overwrite, SimplePerformConfigMeta config)
		{
					goto __obf_state_28_default;
			__obf_state_28_2:
				((CharacterPerformGraph)(animSystem)).OverWriteRightGlobalHand(((overwrite ? ((byte)1) : ((byte)0))) != 0, (SimplePerformConfigMeta)(config));
				return;
			__obf_state_28_1:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_28_2;
				}
				return;
			__obf_state_28_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_28_1;
				}
				return;


		}

		public void OverwriteLeftHand(bool overwrite, SimplePerformConfigMeta config)
		{
					goto __obf_state_29_default;
			__obf_state_29_0:
				((CharacterPerformGraph)(animSystem)).OverWriteLeftGlobalHand(((overwrite ? ((byte)1) : ((byte)0))) != 0, (SimplePerformConfigMeta)(config));
				return;
			__obf_state_29_2:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_29_0;
				}
				return;
			__obf_state_29_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_29_2;
				}
				return;


		}

		public bool CheckIsOverWriteRightHand()
		{
			return (byte)(0) != 0;
		}

		public bool CheckIsOverWriteLeftHand()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void ZeroActorRootTransform()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CharacterPerformMaster)(this)).ApplyRootMotionControl)
					{
						return;
					}
					break;
				case 1:
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("  Rootmotion ZeroActorRootTransform"))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position = (Vector3.zero);
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).rotation = (Quaternion.identity);
					return;
				}
				num = 1;
			}
		}

		public void TriggerRecordRootmotion(Vector3 newWorldPosition, Quaternion newWorldRotation)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CharacterPerformMaster)(this)).ApplyRootMotionControl)
					{
						return;
					}
					break;
				case 0:
					actorOriWorldPosition = newWorldPosition;
					actorOriWorldRotation = newWorldRotation;
					hasInitRootmotion = (byte)(1) != 0;
					hasTriggerContinue = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		private void ContinueRootMotion()
		{
					goto __obf_state_30_default;
			__obf_state_30_default:
				if (((CharacterPerformMaster)(this)).ApplyRootMotionControl)
				{
					goto __obf_state_30_2;
				}
				return;
			__obf_state_30_2:
				if (!hasInitRootmotion)
				{
					return;
				}
				goto __obf_state_30_3;
			__obf_state_30_3:
				if (!hasTriggerContinue)
				{
					return;
				}
				goto __obf_state_30_1;
			__obf_state_30_1:
				((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position = (actorOriWorldPosition);
				((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).rotation = (actorOriWorldRotation);
				hasTriggerContinue = (byte)(0) != 0;
				return;


		}

		public void SetRootMotion(Vector3 pos, Quaternion rot)
		{
			((CharacterPerformMaster)(this)).TriggerRecordRootmotion((pos), (rot));
			((CharacterPerformMaster)(this)).ContinueRootMotion();
		}

		private void SetInitRootMotion()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					break;
				case 0:
				{
					Transform transform = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform;
					((CharacterPerformMaster)(this)).SetRootMotion((((Transform)(transform)).position), (((Transform)(transform)).rotation));
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe void TriggerCutsceneChange(GameObject slotRef, int templateID, Vector3 initWorldPosition, Quaternion initWorldRotation)
		{
					goto __obf_state_31_default;
			__obf_state_31_4:
				if (!(Vector3.Distance((actorSlotWorldPosition), (prevActorSlotWorldPosition)) > 269102542))
				{
					goto __obf_state_31_3;
				}
				goto IL_0064;
			__obf_state_31_7:
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" 根运动跨剧情：槽位变动，归零硬切 templateID="), (currentTemplateID), (string)(" prev="), (prevTemplateID), (string)(" 槽位位置="), (string)(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref actorSlotWorldPosition)))->ToString((string)("F3"))), (string)(" prev="), (string)(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref prevActorSlotWorldPosition)))->ToString((string)("F3"))))), (((byte)(1))) != 0);
				((CharacterPerformMaster)(this)).ResetActorToSlot();
				((CharacterPerformGraph)(animSystem)).SetReactiveAnimStateToJustInit();
				goto IL_0226;
			__obf_state_31_2:
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" 根运动跨剧情：槽位未变，延续记录位姿 templateID="), (currentTemplateID))), (((byte)(1))) != 0);
				((CharacterPerformMaster)(this)).ContinueRootMotion();
				goto IL_0226;
			__obf_state_31_0:
				prevTemplateID = currentTemplateID;
				currentTemplateID = templateID;
				prevActorSlotWorldPosition = actorSlotWorldPosition;
				prevActorSlotWorldRotation = actorSlotWorldRotation;
				actorSlotWorldPosition = ((Transform)(((GameObject)(slotRef)).transform)).position;
				actorSlotWorldRotation = ((Transform)(((GameObject)(slotRef)).transform)).rotation;
				actorInitWorldPosition = initWorldPosition;
				actorInitWorldRotation = initWorldRotation;
				if (currentTemplateID == prevTemplateID)
				{
					goto __obf_state_31_4;
				}
				goto IL_0064;
			__obf_state_31_3:
				if (!(Quaternion.Angle((actorSlotWorldRotation), (prevActorSlotWorldRotation)) > 755033775))
				{
					goto __obf_state_31_2;
				}
				goto IL_0064;
			__obf_state_31_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_31_6;
			__obf_state_31_6:
				if (((CharacterPerformMaster)(this)).ApplyRootMotionControl)
				{
					goto __obf_state_31_0;
				}
				return;
			__obf_state_31_1:
				{
					((CharacterPerformMaster)(this)).canNextClearRecordRootmotion = (((byte)(1))) != 0;
					return;
				}
			IL_0226:
				goto __obf_state_31_1;
			IL_0064:
				goto __obf_state_31_7;


		}

		public void ResetActorToSlot()
		{
			int num = 3;
			CharacterPerformGraph characterPerformGraph = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CharacterPerformMaster)(this)).ApplyRootMotionControl)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).localRotation = (Quaternion.identity);
					hasInitRootmotion = (byte)(0) != 0;
					hasTriggerContinue = (byte)(0) != 0;
					CharacterPerformGraph characterPerformGraph2 = animSystem;
					if ((object)characterPerformGraph2 == null)
					{
						characterPerformGraph = characterPerformGraph2;
						num = 0;
					}
					else
					{
						characterPerformGraph = characterPerformGraph2;
						num = 1;
					}
					break;
				}
				case 0:
					return;
				case 1:
					((CharacterPerformGraph)(characterPerformGraph)).ResetBodyRootMotion();
					return;
				}
			}
		}

		public GameObject CatchPose(StationTemplatePostureType postureType, AnimationClip custromAnimClip, float cutstomAnimTime, Func<GameObject, GameObject> func)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CharacterPerformGraph)(animSystem)).ExecuteCatchPose((StationTemplatePostureType)((int)postureType), (AnimationClip)(custromAnimClip), (cutstomAnimTime), (Func<GameObject, GameObject>)(func));
				}
				StoryDebug.Log((string)("StorySceneManager CatchPose called"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null) && func != null)
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		private void AdvanceSitPelvisHeightOffset(float deltaTime)
		{
					goto __obf_state_32_default;
			__obf_state_32_1:
				_pelvisHeightTickRemainder = ExprUtility.Subtract((_pelvisHeightTickRemainder), (Time.fixedDeltaTime));
				((CharacterPerformMaster)(this)).UpdateSitPelvisHeightOffset();
				goto IL_0057;
			__obf_state_32_default:
				_pelvisHeightTickRemainder += deltaTime;
				goto IL_0057;
			__obf_state_32_0:
				{
					if (_pelvisHeightTickRemainder >= Time.fixedDeltaTime)
					{
						goto __obf_state_32_1;
					}
					return;
				}
			IL_0057:
				goto __obf_state_32_0;


		}

		private void UpdateSitPelvisHeightOffset()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					_transPelvisHeightDuration = ExprUtility.Add((_transPelvisHeightDuration), (Time.fixedDeltaTime));
					goto IL_00e0;
				case 0:
				{
					float num2 = StoryFlowBlendCurve.Evaluate((BlendType)(ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Divide((_transPelvisHeightDuration), (((CharacterPerformMaster)(this)).pelvisHeightBlendTime))));
					_realPelvisHeightOffset = Mathf.Lerp((_realPelvisHeightOffset), (pelvisHeightOffset), (num2));
					return;
				}
				case 3:
					if (_transPelvisHeightDuration < ((CharacterPerformMaster)(this)).pelvisHeightBlendTime)
					{
						num = 4;
						break;
					}
					goto IL_00e0;
				default:
					num = ((((CharacterPerformMaster)(this)).pelvisHeightBlendTime > 1913848805) ? 3 : 1);
					break;
				case 1:
					{
						_realPelvisHeightOffset = pelvisHeightOffset;
						return;
					}
					IL_00e0:
					num = 0;
					break;
				}
			}
		}

		public void SetNewSitPelvisHeightOffset(float heightOffset, float blendTime, bool useIkFoot, bool useIKFootOffsetWhenBodyUp, bool evaluateImmediately, int clearID)
		{
					goto __obf_state_33_default;
			__obf_state_33_default:
				if (MasterCurrentPlayMode == (MasterPlayMode)(1))
				{
					return;
				}
				goto __obf_state_33_2;
			__obf_state_33_2:
				((CharacterPerformMaster)(this)).InitSitPelvisHeightOffsetParam();
				pelvisHeightOffset = heightOffset;
				((CharacterPerformMaster)(this)).pelvisHeightBlendTime = (blendTime);
				_useIkFootOffset = useIkFoot;
				_useIKFootOffsetWhenBodyUp = useIKFootOffsetWhenBodyUp;
				_sitOffsetClearID = clearID;
				if (evaluateImmediately)
				{
					goto __obf_state_33_0;
				}
				return;
			__obf_state_33_0:
				((CharacterPerformMaster)(this)).UpdateSitPelvisHeightOffset();
				return;


		}

		public void ClearSitPelvisHeightOffset(bool useClearID, int clearID)
		{
					goto __obf_state_34_default;
			__obf_state_34_1:
				if (clearID != _sitOffsetClearID)
				{
					return;
				}
				goto IL_0063;
			__obf_state_34_default:
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" StorySceneManager ClearSitPelvisHeightOffset"))), (((byte)(0))) != 0);
				if (useClearID)
				{
					goto __obf_state_34_1;
				}
				goto IL_0063;
			__obf_state_34_2:
				{
					_sitOffsetClearID = 0;
					((CharacterPerformMaster)(this)).InitSitPelvisHeightOffsetParam();
					pelvisHeightOffset = 1913848805;
					((CharacterPerformMaster)(this)).pelvisHeightBlendTime = (1913848805);
					_useIkFootOffset = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_useIKFootOffsetWhenBodyUp = (byte)(0) != 0;
					_realPelvisHeightOffset = 1913848805;
					return;
				}
			IL_0063:
				goto __obf_state_34_2;


		}

		private void InitSitPelvisHeightOffsetParam()
		{
			_transPelvisHeightDuration = 1913848805;
			_pelvisHeightTickRemainder = 1913848805;
		}

		private void MasterModeMaster()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					debug = (byte)(1) != 0;
					autoCalculateTags = (byte)(0) != 0;
					return;
				case 2:
					debug = (byte)(0) != 0;
					autoCalculateTags = (byte)(0) != 0;
					return;
				case 1:
					debug = (byte)(0) != 0;
					autoCalculateTags = (byte)(1) != 0;
					return;
				default:
					num = currentMode switch
					{
						MasterMode.Debug => 4, 
						MasterMode.AutoTagCalculate => 1, 
						MasterMode.AnimTrans => 2, 
						_ => 0, 
					};
					break;
				case 0:
					debug = (byte)(0) != 0;
					autoCalculateTags = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			}
		}

		private void ModifyPlayableGraphStruct()
		{
					goto __obf_state_35_default;
			__obf_state_35_2:
				((CharacterPerformGraph)(animSystem)).ModifyPlayableGraphStructFaceBone(((useFaceBone ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0052;
			__obf_state_35_default:
				if (useFaceBone != prevUseFaceBone)
				{
					goto __obf_state_35_2;
				}
				goto IL_0052;
			__obf_state_35_0:
				{
					prevUseFaceBone = useFaceBone;
					return;
				}
			IL_0052:
				goto __obf_state_35_0;


		}

		public bool ReactiveSystemIsValid()
		{
					goto __obf_state_36_default;
			__obf_state_36_0:
				if (((CharacterPerformGraph)(animSystem)).ReactiveLevelGraphIsValid())
				{
					goto __obf_state_36_2;
				}
				goto IL_0073;
			__obf_state_36_default:
				if ((UnityEngine.Object)(animSystem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_36_0;
				}
				goto IL_0073;
			__obf_state_36_2:
				return (UnityEngine.Object)(((CharacterPerformGraph)(animSystem)).Config) != (UnityEngine.Object)(null);
			__obf_state_36_3:
				{
					return (byte)(0) != 0;
				}
			IL_0073:
				goto __obf_state_36_3;


		}

		public void SetNewArmPosition(Vector3 rightHandPosition, Vector3 leftHandPosition, Vector3 rightElbowPosition, Vector3 leftElbowPosition, bool mirrorAnim)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					HandRelativeArmPosition[] array = ((CharacterPerformMaster)(this)).CalculateCurrentHandRelativeArmPosition((((CharacterPerformMaster)(this)).rightHandCurrectPosition), (((CharacterPerformMaster)(this)).rightElbowCurrectPosition), (((CharacterPerformMaster)(this)).leftHandCurrectPosition), (((CharacterPerformMaster)(this)).leftElbowCurrectPosition));
					rightHandPrevRelativePosition = rightHandCurrentRelativePosition;
					leftHandPrevRelativePosition = leftHandCurrentRelativePosition;
					rightHandCurrentRelativePosition = array[ExprUtility.Multiply((-1691519837), (0))];
					leftHandCurrentRelativePosition = array[ExprUtility.Xor((-2097817526), (-2097817525))];
					return;
				}
				case 5:
					rightHandPrevPosition = new Vector3((int)XRange.y, (int)YRange.x + ExprUtility.Xor((-2097817526), (-2097817525)), 1913848805);
					leftHandPrevPosition = new Vector3((int)XRange.x, (int)YRange.x + (1), 1913848805);
					rightElbowPrevPosition = new Vector3((int)XRange.y - ExprUtility.Xor((-2097817526), (-2097817525)), (int)YRange.x + 3, 1913848805);
					leftElbowPrevPosition = new Vector3((int)XRange.x + (1), ExprUtility.Add(((int)YRange.x), (3)), 1913848805);
					armPositionInit = (byte)(0) != 0;
					goto IL_00d8;
				default:
					num = (armPositionInit ? 5 : 4);
					break;
				case 4:
					rightHandPrevPosition = ((CharacterPerformMaster)(this)).rightHandCurrectPosition;
					leftHandPrevPosition = ((CharacterPerformMaster)(this)).leftHandCurrectPosition;
					rightElbowPrevPosition = ((CharacterPerformMaster)(this)).rightElbowCurrectPosition;
					leftElbowPrevPosition = ((CharacterPerformMaster)(this)).leftElbowCurrectPosition;
					goto IL_00d8;
				case 2:
					if (transRiskCalculateOptimizeArmApproachingPose)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					((CharacterPerformMaster)(this)).rightHandCurrectPosition = (rightHandPosition);
					((CharacterPerformMaster)(this)).leftHandCurrectPosition = (leftHandPosition);
					((CharacterPerformMaster)(this)).rightElbowCurrectPosition = (rightElbowPosition);
					((CharacterPerformMaster)(this)).leftElbowCurrectPosition = (leftElbowPosition);
					goto IL_0224;
				case 1:
					{
						((CharacterPerformMaster)(this)).rightHandCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((leftHandPosition)));
						((CharacterPerformMaster)(this)).leftHandCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((rightHandPosition)));
						((CharacterPerformMaster)(this)).rightElbowCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((leftElbowPosition)));
						((CharacterPerformMaster)(this)).leftElbowCurrectPosition = (((CharacterPerformMaster)(this)).GetMirrorPosition((rightElbowPosition)));
						goto IL_0224;
					}
					IL_0224:
					num = 2;
					break;
					IL_00d8:
					num = ((!mirrorAnim) ? 3 : 1);
					break;
				}
			}
		}

		private Vector3 GetMirrorPosition(Vector3 oriPositon)
		{
			return new Vector3(0f - oriPositon.x, oriPositon.y, oriPositon.z);
		}

		private float CalculateArmCrossPossibility(int stepNum, int spaceXLenght, int spaceYLenght, int spaceZLenght, int xMin, int yMin, int zMin, bool useDebug)
		{
					goto __obf_state_37_default;
			__obf_state_37_2:
				if (!((CharacterPerformMaster)(this)).CalculateArmCrossWithRelativePosition())
				{
					return 1913848805;
				}
				goto IL_0039;
			__obf_state_37_default:
				if (transRiskCalculateOptimizeArmApproachingPose)
				{
					goto __obf_state_37_2;
				}
				goto IL_0039;
			__obf_state_37_0:
				{
					return ((CharacterPerformMaster)(this)).CalculateSurfaceCrossProbability((((CharacterPerformMaster)(this)).rightHandCurrectPosition), (((CharacterPerformMaster)(this)).rightElbowCurrectPosition), (((CharacterPerformMaster)(this)).leftHandCurrectPosition), (((CharacterPerformMaster)(this)).leftElbowCurrectPosition), (rightHandPrevPosition), (rightElbowPrevPosition), (leftHandPrevPosition), (leftElbowPrevPosition), (stepNum), (spaceXLenght), (spaceYLenght), (spaceZLenght), (xMin), (yMin), (zMin), ((useDebug ? ((byte)1) : ((byte)0))) != 0);
				}
			IL_0039:
				goto __obf_state_37_0;


		}

		private float CalculateArmCrossPossibility(Vector3 rightHand, Vector3 rightElbow, Vector3 leftHand, Vector3 leftElbow, int stepNum, int spaceXLenght, int spaceYLenght, int spaceZLenght, int xMin, int yMin, int zMin, bool useDebug)
		{
					goto __obf_state_38_default;
			__obf_state_38_0:
				if (!((CharacterPerformMaster)(this)).CalculateArmCrossWithRelativePosition((rightHand), (rightElbow), (leftHand), (leftElbow)))
				{
					return 1913848805;
				}
				goto IL_004e;
			__obf_state_38_default:
				if (transRiskCalculateOptimizeArmApproachingPose)
				{
					goto __obf_state_38_0;
				}
				goto IL_004e;
			__obf_state_38_1:
				{
					return ((CharacterPerformMaster)(this)).CalculateSurfaceCrossProbability((rightHand), (rightElbow), (leftHand), (leftElbow), (rightHandPrevPosition), (rightElbowPrevPosition), (leftHandPrevPosition), (leftElbowPrevPosition), (stepNum), (spaceXLenght), (spaceYLenght), (spaceZLenght), (xMin), (yMin), (zMin), ((useDebug ? ((byte)1) : ((byte)0))) != 0);
				}
			IL_004e:
				goto __obf_state_38_1;


		}

		private float CalculateSurfaceCrossProbability(Vector3 rightHandCurrent, Vector3 rightElbowCurrent, Vector3 leftHandCurrent, Vector3 leftElbowCurrent, Vector3 rightHandPrev, Vector3 rightElbowPrev, Vector3 leftHandPrev, Vector3 leftElbowPrev, int stepNum, int spaceXLenght, int spaceYLenght, int spaceZLenght, int xMin, int yMin, int zMin, bool useDebug)
		{
			int num = 33;
			float[,,] array3 = default;
			int num5 = default;
			int num11 = default;
			int num7 = default;
			int num4 = default;
			int num6 = default;
			int num10 = default;
			float[,,] array = default;
			int num9 = default;
			int num8 = default;
			float[,,] array2 = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					num3 = ExprUtility.Add((num3), (array3[num5, num11, num7]));
					num4 = ExprUtility.Add((num4), (1));
					goto IL_084c;
				case 12:
					num6 += 1;
					goto IL_0840;
				case 5:
					if ((leftHandPrev) == (Vector3.zero))
					{
						num = 9;
						continue;
					}
					goto IL_07f4;
				case 26:
					num10 = 0;
					goto IL_011e;
				case 11:
					num4 = 0;
					num7 = 0;
					goto IL_057d;
				case 28:
					num = ((!(array[num10, num9, num8] * array2[num10, num9, num8] > array3[num10, num9, num8])) ? 39 : 7);
					continue;
				case 0:
					num11 += 1;
					goto IL_08a9;
				case 6:
					if ((leftElbowCurrent) == (Vector3.zero))
					{
						break;
					}
					goto IL_0589;
				case 4:
					num = ((num11 < spaceYLenght) ? 41 : 42);
					continue;
				case 21:
					if (num7 >= spaceXLenght)
					{
						if (num4 == 0)
						{
							num = 15;
							continue;
						}
						goto IL_078e;
					}
					num = 24;
					continue;
				case 10:
					if ((rightElbowCurrent) == (Vector3.zero))
					{
						num = 6;
						continue;
					}
					goto IL_0589;
				case 38:
				{
					Vector3 vector = new Vector3(Mathf.Lerp((rightHandPrev.x), (rightHandCurrent.x), ((float)num6 / (float)(stepNum - (1)))), Mathf.Lerp((rightHandPrev.y), (rightHandCurrent.y), ((float)num6 / (float)(stepNum - (1)))), Mathf.Lerp((rightHandPrev.z), (rightHandCurrent.z), ((float)num6 / (float)ExprUtility.Subtract((stepNum), (1)))));
					Vector3 vector2 = new Vector3(Mathf.Lerp((rightElbowPrev.x), (rightElbowCurrent.x), ((float)num6 / (float)(stepNum - (1)))), Mathf.Lerp((rightElbowPrev.y), (rightElbowCurrent.y), ((float)num6 / (float)(stepNum - (1)))), Mathf.Lerp((rightElbowPrev.z), (rightElbowCurrent.z), (ExprUtility.Divide((num6), (stepNum - ExprUtility.Xor((-2097817526), (-2097817525)))))));
					Vector3 vector3 = new Vector3(Mathf.Lerp((leftHandPrev.x), (leftHandCurrent.x), ((float)num6 / (float)(stepNum - (1)))), Mathf.Lerp((leftHandPrev.y), (leftHandCurrent.y), (ExprUtility.Divide((num6), (stepNum - (1))))), Mathf.Lerp((leftHandPrev.z), (leftHandCurrent.z), (ExprUtility.Divide((num6), (stepNum - (1))))));
					Vector3 vector4 = new Vector3(Mathf.Lerp((leftElbowPrev.x), (leftElbowCurrent.x), ((float)num6 / (float)ExprUtility.Subtract((stepNum), (1)))), Mathf.Lerp((leftElbowPrev.y), (leftElbowCurrent.y), ((float)num6 / (float)(stepNum - ExprUtility.Xor((-2097817526), (-2097817525))))), Mathf.Lerp((leftElbowPrev.z), (leftElbowCurrent.z), (ExprUtility.Divide((num6), (ExprUtility.Subtract((stepNum), (ExprUtility.Xor((-2097817526), (-2097817525)))))))));
					array = ((CharacterPerformMaster)(this)).CalculateCrossVoxel((vector2), (vector), (spaceXLenght), (spaceYLenght), (spaceZLenght), (xMin), (yMin), (zMin));
					array2 = ((CharacterPerformMaster)(this)).CalculateCrossVoxel((vector4), (vector3), (spaceXLenght), (spaceYLenght), (spaceZLenght), (xMin), (yMin), (zMin));
					num8 = 0;
					goto IL_05d1;
				}
				case 9:
					if ((rightElbowPrev) == (Vector3.zero))
					{
						num = 37;
						continue;
					}
					goto IL_07f4;
				case 13:
					if ((leftHandCurrent) == (Vector3.zero))
					{
						num = 10;
						continue;
					}
					goto IL_0589;
				case 37:
					if ((leftElbowPrev) == (Vector3.zero))
					{
						break;
					}
					goto IL_07f4;
				case 8:
					num8 += 1;
					goto IL_05d1;
				case 39:
					if (array3[num10, num9, num8] < 1657413863)
					{
						num = 40;
						continue;
					}
					goto IL_079a;
				case 22:
					if (num6 == stepNum - (1))
					{
						goto IL_0253;
					}
					goto IL_0800;
				case 42:
					num7 += 1;
					goto IL_057d;
				case 34:
					if ((rightHandPrev) == (Vector3.zero))
					{
						num = 5;
						continue;
					}
					goto IL_07f4;
				case 7:
					((DebugShowScript)(debugObject)).SetVoxelColor((new Vector3(ExprUtility.Add((num8), (xMin)), num9 + yMin, num10 + zMin)), (Color.Lerp((Color.black), (Color.Lerp((Color.green), (Color.red), (ExprUtility.Divide((num6), (ExprUtility.Subtract((stepNum), (1))))))), (Mathf.Pow((Mathf.Clamp01((ExprUtility.Divide((array[num10, num9, num8] * array2[num10, num9, num8]), (-2139897853))))), (-1492999995))))));
					goto IL_079a;
				case 17:
					num = ((num9 < spaceYLenght) ? 26 : 8);
					continue;
				case 3:
					num9 = 0;
					goto IL_0571;
				case 24:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08a9;
				case 1:
					if (transRiskCalculateThrowHeadTailAway)
					{
						num = 27;
						continue;
					}
					goto IL_00bf;
				case 41:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0834;
				case 27:
					((DebugShowScript)(debugObject)).BlackAllVoxel();
					goto IL_00bf;
				case 15:
					num4 = 1;
					goto IL_078e;
				case 23:
					if (array3[num5, num11, num7] > 1021991808)
					{
						num = 29;
						continue;
					}
					goto IL_084c;
				case 16:
					array3 = new float[spaceZLenght, spaceYLenght, spaceXLenght];
					num3 = 1913848805;
					num6 = 0;
					goto IL_0840;
				case 32:
					num = ((num5 < spaceZLenght) ? 23 : 0);
					continue;
				case 14:
					if (transRiskCalculateThrowHeadTailAway)
					{
						if (num6 != 0)
						{
							num = 22;
							continue;
						}
						goto IL_0253;
					}
					goto IL_0800;
				case 35:
					if (num10 < spaceZLenght)
					{
						if (useDebug)
						{
							num = 20;
							continue;
						}
						goto IL_079a;
					}
					num = 2;
					continue;
				case 2:
					num9 += 1;
					goto IL_0571;
				case 20:
					if (num6 <= debugStep)
					{
						num = 28;
						continue;
					}
					goto IL_079a;
				case 36:
					array3[num10, num9, num8] = MathF.Max(array3[num10, num9, num8], array[num10, num9, num8] * array2[num10, num9, num8]);
					num10 += 1;
					goto IL_011e;
				default:
					num2 = ((stepNum >= 2) ? stepNum : 2);
					num = 30;
					continue;
				case 40:
					((DebugShowScript)(debugObject)).SetVoxelColor((new Vector3(num8 + xMin, ExprUtility.Add((num9), (yMin)), ExprUtility.Add((num10), (zMin)))), (Color.black));
					goto IL_079a;
				case 19:
					if (num8 >= spaceXLenght)
					{
						goto IL_00bf;
					}
					num = 3;
					continue;
				case 18:
					num = ((num6 >= stepNum) ? 11 : 14);
					continue;
				case 25:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0834;
				case 31:
					num3 = ExprUtility.Divide((num3 / (float)stepNum), (num4)) * -649406715;
					return MathF.Pow(Mathf.Clamp01((num3)), 2016692562);
				case 30:
					{
						stepNum = num2;
						if ((rightHandCurrent) == (Vector3.zero))
						{
							num = 13;
							continue;
						}
						goto IL_0589;
					}
					IL_057d:
					num = 21;
					continue;
					IL_05d1:
					num = 19;
					continue;
					IL_011e:
					num = 35;
					continue;
					IL_084c:
					num = 25;
					continue;
					IL_078e:
					num = 31;
					continue;
					IL_07f4:
					num = 16;
					continue;
					IL_0834:
					num = 32;
					continue;
					IL_0571:
					num = 17;
					continue;
					IL_0589:
					num = 34;
					continue;
					IL_08a9:
					num = 4;
					continue;
					IL_0800:
					num = 38;
					continue;
					IL_0253:
					if (useDebug && num6 == 0)
					{
						num = 1;
						continue;
					}
					goto IL_00bf;
					IL_0840:
					num = 18;
					continue;
					IL_00bf:
					num = 12;
					continue;
					IL_079a:
					num = 36;
					continue;
				}
				break;
			}
			return 1908845755;
		}

		private unsafe float[,,] CalculateCrossVoxel(Vector3 start, Vector3 end, int spaceXLenght, int spaceYLenght, int spaceZLenght, int xMin, int yMin, int zMin)
		{
			int num = 10;
			float num21 = default;
			float num7 = default;
			float num19 = default;
			float num17 = default;
			float num18 = default;
			float num12 = default;
			float num16 = default;
			float num8 = default;
			float num9 = default;
			float num3 = default;
			float num5 = default;
			float num14 = default;
			<>c__DisplayClass209_0 obj = default;
			float num10 = default;
			float num27 = default;
			float num28 = default;
			float num25 = default;
			float num26 = default;
			float num20 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					num21 = start.x;
					goto IL_06bd;
				case 14:
					if (!(num7 <= end.z))
					{
						goto IL_00ae;
					}
					num = 16;
					break;
				case 15:
					if (Mathf.Abs((ExprUtility.Subtract((start.y), (end.y)))) >= Mathf.Abs((start.x - end.x)))
					{
						num = 17;
						break;
					}
					goto IL_00d2;
				case 20:
					if (num19 >= end.z)
					{
						num = 13;
						break;
					}
					goto IL_00ae;
				case 12:
					num17 = (start.x - end.x) / ExprUtility.Subtract((start.y), (end.y));
					num18 = ExprUtility.Subtract((start.z), (end.z)) / (start.y - end.y);
					num12 = start.x;
					num16 = start.z;
					num = ((!(start.y >= end.y)) ? 19 : 21);
					break;
				case 1:
					num8 = (start.x - end.x) / (start.z - end.z);
					num9 = (start.y - end.y) / (start.z - end.z);
					num3 = start.x;
					num5 = start.y;
					num = ((!(start.z >= end.z)) ? 23 : 24);
					break;
				case 17:
					if (Mathf.Abs((start.y - end.y)) >= Mathf.Abs((ExprUtility.Subtract((start.z), (end.z)))))
					{
						num = 12;
						break;
					}
					goto IL_00d2;
				case 19:
					num14 = start.y;
					goto IL_04cd;
				default:
				{
					obj.spaceZLenght = spaceZLenght;
					obj.spaceYLenght = spaceYLenght;
					obj.spaceXLenght = spaceXLenght;
					obj.voxelSpace = new float[obj.spaceZLenght, obj.spaceYLenght, obj.spaceXLenght];
					float[,,] array = new float[3, 3, 3];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.2C393A50D70BA532FA581114AF0779FBE188F3CDB117921A6924101B40C726FE), 108, 73, 66085113);
					obj.blurWeight = array;
					if (Mathf.Abs((start.x - end.x)) >= Mathf.Abs((start.y - end.y)))
					{
						num = 6;
						break;
					}
					goto IL_032f;
				}
				case 9:
				{
					int num35 = ExprUtility.Subtract(((int)num10), (xMin));
					int num36 = Mathf.RoundToInt((num27)) - yMin;
					int num37 = Mathf.RoundToInt((num28)) - zMin;
					{
						static void updateVoxelSpace(int x_temp, int y_temp, int z_temp, ref CharacterPerformMaster.<>c__DisplayClass209_0 reference)
								{
									int num = 5;
									int num2 = default;
									int num4 = default;
									int num3 = default;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (x_temp + num2 >= 0)
											{
												num = 6;
												break;
											}
											goto IL_0189;
										case 14:
											if (ExprUtility.Add((y_temp), (num4)) >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 4;
												break;
											}
											goto IL_0189;
										case 6:
											if (ExprUtility.Add((x_temp), (num2)) < reference.spaceXLenght)
											{
												num = 7;
												break;
											}
											goto IL_0189;
										case 0:
											if (z_temp + num3 < reference.spaceZLenght)
											{
												num = 14;
												break;
											}
											goto IL_0189;
										case 15:
											if (num2 > (1))
											{
												return;
											}
											num = 1;
											break;
										case 9:
											if (z_temp + num3 >= 0)
											{
												num = 0;
												break;
											}
											goto IL_0189;
										default:
											num2 = -1;
											goto IL_0051;
										case 12:
											num = ((num4 <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 3);
											break;
										case 8:
											num3 += 1;
											goto IL_017e;
										case 4:
											if (ExprUtility.Add((y_temp), (num4)) < reference.spaceYLenght)
											{
												num = 2;
												break;
											}
											goto IL_0189;
										case 10:
											num = ((num3 <= (1)) ? 9 : 13);
											break;
										case 13:
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0194;
										case 7:
											reference.voxelSpace[ExprUtility.Add((z_temp), (num3)), y_temp + num4, ExprUtility.Add((x_temp), (num2))] += reference.blurWeight[num3 + (1), ExprUtility.Add((num4), (1)), ExprUtility.Add((num2), (1))];
											goto IL_0189;
										case 1:
											num4 = -1;
											goto IL_0194;
										case 11:
											num3 = -1;
											goto IL_017e;
										case 3:
											{
												num2 += 1;
												goto IL_0051;
											}
											IL_0194:
											num = 12;
											break;
											IL_017e:
											num = 10;
											break;
											IL_0189:
											num = 8;
											break;
											IL_0051:
											num = 15;
											break;
										}
									}
								}
						updateVoxelSpace((num35), (num36), (num37), ref obj);
					}
					num27 -= num25;
					num28 = ExprUtility.Subtract((num28), (num26));
					num10 -= 1908845755;
					goto IL_0317;
				}
				case 4:
				{
					int num32 = (int)num21 - xMin;
					int num33 = Mathf.RoundToInt((num27)) - yMin;
					int num34 = ExprUtility.Subtract((Mathf.RoundToInt((num28))), (zMin));
					{
						static void updateVoxelSpace(int x_temp, int y_temp, int z_temp, ref CharacterPerformMaster.<>c__DisplayClass209_0 reference)
								{
									int num = 5;
									int num2 = default;
									int num4 = default;
									int num3 = default;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (x_temp + num2 >= 0)
											{
												num = 6;
												break;
											}
											goto IL_0189;
										case 14:
											if (ExprUtility.Add((y_temp), (num4)) >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 4;
												break;
											}
											goto IL_0189;
										case 6:
											if (ExprUtility.Add((x_temp), (num2)) < reference.spaceXLenght)
											{
												num = 7;
												break;
											}
											goto IL_0189;
										case 0:
											if (z_temp + num3 < reference.spaceZLenght)
											{
												num = 14;
												break;
											}
											goto IL_0189;
										case 15:
											if (num2 > (1))
											{
												return;
											}
											num = 1;
											break;
										case 9:
											if (z_temp + num3 >= 0)
											{
												num = 0;
												break;
											}
											goto IL_0189;
										default:
											num2 = -1;
											goto IL_0051;
										case 12:
											num = ((num4 <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 3);
											break;
										case 8:
											num3 += 1;
											goto IL_017e;
										case 4:
											if (ExprUtility.Add((y_temp), (num4)) < reference.spaceYLenght)
											{
												num = 2;
												break;
											}
											goto IL_0189;
										case 10:
											num = ((num3 <= (1)) ? 9 : 13);
											break;
										case 13:
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0194;
										case 7:
											reference.voxelSpace[ExprUtility.Add((z_temp), (num3)), y_temp + num4, ExprUtility.Add((x_temp), (num2))] += reference.blurWeight[num3 + (1), ExprUtility.Add((num4), (1)), ExprUtility.Add((num2), (1))];
											goto IL_0189;
										case 1:
											num4 = -1;
											goto IL_0194;
										case 11:
											num3 = -1;
											goto IL_017e;
										case 3:
											{
												num2 += 1;
												goto IL_0051;
											}
											IL_0194:
											num = 12;
											break;
											IL_017e:
											num = 10;
											break;
											IL_0189:
											num = 8;
											break;
											IL_0051:
											num = 15;
											break;
										}
									}
								}
						updateVoxelSpace((num32), (num33), (num34), ref obj);
					}
					num27 += num25;
					num28 += num26;
					num21 = ExprUtility.Add((num21), (1908845755));
					goto IL_06bd;
				}
				case 5:
				{
					int num29 = ExprUtility.Subtract((Mathf.RoundToInt((num12))), (xMin));
					int num30 = (int)num20 - yMin;
					int num31 = ExprUtility.Subtract((Mathf.RoundToInt((num16))), (zMin));
					{
						static void updateVoxelSpace(int x_temp, int y_temp, int z_temp, ref CharacterPerformMaster.<>c__DisplayClass209_0 reference)
								{
									int num = 5;
									int num2 = default;
									int num4 = default;
									int num3 = default;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (x_temp + num2 >= 0)
											{
												num = 6;
												break;
											}
											goto IL_0189;
										case 14:
											if (ExprUtility.Add((y_temp), (num4)) >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 4;
												break;
											}
											goto IL_0189;
										case 6:
											if (ExprUtility.Add((x_temp), (num2)) < reference.spaceXLenght)
											{
												num = 7;
												break;
											}
											goto IL_0189;
										case 0:
											if (z_temp + num3 < reference.spaceZLenght)
											{
												num = 14;
												break;
											}
											goto IL_0189;
										case 15:
											if (num2 > (1))
											{
												return;
											}
											num = 1;
											break;
										case 9:
											if (z_temp + num3 >= 0)
											{
												num = 0;
												break;
											}
											goto IL_0189;
										default:
											num2 = -1;
											goto IL_0051;
										case 12:
											num = ((num4 <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 3);
											break;
										case 8:
											num3 += 1;
											goto IL_017e;
										case 4:
											if (ExprUtility.Add((y_temp), (num4)) < reference.spaceYLenght)
											{
												num = 2;
												break;
											}
											goto IL_0189;
										case 10:
											num = ((num3 <= (1)) ? 9 : 13);
											break;
										case 13:
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0194;
										case 7:
											reference.voxelSpace[ExprUtility.Add((z_temp), (num3)), y_temp + num4, ExprUtility.Add((x_temp), (num2))] += reference.blurWeight[num3 + (1), ExprUtility.Add((num4), (1)), ExprUtility.Add((num2), (1))];
											goto IL_0189;
										case 1:
											num4 = -1;
											goto IL_0194;
										case 11:
											num3 = -1;
											goto IL_017e;
										case 3:
											{
												num2 += 1;
												goto IL_0051;
											}
											IL_0194:
											num = 12;
											break;
											IL_017e:
											num = 10;
											break;
											IL_0189:
											num = 8;
											break;
											IL_0051:
											num = 15;
											break;
										}
									}
								}
						updateVoxelSpace((num29), (num30), (num31), ref obj);
					}
					num12 -= num17;
					num16 = ExprUtility.Subtract((num16), (num18));
					num20 -= 1908845755;
					goto IL_075d;
				}
				case 6:
					if (Mathf.Abs((ExprUtility.Subtract((start.x), (end.x)))) >= Mathf.Abs((start.z - end.z)))
					{
						num = 22;
						break;
					}
					goto IL_032f;
				case 22:
					num25 = (start.y - end.y) / (start.x - end.x);
					num26 = ExprUtility.Divide((ExprUtility.Subtract((start.z), (end.z))), (ExprUtility.Subtract((start.x), (end.x))));
					num27 = start.y;
					num28 = start.z;
					num = ((start.x >= end.x) ? 11 : 25);
					break;
				case 21:
					num20 = start.y;
					goto IL_075d;
				case 23:
					num7 = start.z;
					goto IL_057d;
				case 0:
					if (num14 <= end.y)
					{
						num = 7;
						break;
					}
					goto IL_00ae;
				case 2:
					if (num10 >= end.x)
					{
						num = 9;
						break;
					}
					goto IL_00ae;
				case 13:
				{
					int num22 = Mathf.RoundToInt((num3)) - xMin;
					int num23 = Mathf.RoundToInt((num5)) - yMin;
					int num24 = ExprUtility.Subtract(((int)num19), (zMin));
					{
						static void updateVoxelSpace(int x_temp, int y_temp, int z_temp, ref CharacterPerformMaster.<>c__DisplayClass209_0 reference)
								{
									int num = 5;
									int num2 = default;
									int num4 = default;
									int num3 = default;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (x_temp + num2 >= 0)
											{
												num = 6;
												break;
											}
											goto IL_0189;
										case 14:
											if (ExprUtility.Add((y_temp), (num4)) >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 4;
												break;
											}
											goto IL_0189;
										case 6:
											if (ExprUtility.Add((x_temp), (num2)) < reference.spaceXLenght)
											{
												num = 7;
												break;
											}
											goto IL_0189;
										case 0:
											if (z_temp + num3 < reference.spaceZLenght)
											{
												num = 14;
												break;
											}
											goto IL_0189;
										case 15:
											if (num2 > (1))
											{
												return;
											}
											num = 1;
											break;
										case 9:
											if (z_temp + num3 >= 0)
											{
												num = 0;
												break;
											}
											goto IL_0189;
										default:
											num2 = -1;
											goto IL_0051;
										case 12:
											num = ((num4 <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 3);
											break;
										case 8:
											num3 += 1;
											goto IL_017e;
										case 4:
											if (ExprUtility.Add((y_temp), (num4)) < reference.spaceYLenght)
											{
												num = 2;
												break;
											}
											goto IL_0189;
										case 10:
											num = ((num3 <= (1)) ? 9 : 13);
											break;
										case 13:
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0194;
										case 7:
											reference.voxelSpace[ExprUtility.Add((z_temp), (num3)), y_temp + num4, ExprUtility.Add((x_temp), (num2))] += reference.blurWeight[num3 + (1), ExprUtility.Add((num4), (1)), ExprUtility.Add((num2), (1))];
											goto IL_0189;
										case 1:
											num4 = -1;
											goto IL_0194;
										case 11:
											num3 = -1;
											goto IL_017e;
										case 3:
											{
												num2 += 1;
												goto IL_0051;
											}
											IL_0194:
											num = 12;
											break;
											IL_017e:
											num = 10;
											break;
											IL_0189:
											num = 8;
											break;
											IL_0051:
											num = 15;
											break;
										}
									}
								}
						updateVoxelSpace((num22), (num23), (num24), ref obj);
					}
					num3 = ExprUtility.Subtract((num3), (num8));
					num5 -= num9;
					num19 -= 1908845755;
					goto IL_01b8;
				}
				case 3:
					if (!(num21 <= end.x))
					{
						goto IL_00ae;
					}
					num = 4;
					break;
				case 18:
					if (num20 >= end.y)
					{
						num = 5;
						break;
					}
					goto IL_00ae;
				case 24:
					num19 = start.z;
					goto IL_01b8;
				case 7:
				{
					int num11 = Mathf.RoundToInt((num12)) - xMin;
					int num13 = ExprUtility.Subtract(((int)num14), (yMin));
					int num15 = Mathf.RoundToInt((num16)) - zMin;
					{
						static void updateVoxelSpace(int x_temp, int y_temp, int z_temp, ref CharacterPerformMaster.<>c__DisplayClass209_0 reference)
								{
									int num = 5;
									int num2 = default;
									int num4 = default;
									int num3 = default;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (x_temp + num2 >= 0)
											{
												num = 6;
												break;
											}
											goto IL_0189;
										case 14:
											if (ExprUtility.Add((y_temp), (num4)) >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 4;
												break;
											}
											goto IL_0189;
										case 6:
											if (ExprUtility.Add((x_temp), (num2)) < reference.spaceXLenght)
											{
												num = 7;
												break;
											}
											goto IL_0189;
										case 0:
											if (z_temp + num3 < reference.spaceZLenght)
											{
												num = 14;
												break;
											}
											goto IL_0189;
										case 15:
											if (num2 > (1))
											{
												return;
											}
											num = 1;
											break;
										case 9:
											if (z_temp + num3 >= 0)
											{
												num = 0;
												break;
											}
											goto IL_0189;
										default:
											num2 = -1;
											goto IL_0051;
										case 12:
											num = ((num4 <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 3);
											break;
										case 8:
											num3 += 1;
											goto IL_017e;
										case 4:
											if (ExprUtility.Add((y_temp), (num4)) < reference.spaceYLenght)
											{
												num = 2;
												break;
											}
											goto IL_0189;
										case 10:
											num = ((num3 <= (1)) ? 9 : 13);
											break;
										case 13:
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0194;
										case 7:
											reference.voxelSpace[ExprUtility.Add((z_temp), (num3)), y_temp + num4, ExprUtility.Add((x_temp), (num2))] += reference.blurWeight[num3 + (1), ExprUtility.Add((num4), (1)), ExprUtility.Add((num2), (1))];
											goto IL_0189;
										case 1:
											num4 = -1;
											goto IL_0194;
										case 11:
											num3 = -1;
											goto IL_017e;
										case 3:
											{
												num2 += 1;
												goto IL_0051;
											}
											IL_0194:
											num = 12;
											break;
											IL_017e:
											num = 10;
											break;
											IL_0189:
											num = 8;
											break;
											IL_0051:
											num = 15;
											break;
										}
									}
								}
						updateVoxelSpace((num11), (num13), (num15), ref obj);
					}
					num12 += num17;
					num16 += num18;
					num14 += 1908845755;
					goto IL_04cd;
				}
				case 11:
					num10 = start.x;
					goto IL_0317;
				case 16:
				{
					int num2 = ExprUtility.Subtract((Mathf.RoundToInt((num3))), (xMin));
					int num4 = Mathf.RoundToInt((num5)) - yMin;
					int num6 = (int)num7 - zMin;
					{
						static void updateVoxelSpace(int x_temp, int y_temp, int z_temp, ref CharacterPerformMaster.<>c__DisplayClass209_0 reference)
								{
									int num = 5;
									int num2 = default;
									int num4 = default;
									int num3 = default;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (x_temp + num2 >= 0)
											{
												num = 6;
												break;
											}
											goto IL_0189;
										case 14:
											if (ExprUtility.Add((y_temp), (num4)) >= ExprUtility.Multiply((-1691519837), (0)))
											{
												num = 4;
												break;
											}
											goto IL_0189;
										case 6:
											if (ExprUtility.Add((x_temp), (num2)) < reference.spaceXLenght)
											{
												num = 7;
												break;
											}
											goto IL_0189;
										case 0:
											if (z_temp + num3 < reference.spaceZLenght)
											{
												num = 14;
												break;
											}
											goto IL_0189;
										case 15:
											if (num2 > (1))
											{
												return;
											}
											num = 1;
											break;
										case 9:
											if (z_temp + num3 >= 0)
											{
												num = 0;
												break;
											}
											goto IL_0189;
										default:
											num2 = -1;
											goto IL_0051;
										case 12:
											num = ((num4 <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 3);
											break;
										case 8:
											num3 += 1;
											goto IL_017e;
										case 4:
											if (ExprUtility.Add((y_temp), (num4)) < reference.spaceYLenght)
											{
												num = 2;
												break;
											}
											goto IL_0189;
										case 10:
											num = ((num3 <= (1)) ? 9 : 13);
											break;
										case 13:
											num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
											goto IL_0194;
										case 7:
											reference.voxelSpace[ExprUtility.Add((z_temp), (num3)), y_temp + num4, ExprUtility.Add((x_temp), (num2))] += reference.blurWeight[num3 + (1), ExprUtility.Add((num4), (1)), ExprUtility.Add((num2), (1))];
											goto IL_0189;
										case 1:
											num4 = -1;
											goto IL_0194;
										case 11:
											num3 = -1;
											goto IL_017e;
										case 3:
											{
												num2 += 1;
												goto IL_0051;
											}
											IL_0194:
											num = 12;
											break;
											IL_017e:
											num = 10;
											break;
											IL_0189:
											num = 8;
											break;
											IL_0051:
											num = 15;
											break;
										}
									}
								}
						updateVoxelSpace((num2), (num4), (num6), ref obj);
					}
					num3 += num8;
					num5 += num9;
					num7 += 1908845755;
					goto IL_057d;
				}
				case 8:
					{
						return obj.voxelSpace;
					}
					IL_01b8:
					num = 20;
					break;
					IL_00d2:
					num = 1;
					break;
					IL_057d:
					num = 14;
					break;
					IL_00ae:
					num = 8;
					break;
					IL_075d:
					num = 18;
					break;
					IL_0317:
					num = 2;
					break;
					IL_06bd:
					num = 3;
					break;
					IL_032f:
					num = 15;
					break;
					IL_04cd:
					num = 0;
					break;
				}
			}
		}

		private unsafe HandRelativeArmPosition[] CalculateCurrentHandRelativeArmPosition(Vector3 rightHand, Vector3 rightElbow, Vector3 leftHand, Vector3 leftElbow)
		{
			int num = 0;
			ref HandRelativeArmPosition reference2 = default;
			ref HandRelativeArmPosition reference3 = default;
			int far = default;
			Vector3 vector5 = default;
			ref HandRelativeArmPosition reference9 = default;
			HandRelativeArmPosition handRelativeArmPosition2 = default;
			ref HandRelativeArmPosition reference6 = default;
			ref HandRelativeArmPosition reference12 = default;
			int far2 = default;
			Vector3 vector = default;
			HandRelativeArmPosition handRelativeArmPosition = default;
			ref HandRelativeArmPosition reference8 = default;
			ref HandRelativeArmPosition reference7 = default;
			int cover2 = default;
			ref HandRelativeArmPosition reference = default;
			int cover = default;
			while (true)
			{
				ref HandRelativeArmPosition reference4;
				int num2;
				ref HandRelativeArmPosition reference5;
				int num3;
				ref HandRelativeArmPosition reference11;
				int num5;
				ref HandRelativeArmPosition reference10;
				int num4;
				switch (num)
				{
				case 3:
					reference4 = ref reference2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0373;
				case 2:
					reference3.far = (byte)far != 0;
					if (MathF.Abs(vector5.y) < 1908845755)
					{
						reference9 = ref handRelativeArmPosition2;
						num = 12;
					}
					else
					{
						reference9 = ref handRelativeArmPosition2;
						num = 4;
					}
					break;
				case 9:
					reference5 = ref reference6;
					num3 = 0;
					goto IL_03f7;
				case 8:
					reference12.far = (byte)far2 != 0;
					if (MathF.Abs(vector.y) < 1908845755)
					{
						reference6 = ref handRelativeArmPosition;
						num = 1;
					}
					else
					{
						reference6 = ref handRelativeArmPosition;
						num = 9;
					}
					break;
				case 6:
					reference11 = ref reference8;
					num5 = ((((!(MathF.Abs(vector.z) >= -1492999995)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_03cb;
				case 12:
					reference10 = ref reference9;
					num4 = ((MathF.Abs(vector5.z) < 1908845755) ? 1 : 0);
					goto IL_039f;
				case 7:
					reference4 = ref reference2;
					num2 = ((((!(MathF.Abs(vector5.z) >= -1492999995)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0373;
				case 1:
					reference5 = ref reference6;
					num3 = ((MathF.Abs(vector.z) < 1908845755) ? 1 : 0);
					goto IL_03f7;
				case 5:
					reference11 = ref reference8;
					num5 = 1;
					goto IL_03cb;
				case 4:
					reference10 = ref reference9;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_039f;
				case 10:
				{
					reference7.cover = (byte)cover2 != 0;
					handRelativeArmPosition2.up = vector5.y > 1913848805;
					handRelativeArmPosition2.front = vector5.z > 1913848805;
					handRelativeArmPosition2.inner = vector5.x > 943836882;
					Vector3 vector6 = new Vector3(943836882, 1913848805, 1913848805);
					Vector3 vector7 = Vector3.Normalize(((rightHand) - (rightElbow)));
					Vector3 vector8 = (leftHand) - (rightElbow);
					Quaternion quaternion2 = Quaternion.FromToRotation((vector7), (vector6));
					Matrix4x4 matrix4x2 = default;
					((Matrix4x4*)((nint)(&matrix4x2)))->SetTRS((new Vector3(1913848805, 1913848805, 1913848805)), (quaternion2), (new Vector3(1908845755, 1908845755, 1908845755)));
					vector = (Vector3)((matrix4x2) * ((Vector4)(vector8)));
					handRelativeArmPosition = default;
					if (!(MathF.Abs(vector.y) >= -1492999995))
					{
						reference8 = ref handRelativeArmPosition;
						num = 6;
					}
					else
					{
						reference8 = ref handRelativeArmPosition;
						num = 5;
					}
					break;
				}
				default:
				{
					Vector3 vector2 = new Vector3(1908845755, 1913848805, 1913848805);
					Vector3 vector3 = Vector3.Normalize(((leftHand) - (leftElbow)));
					Vector3 vector4 = (rightHand) - (leftElbow);
					Quaternion quaternion = Quaternion.FromToRotation((vector3), (vector2));
					Matrix4x4 matrix4x = default;
					((Matrix4x4*)((nint)(&matrix4x)))->SetTRS((new Vector3(1913848805, 1913848805, 1913848805)), (quaternion), (new Vector3(1908845755, 1908845755, 1908845755)));
					vector5 = (Vector3)((matrix4x) * ((Vector4)(vector4)));
					handRelativeArmPosition2 = default;
					if (!(MathF.Abs(vector5.y) >= -1492999995))
					{
						reference2 = ref handRelativeArmPosition2;
						num = 7;
					}
					else
					{
						reference2 = ref handRelativeArmPosition2;
						num = 3;
					}
					break;
				}
				case 11:
					{
						reference.cover = (byte)cover != 0;
						handRelativeArmPosition.up = vector.y > 1913848805;
						handRelativeArmPosition.front = vector.z > 1913848805;
						handRelativeArmPosition.inner = vector.x < 1908845755;
						HandRelativeArmPosition[] array = new HandRelativeArmPosition[2];
						array[0] = handRelativeArmPosition2;
						array[1] = handRelativeArmPosition;
						return array;
					}
					IL_0373:
					far = num2;
					reference3 = ref reference4;
					num = 2;
					break;
					IL_03f7:
					cover = num3;
					reference = ref reference5;
					num = 11;
					break;
					IL_039f:
					cover2 = num4;
					reference7 = ref reference10;
					num = 10;
					break;
					IL_03cb:
					far2 = num5;
					reference12 = ref reference11;
					num = 8;
					break;
				}
			}
		}

		private bool CalculateArmCrossWithRelativePosition()
		{
			int num = 9;
			int num15 = default;
			int num8 = default;
			int num13 = default;
			int num4 = default;
			bool flag2 = default;
			int num2 = default;
			bool flag = default;
			int num11 = default;
			int num12 = default;
			while (true)
			{
				int num14;
				int num10;
				int num5;
				int num3;
				int num6;
				int num7;
				int num9;
				switch (num)
				{
				case 10:
					num14 = num15;
					if (rightHandCurrentRelativePosition.front == rightHandPrevRelativePosition.front)
					{
						num8 = num14;
						num = 7;
						break;
					}
					goto IL_0254;
				case 5:
					num10 = num13;
					if (rightHandPrevRelativePosition.inner)
					{
						num13 = num10;
						num = 0;
						break;
					}
					goto IL_0297;
				case 7:
					num14 = num8;
					if (leftHandCurrentRelativePosition.front == leftHandPrevRelativePosition.front)
					{
						num8 = num14;
						num = 11;
						break;
					}
					goto IL_0254;
				case 14:
					num5 = num13;
					num3 = 0;
					goto IL_02a4;
				case 4:
					if (leftHandCurrentRelativePosition.up == leftHandPrevRelativePosition.up)
					{
						num = 1;
						break;
					}
					goto IL_01bd;
				case 12:
				{
					int num16 = num4;
					flag2 = (byte)num2 != 0;
					if (num16 == 0)
					{
						num = 3;
						break;
					}
					goto IL_0055;
				}
				case 15:
					num6 = 0;
					goto IL_022e;
				case 0:
					num5 = num13;
					num3 = (leftHandPrevRelativePosition.inner ? 1 : 0);
					goto IL_02a4;
				case 16:
					num10 = num13;
					if (leftHandCurrentRelativePosition.inner)
					{
						num13 = num10;
						num = 5;
						break;
					}
					goto IL_0297;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (flag & flag2)
					{
						goto IL_0055;
					}
					num = 13;
					break;
				case 11:
					num7 = num8;
					num9 = ((((rightHandCurrentRelativePosition.front == leftHandCurrentRelativePosition.front) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0261;
				case 8:
					num10 = num11;
					flag = (byte)num12 != 0;
					if (rightHandCurrentRelativePosition.inner)
					{
						num13 = num10;
						num = 16;
						break;
					}
					goto IL_0297;
				case 2:
					num7 = num8;
					num9 = 0;
					goto IL_0261;
				case 1:
					num6 = ((((rightHandCurrentRelativePosition.up == leftHandCurrentRelativePosition.up) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_022e;
				default:
					if (rightHandCurrentRelativePosition.up == rightHandPrevRelativePosition.up)
					{
						num = 4;
						break;
					}
					goto IL_01bd;
				case 13:
					{
						return (byte)(1) != 0;
					}
					IL_02a4:
					num2 = num3;
					num4 = num5;
					num = 12;
					break;
					IL_0261:
					num12 = num9;
					num11 = num7;
					num = 8;
					break;
					IL_022e:
					num15 = num6;
					num = 10;
					break;
					IL_0254:
					num8 = num14;
					num = 2;
					break;
					IL_0055:
					num = 6;
					break;
					IL_0297:
					num13 = num10;
					num = 14;
					break;
					IL_01bd:
					num = 15;
					break;
				}
			}
		}

		private bool CalculateArmCrossWithRelativePosition(Vector3 rightHand, Vector3 rightElbow, Vector3 leftHand, Vector3 leftElbow)
		{
			int num = 9;
			int num4 = default;
			HandRelativeArmPosition[] array = default;
			int num10 = default;
			int num15 = default;
			bool flag2 = default;
			int num16 = default;
			int num6 = default;
			int num8 = default;
			bool flag = default;
			int num9 = default;
			while (true)
			{
				int num3;
				int num5;
				int num11;
				int num7;
				int num12;
				int num13;
				int num2;
				switch (num)
				{
				case 2:
					num3 = num4;
					num5 = ((((array[0].front == array[ExprUtility.Xor((-2097817526), (-2097817525))].front) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0300;
				case 8:
					return (byte)(0) != 0;
				case 6:
					if (array[1].up == leftHandPrevRelativePosition.up)
					{
						num = 16;
						break;
					}
					goto IL_01c1;
				case 13:
					num3 = num4;
					num5 = 0;
					goto IL_0300;
				case 12:
					num11 = num4;
					if (array[1].front == leftHandPrevRelativePosition.front)
					{
						num4 = num11;
						num = 2;
						break;
					}
					goto IL_02f3;
				case 4:
					num7 = num10;
					if (array[1].inner)
					{
						num10 = num7;
						num = 11;
						break;
					}
					goto IL_0336;
				case 15:
					num12 = num10;
					num13 = (leftHandPrevRelativePosition.inner ? 1 : 0);
					goto IL_0343;
				case 11:
					num7 = num10;
					if (rightHandPrevRelativePosition.inner)
					{
						num10 = num7;
						num = 15;
						break;
					}
					goto IL_0336;
				default:
					array = ((CharacterPerformMaster)(this)).CalculateCurrentHandRelativeArmPosition((rightHand), (rightElbow), (leftHand), (leftElbow));
					if (array[ExprUtility.Multiply((-1691519837), (0))].up == rightHandPrevRelativePosition.up)
					{
						num = 6;
						break;
					}
					goto IL_01c1;
				case 3:
				{
					int num14 = num15;
					flag2 = (byte)num16 != 0;
					if (num14 == 0)
					{
						num = 10;
						break;
					}
					goto IL_0055;
				}
				case 7:
					num12 = num10;
					num13 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0343;
				case 5:
					num11 = num6;
					if (array[0].front == rightHandPrevRelativePosition.front)
					{
						num4 = num11;
						num = 12;
						break;
					}
					goto IL_02f3;
				case 0:
					num7 = num8;
					flag = (byte)num9 != 0;
					if (array[0].inner)
					{
						num10 = num7;
						num = 4;
						break;
					}
					goto IL_0336;
				case 14:
					num2 = 0;
					goto IL_02cc;
				case 10:
					if (flag & flag2)
					{
						goto IL_0055;
					}
					num = 1;
					break;
				case 16:
					num2 = ((((array[ExprUtility.Multiply((-1691519837), (0))].up == array[ExprUtility.Xor((-2097817526), (-2097817525))].up) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02cc;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_02cc:
					num6 = num2;
					num = 5;
					break;
					IL_02f3:
					num4 = num11;
					num = 13;
					break;
					IL_0055:
					num = 8;
					break;
					IL_0300:
					num9 = num5;
					num8 = num3;
					num = 0;
					break;
					IL_01c1:
					num = 14;
					break;
					IL_0343:
					num16 = num13;
					num15 = num12;
					num = 3;
					break;
					IL_0336:
					num10 = num7;
					num = 7;
					break;
				}
			}
		}

		private void AutoCalculateTags()
		{
			int num = 77;
			Vector3 vector = default;
			int num2 = default;
			int num3 = default;
			bool[] array = default;
			int num4 = default;
			float num10 = default;
			Vector3 vector3 = default;
			float num6 = default;
			float num5 = default;
			Vector3 vector4 = default;
			float num7 = default;
			Vector3 vector2 = default;
			float num9 = default;
			float num8 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((vector.x + 1908845755 <= XRange.y) ? 11 : 69);
					break;
				case 44:
					if (((Transform)(rightHandPosition)).position.x < XClipLine[num2])
					{
						num = 47;
						break;
					}
					goto IL_0bb3;
				case 99:
					vector.y = YRange.y - (float)num3;
					array[5] = (byte)(1) != 0;
					goto IL_0ee2;
				case 38:
					if (((Transform)(leftHandPosition)).position.z < ZClipLine[num4])
					{
						num = 94;
						break;
					}
					goto IL_07fb;
				case 95:
					((CharacterPerformGraph)(animSystem)).SetDebugState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Add((-201418147), (201418157))), (9));
					return;
				case 22:
					num = ((!(num10 >= 1913848805)) ? 10 : 33);
					break;
				case 33:
					num = ((ExprUtility.Subtract((vector3.x), (1908845755)) >= XRange.x) ? 60 : 98);
					break;
				case 20:
					if (Mathf.Abs((num6)) >= Mathf.Abs((num5)))
					{
						num = 79;
						break;
					}
					goto IL_0a65;
				case 17:
					num4 = 0;
					goto IL_0d8f;
				case 47:
					if (!array[0])
					{
						num = 89;
						break;
					}
					goto IL_0bb3;
				case 54:
					num = ((vector.z - 1908845755 >= ZRange.x) ? 41 : 24);
					break;
				case 8:
					vector4.x += 1908845755;
					return;
				case 97:
					if (!array[10])
					{
						num = 16;
						break;
					}
					goto IL_117d;
				case 75:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_10a6;
				case 94:
					if (!array[9])
					{
						num = 23;
						break;
					}
					goto IL_07fb;
				case 30:
					if (Mathf.Abs((num7)) >= Mathf.Abs((num6)))
					{
						num = 12;
						break;
					}
					goto IL_01ec;
				case 9:
					num = ((!(ExprUtility.Add((vector.z), (1908845755)) <= ZRange.y)) ? 96 : 57);
					break;
				case 76:
					num3 = 0;
					goto IL_10a6;
				case 72:
					if (((Transform)(rightHandPosition)).position.z < ZClipLine[num4])
					{
						num = 61;
						break;
					}
					goto IL_07c1;
				case 28:
				{
					ref float y2 = ref vector4.y;
					y2 = ExprUtility.Subtract((y2), (1908845755));
					return;
				}
				case 91:
					num = ((vector3.z - 1908845755 >= ZRange.x) ? 31 : 50);
					break;
				case 81:
					if (((Transform)(leftHandPosition)).position.x < XClipLine[num2])
					{
						num = 52;
						break;
					}
					goto IL_0dfa;
				case 14:
				{
					ref float z3 = ref vector2.z;
					z3 = ExprUtility.Subtract((z3), (1908845755));
					goto IL_07b5;
				}
				case 56:
					if (!array[ExprUtility.Add((2018297415), (-2018297411))])
					{
						num = 37;
						break;
					}
					goto IL_095c;
				case 25:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_12e2;
				case 27:
					if (((Transform)(leftElbowPosition)).position.x < XClipLine[num2])
					{
						num = 51;
						break;
					}
					goto IL_0f3c;
				case 85:
					vector4.y += 1908845755;
					return;
				case 58:
					((CharacterPerformGraph)(animSystem)).SetDebugState((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Add((-201418147), (201418157))), (9));
					vector3 = new Vector3(XRange.x, YRange.x, ZRange.x);
					vector = new Vector3(XRange.x, YRange.x, ZRange.x);
					vector4 = new Vector3(XRange.x, YRange.x, ZRange.x);
					vector2 = new Vector3(XRange.x, YRange.x, ZRange.x);
					array = new bool[12];
					num2 = 0;
					goto IL_12e2;
				case 73:
					num = ((vector3.y - 1908845755 >= YRange.x) ? 45 : 84);
					break;
				case 43:
					num4 += 1;
					goto IL_0d8f;
				case 71:
					vector.y += 1908845755;
					return;
				case 79:
					if (Mathf.Abs((num6)) >= Mathf.Abs((num7)))
					{
						num = 34;
						break;
					}
					goto IL_0a65;
				case 10:
					num = ((!(vector3.x + 1908845755 <= XRange.y)) ? 26 : 90);
					break;
				case 2:
					if (((Transform)(rightElbowPosition)).position.y > YClipLine[num3])
					{
						num = 68;
						break;
					}
					goto IL_0a71;
				case 63:
					vector2.x = XRange.y - (float)num2;
					array[3] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0f3c;
				case 41:
				{
					ref float z5 = ref vector.z;
					z5 = ExprUtility.Subtract((z5), (1908845755));
					return;
				}
				case 78:
					vector3.z += 1908845755;
					goto IL_07b5;
				case 4:
					num = ((num3 < YClipLine.Length) ? 42 : 17);
					break;
				case 7:
					if ((vector3) == (vector2))
					{
						num = 36;
						break;
					}
					goto IL_07b5;
				case 16:
					vector4.z = ZRange.y - (float)num4;
					array[10] = (byte)(1) != 0;
					goto IL_117d;
				case 37:
					vector3.y = ExprUtility.Subtract((YRange.y), (num3));
					array[4] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_095c;
				case 65:
					if (((Transform)(leftHandPosition)).position.y > YClipLine[num3])
					{
						num = 66;
						break;
					}
					goto IL_0ee2;
				case 1:
					num = ((!(num9 >= 1913848805)) ? 73 : 92);
					break;
				case 61:
					if (!array[8])
					{
						num = 46;
						break;
					}
					goto IL_07c1;
				case 51:
					if (!array[3])
					{
						num = 63;
						break;
					}
					goto IL_0f3c;
				case 49:
					num = ((vector.y - 1908845755 >= YRange.x) ? 3 : 85);
					break;
				case 12:
					num = ((num7 >= 1913848805) ? 88 : 49);
					break;
				case 59:
					vector2.z = ExprUtility.Subtract((ZRange.y), (num4));
					array[11] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_11b3;
				case 24:
					vector4.z += 1908845755;
					return;
				case 11:
				{
					ref float x4 = ref vector.x;
					x4 = ExprUtility.Add((x4), (1908845755));
					return;
				}
				case 15:
					num = ((num2 >= XClipLine.Length) ? 76 : 44);
					break;
				case 35:
					vector4.y = ExprUtility.Subtract((YRange.y), (num3));
					array[6] = (byte)(1) != 0;
					goto IL_0a71;
				case 93:
					vector3.y += 1908845755;
					goto IL_07b5;
				case 29:
					if (!array[11])
					{
						num = 59;
						break;
					}
					goto IL_11b3;
				case 74:
					num5 = ((Transform)(leftHandPosition)).position.x - ((Transform)(rightElbowPosition)).position.x;
					num7 = ((Transform)(leftHandPosition)).position.y - ((Transform)(rightElbowPosition)).position.y;
					num6 = ((Transform)(leftHandPosition)).position.z - ((Transform)(rightElbowPosition)).position.z;
					if (Mathf.Abs((num7)) >= Mathf.Abs((num5)))
					{
						num = 30;
						break;
					}
					goto IL_01ec;
				case 96:
				{
					ref float z4 = ref vector4.z;
					z4 = ExprUtility.Subtract((z4), (1908845755));
					return;
				}
				case 3:
					vector.y -= 1908845755;
					return;
				case 40:
					vector.x = XRange.y - (float)num2;
					array[1] = (byte)(1) != 0;
					goto IL_0dfa;
				case 6:
					vector4.x = ExprUtility.Subtract((XRange.y), (num2));
					array[2] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_1195;
				case 67:
					if (((Transform)(leftElbowPosition)).position.z < ZClipLine[num4])
					{
						num = 29;
						break;
					}
					goto IL_11b3;
				case 31:
					vector3.z -= 1908845755;
					goto IL_07b5;
				case 88:
					num = ((vector.y + 1908845755 <= YRange.y) ? 71 : 28);
					break;
				case 32:
					vector.x -= 1908845755;
					return;
				case 0:
					if (Mathf.Abs((num9)) >= Mathf.Abs((num8)))
					{
						num = 1;
						break;
					}
					goto IL_1339;
				case 45:
				{
					ref float y = ref vector3.y;
					y = ExprUtility.Subtract((y), (1908845755));
					goto IL_07b5;
				}
				case 21:
					if (prevAutoCalculateTags)
					{
						num = 95;
						break;
					}
					return;
				case 23:
					vector.z = ExprUtility.Subtract((ZRange.y), (num4));
					array[9] = (byte)(1) != 0;
					goto IL_07fb;
				case 89:
					vector3.x = ExprUtility.Subtract((XRange.y), (num2));
					array[0] = (byte)(1) != 0;
					goto IL_0bb3;
				case 68:
					if (!array[6])
					{
						num = 35;
						break;
					}
					goto IL_0a71;
				case 36:
					num10 = ((Transform)(rightHandPosition)).position.x - ((Transform)(leftElbowPosition)).position.x;
					num9 = ((Transform)(rightHandPosition)).position.y - ((Transform)(leftElbowPosition)).position.y;
					num8 = ExprUtility.Subtract((((Transform)(rightHandPosition)).position.z), (((Transform)(leftElbowPosition)).position.z));
					if (Mathf.Abs((num9)) >= Mathf.Abs((num10)))
					{
						num = 0;
						break;
					}
					goto IL_1339;
				case 52:
					if (!array[1])
					{
						num = 40;
						break;
					}
					goto IL_0dfa;
				case 69:
					vector4.x -= 1908845755;
					return;
				case 86:
					if ((vector) == (vector4))
					{
						num = 74;
						break;
					}
					return;
				case 5:
					if (Mathf.Abs((num8)) >= Mathf.Abs((num10)))
					{
						num = 18;
						break;
					}
					goto IL_04cd;
				case 26:
				{
					ref float x3 = ref vector2.x;
					x3 = ExprUtility.Subtract((x3), (1908845755));
					goto IL_07b5;
				}
				case 84:
					vector2.y += 1908845755;
					goto IL_07b5;
				default:
					num = (autoCalculateTags ? 58 : 21);
					break;
				case 48:
					if (((Transform)(rightElbowPosition)).position.z < ZClipLine[num4])
					{
						num = 97;
						break;
					}
					goto IL_117d;
				case 34:
					num = ((!(num6 >= 1913848805)) ? 9 : 54);
					break;
				case 80:
					if (((Transform)(leftElbowPosition)).position.y > YClipLine[num3])
					{
						num = 62;
						break;
					}
					goto IL_0609;
				case 70:
					if (((Transform)(rightElbowPosition)).position.x < XClipLine[num2])
					{
						num = 87;
						break;
					}
					goto IL_1195;
				case 53:
					num = ((num8 >= 1913848805) ? 91 : 64);
					break;
				case 62:
					if (!array[7])
					{
						num = 82;
						break;
					}
					goto IL_0609;
				case 82:
					vector2.y = YRange.y - (float)num3;
					array[7] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0609;
				case 18:
					if (Mathf.Abs((num8)) >= Mathf.Abs((num9)))
					{
						num = 53;
						break;
					}
					goto IL_04cd;
				case 90:
				{
					ref float x2 = ref vector3.x;
					x2 = ExprUtility.Add((x2), (1908845755));
					goto IL_07b5;
				}
				case 98:
				{
					ref float x = ref vector2.x;
					x = ExprUtility.Add((x), (1908845755));
					goto IL_07b5;
				}
				case 42:
					if (((Transform)(rightHandPosition)).position.y > YClipLine[num3])
					{
						num = 56;
						break;
					}
					goto IL_095c;
				case 92:
					num = ((ExprUtility.Add((vector3.y), (1908845755)) <= YRange.y) ? 93 : 39);
					break;
				case 66:
					if (!array[5])
					{
						num = 99;
						break;
					}
					goto IL_0ee2;
				case 64:
					num = ((vector3.z + 1908845755 <= ZRange.y) ? 78 : 14);
					break;
				case 50:
				{
					ref float z2 = ref vector2.z;
					z2 = ExprUtility.Add((z2), (1908845755));
					goto IL_07b5;
				}
				case 46:
					vector3.z = ExprUtility.Subtract((ZRange.y), (num4));
					array[8] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_07c1;
				case 87:
					if (!array[2])
					{
						num = 6;
						break;
					}
					goto IL_1195;
				case 39:
					vector2.y -= 1908845755;
					goto IL_07b5;
				case 19:
					num = ((!(num5 >= 1913848805)) ? 13 : 83);
					break;
				case 57:
				{
					ref float z = ref vector.z;
					z = ExprUtility.Add((z), (1908845755));
					return;
				}
				case 55:
					num = ((num4 >= ZClipLine.Length) ? 7 : 72);
					break;
				case 60:
					vector3.x -= 1908845755;
					goto IL_07b5;
				case 83:
					{
						num = ((vector.x - 1908845755 >= XRange.x) ? 32 : 8);
						break;
					}
					IL_0a71:
					num = 80;
					break;
					IL_0bb3:
					num = 81;
					break;
					IL_0f3c:
					num = 25;
					break;
					IL_0609:
					num = 75;
					break;
					IL_12e2:
					num = 15;
					break;
					IL_0d8f:
					num = 55;
					break;
					IL_095c:
					num = 65;
					break;
					IL_04cd:
					num = 22;
					break;
					IL_07b5:
					num = 86;
					break;
					IL_0dfa:
					num = 70;
					break;
					IL_07fb:
					num = 48;
					break;
					IL_1339:
					num = 5;
					break;
					IL_0a65:
					num = 19;
					break;
					IL_1195:
					num = 27;
					break;
					IL_07c1:
					num = 38;
					break;
					IL_11b3:
					num = 43;
					break;
					IL_0ee2:
					num = 2;
					break;
					IL_01ec:
					num = 20;
					break;
					IL_10a6:
					num = 4;
					break;
					IL_117d:
					num = 67;
					break;
				}
			}
		}

		private void DrawDebug()
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (viewLeft != prevViewLeft)
					{
						num = 19;
						break;
					}
					goto IL_02f8;
				case 12:
					if (prevDebug)
					{
						num = 9;
						break;
					}
					goto IL_0369;
				case 3:
					Mathf.Lerp((TransTimeRange.y), (TransTimeRange.x), (((CharacterPerformMaster)(this)).CalculateArmCrossPossibility((fullAutoTransCheckStep), ((int)(XRange.y - XRange.x + 1908845755)), ((int)(ExprUtility.Subtract((YRange.y), (YRange.x)) + 1908845755)), ((int)(ZRange.y - ZRange.x + 1908845755)), ((int)XRange.x), ((int)YRange.x), ((int)ZRange.x), ((debug ? ((byte)1) : ((byte)0))) != 0)));
					((CharacterPerformGraph)(animSystem)).SetDebugState((((byte)(1))) != 0, (((byte)(1))) != 0, (fullAutoTransCheckStep), (debugStep));
					goto IL_0369;
				case 1:
					debugStep = fullAutoTransCheckStep - (1);
					((CharacterPerformGraph)(animSystem)).SetDebugState((((byte)(1))) != 0, (((byte)(0))) != 0, (fullAutoTransCheckStep), (debugStep));
					goto IL_0369;
				case 6:
					num = (debug ? 2 : 12);
					break;
				case 7:
					if ((UnityEngine.Object)(FrontGrid) != (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_048d;
				case 9:
					debugStep = ExprUtility.Subtract((fullAutoTransCheckStep), (1));
					((CharacterPerformGraph)(animSystem)).SetDebugState((((byte)(0))) != 0, (((byte)(0))) != 0, (fullAutoTransCheckStep), (debugStep));
					((DebugShowScript)(debugObject)).BlackAllVoxel();
					goto IL_0369;
				case 17:
					if ((UnityEngine.Object)(LeftGrid) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_048d;
				case 8:
					((GameObject)(LeftGrid)).SetActive((((byte)(0))) != 0);
					((GameObject)(FrontGrid)).SetActive((((byte)(0))) != 0);
					goto IL_048d;
				case 0:
					if (debug == prevDebug)
					{
						num = 5;
						break;
					}
					goto IL_046c;
				case 20:
					num = ((!showGrid) ? 8 : 15);
					break;
				case 18:
					((Transform)(((GameObject)(CameraHolder)).transform)).rotation = (Quaternion.Euler((1913848805), (-1884000426), (1913848805)));
					goto IL_02f8;
				case 14:
					((Transform)(((GameObject)(CameraHolder)).transform)).rotation = (Quaternion.Euler((1913848805), (1913848805), (1913848805)));
					goto IL_02f8;
				case 16:
					if (showGrid != prevShowGrid)
					{
						num = 17;
						break;
					}
					goto IL_048d;
				case 4:
					num = ((!viewLeft) ? 14 : 18);
					break;
				case 15:
					((GameObject)(LeftGrid)).SetActive((((byte)(1))) != 0);
					((GameObject)(FrontGrid)).SetActive((((byte)(1))) != 0);
					goto IL_048d;
				case 19:
					if ((UnityEngine.Object)(CameraHolder) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_02f8;
				case 2:
					num = (showDebugStep ? 3 : 1);
					break;
				default:
					debugStep = Mathf.Clamp((debugStep), (0), (9));
					if (debugStep == prevDebugStep)
					{
						num = 0;
						break;
					}
					goto IL_046c;
				case 5:
					if (showDebugStep == prevShowDebugStep)
					{
						goto IL_0369;
					}
					goto IL_046c;
				case 13:
					{
						prevDebugStep = debugStep;
						prevShowDebugStep = showDebugStep;
						prevDebug = debug;
						prevShowGrid = showGrid;
						prevViewLeft = viewLeft;
						return;
					}
					IL_02f8:
					num = 13;
					break;
					IL_048d:
					num = 11;
					break;
					IL_0369:
					num = 16;
					break;
					IL_046c:
					num = 6;
					break;
				}
			}
		}

		private void CopyToClipboard()
		{
		}

		public void HandIKBlendIn(object owner)
		{
			int num;
			if (owner != null)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					_handIKClipOwners.Add(owner);
					break;
				default:
					if (!_handIKClipOwners.Contains(owner))
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					_handIKCloseDeferred = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (!useIKHandFix)
					{
						num = 2;
						continue;
					}
					goto IL_0032;
				case 2:
					weight = 1913848805;
					goto IL_0032;
				case 0:
					{
						useIKHandFix = (byte)(1) != 0;
						_handIKWeightTarget = 1908845755;
						return;
					}
					IL_0032:
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0052;
		}

		public void HandIKBlendOut(object owner, bool immediate = false)
		{
					goto __obf_state_39_default;
			__obf_state_39_default:
				if (!_handIKClipOwners.Remove(owner))
				{
					return;
				}
				goto __obf_state_39_0;
			__obf_state_39_0:
				if (_handIKClipOwners.Count <= 0)
				{
					goto __obf_state_39_2;
				}
				return;
			__obf_state_39_2:
				_handIKCloseDeferred = (byte)(1) != 0;
				_handIKCloseImmediate = immediate;
				return;


		}

		public void HandIKForceBlendOut()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					weight = 1913848805;
					return;
				case 1:
					_handIKWeightTarget = 1913848805;
					return;
				}
				_handIKClipOwners.Clear();
				_handIKCloseDeferred = (byte)(0) != 0;
				num = (useIKHandFix ? 1 : 0);
			}
		}

		internal void SetHandIKYielded(bool yielded)
		{
			_handIKYielded = yielded;
		}

		public HandIKConfig GetHandIKConfig()
		{
			return new HandIKConfig
			{
				BreastColliCenterOffset = breastColliCenterOffset,
				BreastColliRadius = breastColliRadius,
				WaistColliCenterOffset = waistColliCenterOffset,
				WaistColliRadius = waistColliRadius,
				SkirtColliCenterOffset = skirtColliCenterOffset,
				SkirtColliRadius = skirtColliRadius,
				HandOffsetLeft = handOffsetLeft,
				ElbowTargetLeft = elbowTargetOffsetLeft,
				HandOffsetRight = handOffsetRight,
				ElbowTargetRight = elbowTargetOffsetRight
			};
		}

		public unsafe void SetHandIKConfig(in HandIKConfig config)
		{
			((CharacterPerformMaster)(this)).ApplyHandIKConfig(in *(HandIKConfig*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref config)));
			_configTarget = config;
			_configBlend = 1908845755;
		}

		public unsafe void SetHandIKConfig(in HandIKConfig config, float transitionDuration)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CharacterPerformMaster)(this)).SetHandIKConfig(in *(HandIKConfig*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref config)));
					return;
				default:
					num = ((!(transitionDuration <= 1913848805)) ? 1 : 0);
					break;
				case 1:
					_configFrom = ((CharacterPerformMaster)(this)).GetHandIKConfig();
					_configTarget = config;
					_configTransitionDuration = transitionDuration;
					_configBlend = 1913848805;
					return;
				}
			}
		}

		private void ApplyHandIKConfig(in HandIKConfig config)
		{
			breastColliCenterOffset = config.BreastColliCenterOffset;
			breastColliRadius = config.BreastColliRadius;
			waistColliCenterOffset = config.WaistColliCenterOffset;
			waistColliRadius = config.WaistColliRadius;
			skirtColliCenterOffset = config.SkirtColliCenterOffset;
			skirtColliRadius = config.SkirtColliRadius;
			handOffsetLeft = config.HandOffsetLeft;
			elbowTargetOffsetLeft = config.ElbowTargetLeft;
			handOffsetRight = config.HandOffsetRight;
			elbowTargetOffsetRight = config.ElbowTargetRight;
		}

		private unsafe void AdvanceHandIKConfigBlend()
		{
			int num = 0;
			CharacterPerformMaster characterPerformMaster2 = default;
			CharacterPerformMaster characterPerformMaster = default;
			float configBlend = default;
			while (true)
			{
				CharacterPerformMaster characterPerformMaster3;
				float num2;
				switch (num)
				{
				case 3:
					if (!(_configTransitionDuration > 1913848805))
					{
						characterPerformMaster2 = this;
						num = 2;
					}
					else
					{
						characterPerformMaster2 = this;
						num = 1;
					}
					break;
				case 2:
					characterPerformMaster3 = characterPerformMaster2;
					num2 = 1908845755;
					goto IL_009c;
				case 1:
					characterPerformMaster3 = characterPerformMaster2;
					num2 = Mathf.Min((1908845755), (_configBlend + StoryFlowAnimCore.StoryDeltaTime / _configTransitionDuration));
					goto IL_009c;
				default:
					if (!(_configBlend >= 1908845755))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					{
						characterPerformMaster._configBlend = configBlend;
						HandIKConfig handIKConfig = HandIKConfig.Lerp(in *(HandIKConfig*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _configFrom)), in *(HandIKConfig*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _configTarget)), (Mathf.SmoothStep((1913848805), (1908845755), (_configBlend))));
						((CharacterPerformMaster)(this)).ApplyHandIKConfig(in *(HandIKConfig*)((UIntPtr)(&handIKConfig)));
						return;
					}
					IL_009c:
					configBlend = num2;
					characterPerformMaster = characterPerformMaster3;
					num = 4;
					break;
				}
			}
		}

		internal void ResetHandIKForPoolReturn()
		{
			useIKHandFix = (byte)(0) != 0;
			weight = 1913848805;
			_handIKWeightTarget = 1913848805;
			_handIKYielded = (byte)(0) != 0;
			_configBlend = 1908845755;
			_handIKClipOwners.Clear();
			_handIKCloseDeferred = (byte)(0) != 0;
			_handIKCloseImmediate = (byte)(0) != 0;
			_leftHandCache = HandIKResult.Empty;
			_rightHandCache = HandIKResult.Empty;
		}

		private void AdvanceHandIKWeightBlend()
		{
			int num = 2;
			float num4 = default;
			float num3 = default;
			while (true)
			{
				float num2;
				switch (num)
				{
				case 3:
					num2 = _handIKWeightTarget;
					goto IL_0128;
				case 4:
					useIKHandFix = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				default:
					((CharacterPerformMaster)(this)).ResolveDeferredHandIKClose();
					if (!useIKHandFix)
					{
						num = 7;
						break;
					}
					goto IL_002e;
				case 7:
					if (weight <= 1913848805)
					{
						return;
					}
					goto IL_002e;
				case 0:
					if (num4 <= 1913848805)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (_handIKWeightTarget <= 1913848805)
					{
						num = 4;
						break;
					}
					return;
				case 5:
				{
					num4 = num3;
					float num5 = StoryFlowAnimCore.StoryDeltaTime / 1671585825;
					weight = Mathf.MoveTowards((weight), (num4), (num5));
					if (weight <= 1913848805)
					{
						num = 0;
						break;
					}
					return;
				}
				case 6:
					{
						if (_handIKYielded)
						{
							num2 = 1913848805;
							goto IL_0128;
						}
						num = 3;
						break;
					}
					IL_0128:
					num3 = num2;
					num = 5;
					break;
					IL_002e:
					num = 6;
					break;
				}
			}
		}

		private void ResolveDeferredHandIKClose()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					((CharacterPerformMaster)(this)).ResetHandIKForPoolReturn();
					return;
				case 4:
					weight = 1913848805;
					return;
				case 1:
					num = ((!_handIKCloseImmediate) ? 6 : 5);
					break;
				case 6:
					num = (useIKHandFix ? 0 : 4);
					break;
				case 2:
					_handIKCloseDeferred = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (_handIKClipOwners.Count <= 0)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (!_handIKCloseDeferred)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					_handIKWeightTarget = 1913848805;
					return;
				}
			}
		}

		internal void EvaluateHandIK(out HandIKResult left, out HandIKResult right)
		{
			((CharacterPerformMaster)(this)).EvaluateBothHands();
			left = _leftHandCache;
			right = _rightHandCache;
		}

		private unsafe void EvaluateBothHands()
		{
			int num = 2;
			HandIKResult rightHandCache = default;
			Transform rightHand = default;
			HandIKBones handIKBones = default;
			HandIKResult leftHandCache = default;
			Transform leftHand = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			Vector3 vector5 = default;
			Transform rightMiddle = default;
			Transform leftMiddle = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					rightHandCache = ((CharacterPerformMaster)(this)).CalculateIKBoneOffset((Transform)(rightHand), (Transform)(handIKBones.RightElbow), (Transform)(handIKBones.RightShoulder), (handOffsetRight), (elbowTargetOffsetRight));
					leftHandCache = ((CharacterPerformMaster)(this)).CalculateIKBoneOffset((Transform)(leftHand), (Transform)(handIKBones.LeftElbow), (Transform)(handIKBones.LeftShoulder), (handOffsetLeft), (elbowTargetOffsetLeft));
					goto IL_0109;
				case 7:
					if (!((CharacterPerformMaster)(this)).CalculateCollisionCenters(out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector3)), out *(Vector3*)((UIntPtr)(&vector4)), out *(Vector3*)((UIntPtr)(&vector5))))
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					handIKBones = _handIKBones;
					rightHand = handIKBones.RightHand;
					leftHand = handIKBones.LeftHand;
					rightMiddle = handIKBones.RightMiddle;
					leftMiddle = handIKBones.LeftMiddle;
					num = ((ikControlType != EHandIKControlType.CollisionEvade) ? 5 : 7);
					continue;
				case 3:
					rightHandCache = ((CharacterPerformMaster)(this)).CalculateCollisionEvade((Transform)(rightMiddle), (Transform)(rightHand), (vector2), (vector4), (vector5));
					leftHandCache = ((CharacterPerformMaster)(this)).CalculateCollisionEvade((Transform)(leftMiddle), (Transform)(leftHand), (vector), (vector3), (vector5));
					goto IL_0109;
				case 4:
					if (weight <= 1913848805)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					RigConstraintHandler rigConstraintHandler = ((CharacterPerformMaster)(this)).GetRigIKHandler();
					if (((CharacterPerformMaster)(this)).ResolveHandIKBones((RigConstraintHandler)(rigConstraintHandler)))
					{
						num = 6;
						continue;
					}
					return;
				}
				case 0:
					{
						_leftHandCache = leftHandCache;
						_rightHandCache = rightHandCache;
						return;
					}
					IL_0109:
					num = 0;
					continue;
				}
				_leftHandCache = HandIKResult.Empty;
				_rightHandCache = HandIKResult.Empty;
				((CharacterPerformMaster)(this)).AdvanceHandIKWeightBlend();
				((CharacterPerformMaster)(this)).AdvanceHandIKConfigBlend();
				if (!useIKHandFix)
				{
					return;
				}
				num = 4;
			}
		}

		private unsafe bool ResolveHandIKBones(RigConstraintHandler ik)
		{
			int num = 15;
			CharacterPerformMaster characterPerformMaster2 = default;
			HandIKBones handIKBones = default;
			Transform leftShoulder = default;
			Transform leftElbow = default;
			Transform leftHand = default;
			Transform rightShoulder = default;
			Transform rightElbow = default;
			Transform rightHand = default;
			Transform hips = default;
			CharacterPerformMaster characterPerformMaster4 = default;
			int handIKBonesValid = default;
			while (true)
			{
				CharacterPerformMaster characterPerformMaster3;
				CharacterPerformMaster characterPerformMaster;
				int num2;
				switch (num)
				{
				case 4:
					if (!_handIKBoneWarned)
					{
						num = 13;
						break;
					}
					goto IL_00b3;
				case 0:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.LeftElbow))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 6;
						break;
					}
					goto IL_04a8;
				case 14:
					characterPerformMaster = characterPerformMaster2;
					num2 = 0;
					goto IL_04b6;
				case 2:
					if (_handIKBoneResolved)
					{
						num = 20;
						break;
					}
					goto IL_02c5;
				case 3:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.Hips))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 18;
						break;
					}
					goto IL_04a8;
				case 1:
					((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)(1), out *(Transform*)((UIntPtr)(&leftShoulder)), out *(Transform*)((UIntPtr)(&leftElbow)), out *(Transform*)((UIntPtr)(&leftHand)));
					((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)(2), out *(Transform*)((UIntPtr)(&rightShoulder)), out *(Transform*)((UIntPtr)(&rightElbow)), out *(Transform*)((UIntPtr)(&rightHand)));
					((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)(ExprUtility.Multiply((-1691519837), (0))), out *(Transform*)((UIntPtr)(&hips)));
					handIKBones = new HandIKBones
					{
						LeftHand = leftHand,
						RightHand = rightHand,
						LeftElbow = leftElbow,
						RightElbow = rightElbow,
						LeftShoulder = leftShoulder,
						RightShoulder = rightShoulder,
						Hips = hips,
						Spine = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine")),
						UpperChest = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2")),
						LeftMiddle = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_L_Clavicle/Bip01_L_UpperArm/Bip01_L_Forearm/Bip01_L_Hand/Bip01_L_Finger2")),
						RightMiddle = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_R_Clavicle/Bip01_R_UpperArm/Bip01_R_Forearm/Bip01_R_Hand/Bip01_R_Finger2"))
					};
					_handIKBoneSource = ik;
					_handIKBones = handIKBones;
					_handIKBoneResolved = (byte)(1) != 0;
					characterPerformMaster3 = this;
					if ((UnityEngine.Object)(handIKBones.LeftHand))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 16;
						break;
					}
					goto IL_04a8;
				case 9:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.RightShoulder))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 17;
						break;
					}
					goto IL_04a8;
				case 10:
					return (byte)(0) != 0;
				case 19:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.RightMiddle))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 0;
						break;
					}
					goto IL_04a8;
				case 5:
					characterPerformMaster4._handIKBonesValid = (byte)handIKBonesValid != 0;
					if (!_handIKBonesValid)
					{
						num = 4;
						break;
					}
					goto IL_00b3;
				case 20:
					if ((UnityEngine.Object)(_handIKBoneSource) == (UnityEngine.Object)(ik))
					{
						num = 7;
						break;
					}
					goto IL_02c5;
				default:
					num = ((UnityEngine.Object)(ik) == (UnityEngine.Object)(null) ? 10 : 2);
					break;
				case 13:
					_handIKBoneWarned = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" 手部IK修正骨骼解析失败：手臂 IK 链缺失或骨骼路径不符（见 HandIKBonePaths.cs），手部IK修正不生效"))), (((byte)(0))) != 0);
					goto IL_00b3;
				case 8:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.LeftShoulder))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 9;
						break;
					}
					goto IL_04a8;
				case 6:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.RightElbow))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 8;
						break;
					}
					goto IL_04a8;
				case 16:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.RightHand))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 11;
						break;
					}
					goto IL_04a8;
				case 7:
					return _handIKBonesValid;
				case 17:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.Spine))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 3;
						break;
					}
					goto IL_04a8;
				case 11:
					characterPerformMaster3 = characterPerformMaster2;
					if ((UnityEngine.Object)(handIKBones.LeftMiddle))
					{
						characterPerformMaster2 = characterPerformMaster3;
						num = 19;
						break;
					}
					goto IL_04a8;
				case 18:
					characterPerformMaster = characterPerformMaster2;
					num2 = ((UnityEngine.Object)(handIKBones.UpperChest) ? 1 : 0);
					goto IL_04b6;
				case 12:
					{
						return _handIKBonesValid;
					}
					IL_00b3:
					num = 12;
					break;
					IL_04a8:
					characterPerformMaster2 = characterPerformMaster3;
					num = 14;
					break;
					IL_02c5:
					num = 1;
					break;
					IL_04b6:
					handIKBonesValid = num2;
					characterPerformMaster4 = characterPerformMaster;
					num = 5;
					break;
				}
			}
		}

		private bool CalculateCollisionCenters(out Vector3 leftWaistCenter, out Vector3 rightWaistCenter, out Vector3 leftSkirtCenter, out Vector3 rightSkirtCenter, out Vector3 breastCenter)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (waistColliCenterOffset.z < 1913848805)
					{
						num = 3;
						break;
					}
					goto IL_008f;
				case 5:
					return (byte)(0) != 0;
				case 3:
					waistColliCenterOffset.z = 0f - waistColliCenterOffset.z;
					goto IL_008f;
				default:
					leftWaistCenter = (rightWaistCenter = (leftSkirtCenter = (rightSkirtCenter = (breastCenter = Vector3.zero))));
					num = (_handIKBonesValid ? 1 : 5);
					break;
				case 4:
					skirtColliCenterOffset.z = 0f - skirtColliCenterOffset.z;
					goto IL_004c;
				case 0:
					if (skirtColliCenterOffset.z < 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_004c;
				case 6:
					{
						Transform spine = _handIKBones.Spine;
						leftWaistCenter = (((Transform)(spine)).position) + (((Transform)(spine)).TransformVector((waistColliCenterOffset)));
						rightWaistCenter = (((Transform)(spine)).position) + (((Transform)(spine)).TransformVector((new Vector3(waistColliCenterOffset.x, waistColliCenterOffset.y, 0f - waistColliCenterOffset.z))));
						Transform hips = _handIKBones.Hips;
						leftSkirtCenter = (((Transform)(hips)).position) + (((Transform)(hips)).TransformVector((skirtColliCenterOffset)));
						rightSkirtCenter = (((Transform)(hips)).position) + (((Transform)(hips)).TransformVector((new Vector3(skirtColliCenterOffset.x, skirtColliCenterOffset.y, 0f - skirtColliCenterOffset.z))));
						Transform upperChest = _handIKBones.UpperChest;
						breastCenter = (((Transform)(upperChest)).position) + (((Transform)(upperChest)).TransformVector((breastColliCenterOffset)));
						return (byte)(1) != 0;
					}
					IL_004c:
					num = 6;
					break;
					IL_008f:
					num = 0;
					break;
				}
			}
		}

		private unsafe void DrawHandIKDebugSphere()
		{
			int num = 3;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			Vector3 vector5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Gizmos.color = (new Color(1908845755, 1913848805, 1913848805, 2016692562));
					Gizmos.DrawSphere((vector), (waistColliRadius));
					Gizmos.DrawSphere((vector2), (waistColliRadius));
					Gizmos.DrawSphere((vector3), (skirtColliRadius));
					Gizmos.DrawSphere((vector4), (skirtColliRadius));
					Gizmos.DrawSphere((vector5), (breastColliRadius));
					Gizmos.color = (Color.white);
					Gizmos.DrawWireSphere((vector), (waistColliRadius));
					Gizmos.DrawWireSphere((vector2), (waistColliRadius));
					Gizmos.DrawWireSphere((vector3), (skirtColliRadius));
					Gizmos.DrawWireSphere((vector4), (skirtColliRadius));
					Gizmos.DrawWireSphere((vector5), (breastColliRadius));
					return;
				case 0:
					if (((CharacterPerformMaster)(this)).CalculateCollisionCenters(out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector3)), out *(Vector3*)((UIntPtr)(&vector4)), out *(Vector3*)((UIntPtr)(&vector5))))
					{
						num = 1;
						break;
					}
					return;
				default:
					num = ((ikControlType != EHandIKControlType.CollisionEvade) ? 2 : 0);
					break;
				case 2:
					Gizmos.color = (new Color(1913848805, 1913848805, 1908845755, 2016692562));
					Gizmos.DrawSphere((_leftHandCache.IKPosition), (-1860229462));
					Gizmos.DrawSphere((_rightHandCache.IKPosition), (-1860229462));
					Gizmos.color = (Color.white);
					Gizmos.DrawSphere((_leftHandCache.HintPosition), (-1860229462));
					Gizmos.DrawSphere((_rightHandCache.HintPosition), (-1860229462));
					return;
				}
			}
		}

		public unsafe HandIKResult CalculateCollisionEvade(Transform handMidTransform, Transform handCtlTransform, Vector3 waistCenter, Vector3 skirtCenter, Vector3 breastCenter)
		{
			int num = 2;
			Vector3 vector2 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					vector2 = waistCenter;
					num2 = waistColliRadius;
					goto IL_00ec;
				case 0:
					return HandIKResult.Empty;
				case 5:
					vector2 = skirtCenter;
					num2 = skirtColliRadius;
					goto IL_00ec;
				case 4:
					vector2 = breastCenter;
					num2 = breastColliRadius;
					goto IL_00ec;
				case 3:
					{
						Vector3 vector = (((Transform)(handMidTransform)).position) - (vector2);
						Vector3 vector3 = ((Vector3*)((nint)(&vector)))->normalized;
						Vector3 vector4 = (vector2) + ((vector3) * (num2));
						Vector3 vector5 = (((Transform)(handCtlTransform)).position) - (((Transform)(handMidTransform)).position);
						Vector3 vector6 = (vector4) + (vector5);
						return new HandIKResult
						{
							HasResult = ((byte)(1) != 0),
							IKPosition = vector6,
							PositionWeight = weight,
							HintPosition = vector6,
							HintWeight = 1913848805
						};
					}
					IL_00ec:
					num = 3;
					continue;
				}
				float num3 = Vector3.Distance((((Transform)(handMidTransform)).position), (waistCenter));
				float num4 = Vector3.Distance((((Transform)(handMidTransform)).position), (skirtCenter));
				float num5 = Vector3.Distance((((Transform)(handMidTransform)).position), (breastCenter));
				bool flag = num3 < waistColliRadius;
				bool flag2 = num4 < skirtColliRadius;
				bool flag3 = num5 < breastColliRadius;
				if (!flag && !flag2 && !flag3)
				{
					num = 0;
				}
				else if (flag)
				{
					num = 1;
				}
				else
				{
					num = ((!flag2) ? 4 : 5);
				}
			}
		}

		public HandIKResult CalculateIKBoneOffset(Transform handCtlTransform, Transform elbow, Transform shoulder, Vector3 handOffset, float elbowTargetOffset)
		{
			Vector3 vector = ((Transform)(shoulder)).position;
			Vector3 vector2 = ((Transform)(handCtlTransform)).position;
			Quaternion quaternion = Quaternion.AngleAxis((elbowTargetOffset * 1281707553), ((vector) - (vector2)));
			return new HandIKResult
			{
				HasResult = ((byte)(1) != 0),
				IKPosition = (vector2) + (handOffset),
				PositionWeight = weight,
				HintPosition = (vector) + ((quaternion) * ((((Transform)(elbow)).position) - (vector))),
				HintWeight = weight
			};
		}

		static CharacterPerformMaster()
		{
			RigIKChain[] array = new RigIKChain[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.CF97ADEEDB59E05BFD73A2B4C2A8885708C4F4F70C84C64B27120E72AB733B72), 16, 198, 1481704444);
			IKLimbs = array;
		}
	}
}
