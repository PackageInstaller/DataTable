namespace StoryFlowSys
{
	[ExecuteAlways]
	[RequireComponent(typeof(Animator))]
	public class CharacterPerformGraph : LogicPerformGraphBase, IStoryFlowActorComponent
	{
		private LogicAnimMixerNode _cinemaReactiveTransMixerNode;

		private LogicAnimLayerMixerNode _overWriteLayerMixerNode;

		private LogicAnimPlayNode _poseCatchAnimNode;

		private bool _characterGraphCreated;

		private bool _useFaceBone;

		private MasterPlayMode _masterPlayMode;

		private LogicAnimMixerNode _cinemaAnimationClipMixerNode;

		private LogicAnimPlayNode _cinemaAnimationClipAPlayNode;

		private LogicAnimPlayNode _cinemaAnimationClipBPlayNode;

		private CinemaAnimTransUnit _cinemaAnimTransUnitInst;

		private bool _characterCinemaLevelGraphCreated;

		private readonly bool _useRandomBreath = true;

		private LogicAnimMixerNode _bodyAnimMixerNode;

		private LogicAnimMixerNode _bodyAAnimMixerNode;

		private LogicAnimMixerNode _bodyBAnimMixerNode;

		private LogicAnimMixerNode _bodyASwitchEndStopAndLoopMixerNode;

		private LogicAnimMixerNode _bodyBSwitchEndStopAndLoopMixerNode;

		private LogicAnimLayerMixerNode _bodyAddBreathALayerMixerNode;

		private LogicAnimLayerMixerNode _bodyAddBreathBLayerMixerNode;

		private LogicAnimPlayNode _breathAAnimNode;

		private LogicAnimPlayNode _breathBAnimNode;

		private LogicAnimMirrorPlayer _bodyAnimAPlayingPlayer;

		private LogicAnimMirrorPlayer _bodyAnimBPlayingPlayer;

		private LogicAnimMirrorPlayer _bodyAnimAStaticPlayer;

		private LogicAnimMirrorPlayer _bodyAnimBStaticPlayer;

		private LogicAnimMirrorPlayer _bodyAnimALoopPlayer;

		private LogicAnimMirrorPlayer _bodyAnimBLoopPlayer;

		private LogicAnimPlayNode _animARightHandLocalOverwriteAnimNode;

		private LogicAnimPlayNode _animALeftHandLocalOverwriteAnimNode;

		private LogicAnimPlayNode _animBRightHandLocalOverwriteAnimNode;

		private LogicAnimPlayNode _animBLeftHandLocalOverwriteAnimNode;

		private SimpleAnimTransSubGraph _rightHandGlobalOverwriteGraph;

		private SimpleAnimTransSubGraph _leftHandGlobalOverwriteGraph;

		private LogicAnimLayerMixerNode _animALocalOverwriteLayerMixerNode;

		private LogicAnimLayerMixerNode _animBLocalOverwriteLayerMixerNode;

		private LogicAnimLayerMixerNode _globalOverwriteLayerMixerNode;

		private LogicAnimPlayNode _eyebrowABlendShapeAnimNode;

		private LogicAnimPlayNode _eyesABlendShapeAnimNode;

		private LogicAnimPlayNode _mouthABlendShapeAnimNode;

		private LogicAnimPlayNode _eyebrowBBlendShapeAnimNode;

		private LogicAnimPlayNode _eyesBBlendShapeAnimNode;

		private LogicAnimPlayNode _mouthBBlendShapeAnimNode;

		private LogicAnimMixerNode _eyebrowBlendShapeAnimMixerNode;

		private LogicAnimMixerNode _eyesBlendShapeAnimMixerNode;

		private LogicAnimMixerNode _mouthBlendShapeAnimMixerNode;

		private LogicAnimPlayNode _eyesBlinkFrameAnimNode;

		private LogicAnimPlayNode _eyesCloseFrameAnimNode;

		private LogicAnimPlayNode _eyebrowBlendShapeMaskAnimNode;

		private LogicAnimPlayNode _eyesBlendShapeMaskAnimNode;

		private LogicAnimPlayNode _mouthBlendShapeMaskAnimNode;

		private LogicAnimPlayNode _eyebrowBlendShapeBlankFaceAnimNode;

		private LogicAnimPlayNode _eyesBlendShapeBlankFaceAnimNode;

		private LogicAnimPlayNode _mouthBlendShapeBlankFaceAnimNode;

		private LogicAnimLayerMixerNode _eyebrowBlendShapeSetMaskLayerMixerNode;

		private LogicAnimLayerMixerNode _eyesBlendShapeSetMaskLayerMixerNode;

		private LogicAnimLayerMixerNode _mouthBlendShapeSetMaskLayerMixerNode;

		private LogicAnimPlayNode _eyebrowABoneAnimNode;

		private LogicAnimPlayNode _eyesABoneAnimNode;

		private LogicAnimPlayNode _mouthABoneAnimNode;

		private LogicAnimPlayNode _eyebrowBBoneAnimNode;

		private LogicAnimPlayNode _eyesBBoneAnimNode;

		private LogicAnimPlayNode _mouthBBoneAnimNode;

		private LogicAnimLayerMixerNode _eyebrowBoneSetMaskLayerMixerNode;

		private LogicAnimLayerMixerNode _eyesBoneSetMaskLayerMixerNode;

		private LogicAnimLayerMixerNode _mouthBoneSetMaskLayerMixerNode;

		private LogicAnimPlayNode _faceBlankAnimNode;

		private LogicAnimPlayNode _faceBlendShapeLayerMaskAnimNode;

		private LogicAnimPlayNode _faceBoneLayerMaskAnimNode;

		private LogicAnimLayerMixerNode _faceLayeringBlendShapeLayerMixerNode;

		private LogicAnimPlayNode _faceFullCharacterFaceABlendShapeAnimNode;

		private LogicAnimPlayNode _faceFullCharacterFaceBBlendShapeAnimNode;

		private LogicAnimMixerNode _faceFullCharacterFaceAndLayeringBlendShapeMixerNode;

		private LogicAnimLayerMixerNode _faceBlendShapeLayerMixerNode;

		private LogicAnimLayerMixerNode _faceBoneLayerMixerNode;

		private LogicAnimLayerMixerNode _faceBaseLayerMixerNode;

		private LogicAnimLayerMixerNode _bodyWithFaceLayerMixerNode;

		private LogicAnimPlayNode _debugMaskAnimNode;

		private LogicAnimLayerMixerNode _reactiveAnimWithDebugLayerMixerNode;

		private ReactiveAnimTransUnit _bodyAnimTransUnit;

		private BreathPerformConfig _animABreathPerformConfig = new BreathPerformConfig();

		private BreathPerformConfig _animBBreathPerformConfig = new BreathPerformConfig();

		private bool _debugMode;

		private bool _showDebugStep;

		private int _fullDebugStep = 10;

		private int _debugStep;

		private ReactiveAnimTransUnit _eyebrowAnimTransUnit;

		private ReactiveAnimTransUnit _eyesAnimTransUnit;

		private ReactiveAnimTransUnit _mouthAnimTransUnit;

		private BreathPerformConfig _initBreathConfig = new BreathPerformConfig();

		private float _rightGlobalHandOverwriteTargetWeight;

		private float _leftGlobalHandOverwriteTargetWeight;

		private float _rightGlobalHandOverwriteWeight;

		private float _leftGlobalHandOverwriteWeight;

		private Coroutine _rightGlobalHandOverwriteCoroutine;

		private Coroutine _leftGlobalHandOverwriteCoroutine;

		private bool _readyBodyTrans;

		private EyebrowPerformConfig _lastEyebrowConfig = new EyebrowPerformConfig();

		private bool _readyEyebrowTrans;

		private EyesPerformConfig _lastEyesConfig = new EyesPerformConfig();

		private bool _readyEyesTrans;

		private MouthPerformConfig _lastMouthConfig = new MouthPerformConfig();

		private bool _readyMouthTrans;

		private EyesOverwritePerformConfig _lastBlinkConfig = new EyesOverwritePerformConfig();

		private EyesOverwritePerformConfig _lastEyesCloseConfig = new EyesOverwritePerformConfig();

		private bool _eyesBlinkInFinish;

		private bool _eyesBlinkOutFinish;

		private float _eyesBlinkDurationTime;

		private float _eyesBlinkAnimLayerWeight;

		private bool _eyesCloseInFinish;

		private bool _eyesCloseOutFinish;

		private float _eyesCloseDurationTime;

		private float _eyesCloseAnimLayerWeight;

		private bool _eyesCloseHoldTimeControlByEvent;

		private bool _eyesTransExecuteOnce;

		private const int HardCutUnused = -1;

		private const int HardCutUsedWhileDormant = -2;

		private int _hardCutFrame = -1;

		private Coroutine _bodyBlendLoopCoroutine;

		private Coroutine _bodyStartThenLoopCoroutine;

		private bool _characterReactiveLevelGraphCreated;

		private bool _reactiveInitSkipLogged;

		private StoryBodyRootMotionDriver _bodyRootMotionDriver;

		private static AvatarMask _unfilteredBodyMask;

		private bool _enableProgramComponents = true;

		private bool _prevEnableProgramComponents = true;

		private float _prevLookAnimatorAmount;

		private float _prevEyesAnimatorAmount;

		private CharacterPerformMaster _performMaster;

		public AnimTransPlayableConfig Config { get; private set; }

		public CharacterFaceBinding FaceBinding { get; private set; }

		public AnimTransFaceProfile FaceProfile
		{
			get
			{
				if (((CharacterPerformGraph)(this)).FaceBinding == null)
				{
					return null;
				}
				return ((CharacterFaceBinding)(((CharacterPerformGraph)(this)).FaceBinding)).Profile;
			}
		}

		public RuntimeAnimatorController OverwriteController { get; set; }

		public PureTransUnit CinemaReactiveTransUnit { get; set; }

		public LogicOverWriteAnimControllerNode OverwriteAnimControllerNode { get; set; }

		public bool CinemaJustInit { get; private set; }

		public bool ReactiveJustInit
		{
			get
			{
				if (_hardCutFrame >= 0)
				{
					return _hardCutFrame == Time.frameCount;
				}
				return true;
			}
		}

		public StoryBodyRootMotionDriver BodyRootMotionDriver
		{
			get
			{
				if (_bodyRootMotionDriver == null)
				{
					_bodyRootMotionDriver = new StoryBodyRootMotionDriver();
					((StoryBodyRootMotionDriver)(_bodyRootMotionDriver)).Bind((CharacterPerformMaster)(((CharacterPerformGraph)(this)).PerformMaster));
				}
				return _bodyRootMotionDriver;
			}
		}

		public LogicAnimOutputNode LogicCharacterAnimOutput { get; set; }

		public Dictionary<int, ObjectLogicAnimGraph> HandheldLogicAnimGraphs { get; set; }

		public LogicAudioPlayNode LogicAudioPlayOutput { get; set; }

		public LookAtManager LookAtManagerInst { get; set; }

		public LipSyncManager LipSyncManagerInst { get; set; }

		public Animator CharacterAnimator { get; set; }

		public Animator RightHandheldAnimator { get; set; }

		public Animator LeftHandheldAnimator { get; set; }

		public bool UseProgramCharacterAnim { get; set; } = true;

		private CharacterPerformMaster PerformMaster
		{
			get
			{
				if ((UnityEngine.Object)(_performMaster) == (UnityEngine.Object)(null))
				{
					_performMaster = ((UnityEngine.Component)(this)).GetComponent<CharacterPerformMaster>();
				}
				return _performMaster;
			}
		}

		public event Action UpdateAfterAnim;

		public void InitCharacterFullGraph()
		{
			((CharacterPerformGraph)(this)).InitAndStartCharacterPerformSystemReactive();
			((CharacterPerformGraph)(this)).InitAndStartCharacterPerformSystemCinema();
		}

		private void InitCharacterGraph(bool cinemaFirst)
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).CharacterAnimator) == (UnityEngine.Object)(null))
			{
				((CharacterPerformGraph)(this)).CharacterAnimator = (Animator)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<Animator>());
			}
			if (!(UnityEngine.Object)(((CharacterPerformGraph)(this)).CharacterAnimator) == (UnityEngine.Object)(null))
			{
				((CharacterPerformGraph)(this)).OverwriteController = (RuntimeAnimatorController)(((Animator)(((CharacterPerformGraph)(this)).CharacterAnimator)).runtimeAnimatorController);
				((Animator)(((CharacterPerformGraph)(this)).CharacterAnimator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
				if (((CharacterPerformGraph)(this)).CinemaReactiveTransUnit == null)
				{
					((CharacterPerformGraph)(this)).CinemaReactiveTransUnit = (PureTransUnit)(new PureTransUnit(cinemaFirst));
				}
				((CharacterPerformGraph)(this)).CreatBaseGraph();
				_characterGraphCreated = true;
			}
		}

		private bool CreatBaseGraph()
		{
			((CharacterPerformGraph)(this)).LogicCharacterAnimOutput = (LogicAnimOutputNode)(new LogicAnimOutputNode(((UnityEngine.Object)(((UnityEngine.Component)(((CharacterPerformGraph)(this)).CharacterAnimator)).gameObject)).name, ((CharacterPerformGraph)(this)).CharacterAnimator, UpdateMode));
			_cinemaReactiveTransMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_cinemaReactiveTransMixerNode)).SetNodeName((string)("A/C类混合节点"));
			_poseCatchAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_poseCatchAnimNode)).SetNodeName((string)("姿势捕捉节点"));
			((CharacterPerformGraph)(this)).OverwriteAnimControllerNode = (LogicOverWriteAnimControllerNode)(new LogicOverWriteAnimControllerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((CharacterPerformGraph)(this)).OverwriteController));
			((LogicAnimBaseNode)(((CharacterPerformGraph)(this)).OverwriteAnimControllerNode)).SetNodeName((string)("覆写控制节点"));
			_overWriteLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_overWriteLayerMixerNode)).SetNodeName((string)("覆写层混合节点"));
			((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_cinemaReactiveTransMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(((CharacterPerformGraph)(this)).OverwriteAnimControllerNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_poseCatchAnimNode), (2), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).SetInputWeight((2), (0f));
			((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).SetRootNode((LogicAnimBaseNode)(_overWriteLayerMixerNode));
			return true;
		}

		public void SetOverwriteControllerWeight(float weight)
		{
			if (((CharacterPerformGraph)(this)).CharacterGraphValid() && _overWriteLayerMixerNode != null)
			{
				weight = Mathf.Clamp01((weight));
				((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).SetInputWeight((1), (weight));
			}
		}

		private void UpdateBodySystem(float deltaTime = 0f)
		{
			((CharacterPerformGraph)(this)).UpdateACTransSystem((deltaTime));
			((CharacterPerformGraph)(this)).UpdateReactiveLevelSystem((deltaTime));
			((CharacterPerformGraph)(this)).UpdateCinemaLevelSystem((deltaTime));
			((CharacterPerformGraph)(this)).UpdateFaceAnimLayerWeight();
		}

		private void UpdateACTransSystem(float deltaTime = 1E-06f)
		{
			if (((CharacterPerformGraph)(this)).CharacterGraphValid() && ((CharacterPerformGraph)(this)).CinemaReactiveTransUnit != null)
			{
				((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).UpdateTransUnit((deltaTime));
				((CharacterPerformGraph)(this)).UpdateACTransWeight();
			}
		}

		private void UpdateACTransWeight()
		{
			((LogicAnimMixerNode)(_cinemaReactiveTransMixerNode)).SetInputWeight((0), (1f - ((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).ABTransWeight));
			((LogicAnimMixerNode)(_cinemaReactiveTransMixerNode)).SetInputWeight((1), (((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).ABTransWeight));
		}

		public void CinemaTransToReactive(ABTransConfigMeta transConfig, Action recordInitRootmotion)
		{
			if (!((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).inB)
			{
				((CharacterPerformGraph)(this)).SetReactiveAnimStateToJustInit();
				((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).TransToB((ABTransConfigMeta)(transConfig));
				((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
				recordInitRootmotion?.Invoke();
			}
		}

		public void ReactiveTransToCinema(ABTransConfigMeta transConfig)
		{
			if (!((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).inA)
			{
				((CharacterPerformGraph)(this)).SetCinemaAnimStateToJustInit();
				((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).TransToA((ABTransConfigMeta)(transConfig));
				((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
			}
		}

		public bool CharacterGraphValid()
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).CharacterAnimator) != (UnityEngine.Object)(null) && ((CharacterPerformGraph)(this)).CinemaReactiveTransUnit != null && ((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null && ((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).RootNode != null)
			{
				return _characterGraphCreated;
			}
			return false;
		}

		public GameObject ExecuteCatchPose(StationTemplatePostureType postureType, AnimationClip custromPoseCatchAnimClip, float customPoseCatchAnimTime, Func<GameObject, GameObject> func)
		{
			if (((CharacterPerformGraph)(this)).CharacterGraphValid() && func != null && (UnityEngine.Object)(((CharacterPerformGraph)(this)).Config) != (UnityEngine.Object)(null))
			{
				AnimationClip animationClip = null;
				float num = 0f;
				switch (postureType)
				{
				case StationTemplatePostureType.Null:
					animationClip = ((CharacterPerformGraph)(this)).Config.defaultStandIdleClip;
					num = 0f;
					break;
				case StationTemplatePostureType.Stand:
					animationClip = ((CharacterPerformGraph)(this)).Config.defaultStandIdleClip;
					num = 0f;
					break;
				case StationTemplatePostureType.Sit:
					animationClip = ((CharacterPerformGraph)(this)).Config.defaultSitIdleClip;
					num = 0f;
					break;
				case StationTemplatePostureType.Custom:
					if ((UnityEngine.Object)(custromPoseCatchAnimClip) != (UnityEngine.Object)(null))
					{
						animationClip = custromPoseCatchAnimClip;
						num = Mathf.Clamp((customPoseCatchAnimTime), (0f), (((AnimationClip)(custromPoseCatchAnimClip)).length));
					}
					else
					{
						animationClip = ((CharacterPerformGraph)(this)).Config.defaultStandIdleClip;
						num = 0f;
					}
					break;
				default:
					animationClip = ((CharacterPerformGraph)(this)).Config.defaultStandIdleClip;
					num = 0f;
					break;
				}
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					((LogicAnimPlayNode)(_poseCatchAnimNode)).SetAnimationClip((AnimationClip)(animationClip), (num), (num), ((0)) != 0);
					((LogicAnimPlayNode)(_poseCatchAnimNode)).Pause();
					((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).SetInputWeight((2), (1f));
					((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).Evaluate((0f));
					GameObject result = func(((UnityEngine.Component)(this)).gameObject);
					((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).SetInputWeight((2), (0f));
					((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).Evaluate((0f));
					return result;
				}
			}
			return null;
		}

		public void ModifyPlayableGraphStructFaceBone(bool useBone)
		{
			_useFaceBone = useBone;
		}

		public bool CinemaLevelGraphIsValid()
		{
			if (((CharacterPerformGraph)(this)).CinemaComponentValid() && ((CharacterPerformGraph)(this)).CharacterGraphValid() && _cinemaAnimationClipMixerNode != null)
			{
				return _characterCinemaLevelGraphCreated;
			}
			return false;
		}

		public bool ReactiveLevelGraphIsValid()
		{
			if (((CharacterPerformGraph)(this)).ReactiveComponentValid() && ((CharacterPerformGraph)(this)).CharacterGraphValid() && _reactiveAnimWithDebugLayerMixerNode != null)
			{
				return _characterReactiveLevelGraphCreated;
			}
			return false;
		}

		public bool FullGraphIsValid()
		{
			if (((CharacterPerformGraph)(this)).CinemaLevelGraphIsValid())
			{
				return ((CharacterPerformGraph)(this)).ReactiveLevelGraphIsValid();
			}
			return false;
		}

		public void DestroyCharacterGraph()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" DestroyCharacterGraph"))), ((0)) != 0);
			((CharacterPerformGraph)(this)).DestroyCinemaLevelGraph();
			((CharacterPerformGraph)(this)).DestroyReactiveLevelGraph();
			((CharacterPerformGraph)(this)).CinemaReactiveTransUnit = (PureTransUnit)(null);
			_characterGraphCreated = false;
			if (((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null)
			{
				((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).Destroy();
			}
			((CharacterPerformGraph)(this)).LogicCharacterAnimOutput = (LogicAnimOutputNode)(null);
			_poseCatchAnimNode = null;
			_overWriteLayerMixerNode = null;
		}

		public bool InitAndStartCharacterPerformSystemCinema()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("animTransPlayableSystem InitAndStartCharacterPerformSystemCinema"))), ((0)) != 0);
			_cinemaAnimTransUnitInst = new CinemaAnimTransUnit();
			CinemaPerformConfigMeta cinemaPerformConfigMeta = new CinemaPerformConfigMeta();
			cinemaPerformConfigMeta.animationClip = null;
			cinemaPerformConfigMeta.transABBlendType = BlendType.EaseInOut;
			cinemaPerformConfigMeta.transABFullTime = 0f;
			((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).InitTransUnit((CinemaPerformConfigMeta)(cinemaPerformConfigMeta));
			if (!((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				((CharacterPerformGraph)(this)).InitCharacterGraph(((1)) != 0);
			}
			if (!_characterCinemaLevelGraphCreated)
			{
				((CharacterPerformGraph)(this)).CreatCinemaLevelGraph();
			}
			((CharacterPerformGraph)(this)).InitCinemaLevelSystem();
			((CharacterPerformGraph)(this)).SetCinemaAnimStateToJustInit();
			return ((CharacterPerformGraph)(this)).CinemaLevelGraphIsValid();
		}

		private void CreatCinemaLevelGraph()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("animTransPlayableSystem CreatCinemaLevelGraph"))), ((0)) != 0);
			_cinemaAnimationClipMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_cinemaAnimationClipMixerNode)).SetNodeName((string)("A类动画混合器"));
			_cinemaAnimationClipAPlayNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_cinemaAnimationClipAPlayNode)).SetNodeName((string)("A类动画A轨"));
			_cinemaAnimationClipBPlayNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_cinemaAnimationClipBPlayNode)).SetNodeName((string)("A类动画B轨"));
			((LogicAnimMixerNode)(_cinemaAnimationClipMixerNode)).AddLayerNode((LogicAnimBaseNode)(_cinemaAnimationClipAPlayNode), (0));
			((LogicAnimMixerNode)(_cinemaAnimationClipMixerNode)).AddLayerNode((LogicAnimBaseNode)(_cinemaAnimationClipBPlayNode), (1));
			((LogicAnimMixerNode)(_cinemaReactiveTransMixerNode)).AddLayerNode((LogicAnimBaseNode)(_cinemaAnimationClipMixerNode), (0));
			_characterCinemaLevelGraphCreated = true;
		}

		private void InitCinemaLevelSystem()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("animTransPlayableSystem InitCinemaLevelSystem"))), ((0)) != 0);
			if (((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				((CharacterPerformGraph)(this)).LoadCinemaLevelAnimA();
				((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
				if (!((LogicPerformGraphBase)(this)).IsDormant)
				{
					((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RequestEvaluation();
				}
			}
		}

		public void SetCinemaAnimStateToJustInit()
		{
			StoryDebug.Log((string)("SetCinemaAnimStateToJustInit"), ((0)) != 0);
			((CharacterPerformGraph)(this)).CinemaJustInit = ((1)) != 0;
		}

		private void UpdateCinemaLevelSystem(float deltaTime = 0f)
		{
			if (((CharacterPerformGraph)(this)).CharacterGraphValid() && ((CharacterPerformGraph)(this)).CinemaComponentValid())
			{
				((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).UpdateTransUnit((deltaTime));
				((CharacterPerformGraph)(this)).UpdateCinemaGraphBlendWeight();
			}
		}

		private void UpdateCinemaGraphBlendWeight()
		{
			((LogicAnimMixerNode)(_cinemaAnimationClipMixerNode)).SetInputWeight((0), (1f - ((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animABTransWeight));
			((LogicAnimMixerNode)(_cinemaAnimationClipMixerNode)).SetInputWeight((1), (((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animABTransWeight));
		}

		public int CinemaLevelAnimTrans(CinemaPerformConfigMeta cinemaPerformConfig)
		{
			int result = -1;
			if (((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				bool flag = ((CharacterPerformGraph)(this)).CinemaJustInit;
				if (((CharacterPerformGraph)(this)).CinemaJustInit)
				{
					cinemaPerformConfig.transABFullTime = 0f;
					CinemaAnimTransUnit cinemaAnimTransUnitInst = _cinemaAnimTransUnitInst;
					if (cinemaAnimTransUnitInst != null)
					{
						((CinemaAnimTransUnit)(cinemaAnimTransUnitInst)).ResetTransUnit();
					}
					((CharacterPerformGraph)(this)).CinemaJustInit = ((0)) != 0;
				}
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("animTransPlayableSystem CinemaLevelAnimTrans fulltime "), (cinemaPerformConfig.transABFullTime))), ((0)) != 0);
				if (!((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).inAnimA)
				{
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).Trans((CinemaPerformConfigMeta)(cinemaPerformConfig));
					((CharacterPerformGraph)(this)).LoadCinemaLevelAnimA();
					result = 0;
				}
				if (!((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).inAnimB)
				{
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).Trans((CinemaPerformConfigMeta)(cinemaPerformConfig));
					((CharacterPerformGraph)(this)).LoadCinemaLevelAnimB();
					result = 1;
				}
				((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
				if (flag)
				{
					((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RequestEvaluation();
				}
			}
			return result;
		}

		public void SetCinemaLevelAnimTime(int id, float time, bool pause = true, bool reverse = false)
		{
			if (id != 0 && id != 1)
			{
				return;
			}
			if (id == 0 && (UnityEngine.Object)(((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).GetAnimationClip()) != (UnityEngine.Object)(null))
			{
				float num = ((AnimationClip)(((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).GetAnimationClip())).length - 1E-05f;
				time = Math.Clamp(time, 0f, num);
				((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).SetTime((time));
				if (pause)
				{
					((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).Pause();
					((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).SetLoop(((0)) != 0);
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).UseOutsiteTime = ((1)) != 0;
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).OutsiteTime = (reverse ? (num - time) : time);
				}
				else
				{
					((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).Play();
					((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).SetLoop(((0)) != 0);
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).UseOutsiteTime = ((0)) != 0;
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).OutsiteTime = (0f);
				}
			}
			if (id == 1 && (UnityEngine.Object)(((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).GetAnimationClip()) != (UnityEngine.Object)(null))
			{
				float num2 = ((AnimationClip)(((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).GetAnimationClip())).length - 1E-05f;
				time = Math.Clamp(time, 0f, num2);
				((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).SetTime((time));
				if (pause)
				{
					((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).Pause();
					((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).SetLoop(((0)) != 0);
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).UseOutsiteTime = ((1)) != 0;
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).OutsiteTime = (reverse ? (num2 - time) : time);
				}
				else
				{
					((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).Play();
					((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).SetLoop(((0)) != 0);
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).UseOutsiteTime = ((0)) != 0;
					((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).OutsiteTime = (0f);
				}
			}
		}

		public void StopCinemaLevelAnim()
		{
			((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).Pause();
			((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).Pause();
		}

		private void LoadCinemaLevelAnimA()
		{
			if ((UnityEngine.Object)(((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animAClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).SetAnimationClip((AnimationClip)(((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animAClip), (((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animAStartCutTime), (((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animAEndCutTime), ((0)) != 0);
				((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).SetLoop(((((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_cinemaAnimationClipAPlayNode)).Play();
			}
		}

		private void LoadCinemaLevelAnimB()
		{
			if ((UnityEngine.Object)(((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animBClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).SetAnimationClip((AnimationClip)(((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animBClip), (((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animBStartCutTime), (((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animBEndCutTime), ((0)) != 0);
				((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).SetLoop(((((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).animBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_cinemaAnimationClipBPlayNode)).Play();
			}
		}

		public bool CheckExecuteCinemaTransValid()
		{
			if (_cinemaAnimTransUnitInst == null)
			{
				return false;
			}
			if (((CharacterPerformGraph)(this)).CinemaJustInit)
			{
				return true;
			}
			return ((CinemaAnimTransUnit)(_cinemaAnimTransUnitInst)).CheckExecuteTransValid();
		}

		public bool CinemaComponentValid()
		{
			return _cinemaAnimTransUnitInst != null;
		}

		private void DestroyCinemaLevelGraph()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" DestroyCinemaLevelGraph"))), ((0)) != 0);
			_cinemaAnimTransUnitInst = null;
			_characterCinemaLevelGraphCreated = false;
			_cinemaAnimationClipMixerNode = null;
		}

		public void ResetBodyRootMotion()
		{
			StoryBodyRootMotionDriver bodyRootMotionDriver = _bodyRootMotionDriver;
			if (bodyRootMotionDriver != null)
			{
				((StoryBodyRootMotionDriver)(bodyRootMotionDriver)).Reset();
			}
		}

		public void FlushBodyRootMotion()
		{
			StoryBodyRootMotionDriver bodyRootMotionDriver = _bodyRootMotionDriver;
			if (bodyRootMotionDriver != null)
			{
				((StoryBodyRootMotionDriver)(bodyRootMotionDriver)).Flush();
			}
		}

		public bool InitAndStartCharacterPerformSystemReactive()
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).Config) == (UnityEngine.Object)(null) || (UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) == (UnityEngine.Object)(null))
			{
				if (!_reactiveInitSkipLogged)
				{
					_reactiveInitSkipLogged = true;
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" animTransPlayableSystem Reactive init skipped, Config="), (string)((UnityEngine.Object)(((CharacterPerformGraph)(this)).Config) == (UnityEngine.Object)(null) ? "unloaded" : "ok"), (string)(", FaceProfile="), (string)((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) == (UnityEngine.Object)(null) ? "unloaded" : "ok"))), ((0)) != 0);
				}
				return false;
			}
			_reactiveInitSkipLogged = false;
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" animTransPlayableSystem InitAndStartCharacterPerformSystemReactive"))), ((0)) != 0);
			_readyBodyTrans = (_readyEyebrowTrans = (_readyEyesTrans = (_readyMouthTrans = false)));
			_lastEyebrowConfig = new EyebrowPerformConfig();
			_lastEyesConfig = new EyesPerformConfig();
			_lastMouthConfig = new MouthPerformConfig();
			_lastBlinkConfig = new EyesOverwritePerformConfig();
			_lastEyesCloseConfig = new EyesOverwritePerformConfig();
			_eyesBlinkInFinish = (_eyesBlinkOutFinish = false);
			_eyesCloseInFinish = (_eyesCloseOutFinish = false);
			_eyesBlinkDurationTime = (_eyesCloseDurationTime = 0f);
			_eyesBlinkAnimLayerWeight = (_eyesCloseAnimLayerWeight = 0f);
			_eyesCloseHoldTimeControlByEvent = (_eyesTransExecuteOnce = false);
			_rightGlobalHandOverwriteTargetWeight = (_leftGlobalHandOverwriteTargetWeight = 0f);
			_rightGlobalHandOverwriteWeight = (_leftGlobalHandOverwriteWeight = 0f);
			_animABreathPerformConfig = new BreathPerformConfig();
			_animBBreathPerformConfig = new BreathPerformConfig();
			_bodyAnimTransUnit = new ReactiveAnimTransUnit();
			_eyebrowAnimTransUnit = new ReactiveAnimTransUnit();
			_eyesAnimTransUnit = new ReactiveAnimTransUnit();
			_mouthAnimTransUnit = new ReactiveAnimTransUnit();
			BodyPerformConfig bodyPerformConfig = new BodyPerformConfig();
			bodyPerformConfig.bodyPerformConfig.transABFullTime = 0f;
			EyebrowPerformConfig eyebrowPerformConfig = new EyebrowPerformConfig();
			eyebrowPerformConfig.eyebrowPerformConfig.transABFullTime = 0f;
			EyesPerformConfig eyesPerformConfig = new EyesPerformConfig();
			eyesPerformConfig.eyesPerformConfig.transABFullTime = 0f;
			MouthPerformConfig mouthPerformConfig = new MouthPerformConfig();
			mouthPerformConfig.mouthPerformConfig.transABFullTime = 0f;
			bodyPerformConfig.bodyPerformConfig.animationClip = ((CharacterPerformGraph)(this)).Config.defaultStandIdleClip;
			bodyPerformConfig.breathPerformConfig.breathClip = ((CharacterPerformGraph)(this)).Config.defaultStandIdleClip;
			eyebrowPerformConfig.eyebrowPerformConfig.animationClip = ((CharacterPerformGraph)(this)).FaceProfile.faceBSBoneBlankClip;
			eyesPerformConfig.eyesPerformConfig.animationClip = ((CharacterPerformGraph)(this)).FaceProfile.faceBSBoneBlankClip;
			mouthPerformConfig.mouthPerformConfig.animationClip = ((CharacterPerformGraph)(this)).FaceProfile.faceBSBoneBlankClip;
			_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip;
			((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).InitTransUnit((PerformConfigMeta)(bodyPerformConfig.bodyPerformConfig));
			_initBreathConfig = bodyPerformConfig.breathPerformConfig;
			((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).InitTransUnit((PerformConfigMeta)(eyebrowPerformConfig.eyebrowPerformConfig));
			((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).InitTransUnit((PerformConfigMeta)(eyesPerformConfig.eyesPerformConfig));
			((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).InitTransUnit((PerformConfigMeta)(mouthPerformConfig.mouthPerformConfig));
			if (!((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				((CharacterPerformGraph)(this)).InitCharacterGraph(((0)) != 0);
			}
			if (!_characterReactiveLevelGraphCreated)
			{
				((CharacterPerformGraph)(this)).CreatReactiveLevelGraph();
			}
			else
			{
				((CharacterPerformGraph)(this)).CreatReactiveGraphSetDefaultMask();
				((CharacterPerformGraph)(this)).CreatReactiveGraphSetDefaultWeight();
			}
			((CharacterPerformGraph)(this)).ApplyBodyBoneMask((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode), (MasterPlayMode)(0));
			((CharacterPerformGraph)(this)).ApplyBodyBoneMask((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode), (MasterPlayMode)(0));
			((CharacterPerformGraph)(this)).InitReactiveLevelSystem();
			((CharacterPerformGraph)(this)).SetReactiveAnimStateToJustInit();
			return ((CharacterPerformGraph)(this)).ReactiveLevelGraphIsValid();
		}

		public void ApplyConfig(CharacterFaceBinding binding)
		{
			if (binding == null)
			{
				((CharacterPerformGraph)(this)).FaceBinding = (CharacterFaceBinding)(null);
			}
			else if (!CharacterFaceBinding.AreSame((CharacterFaceBinding)(binding), (CharacterFaceBinding)(((CharacterPerformGraph)(this)).FaceBinding)))
			{
				((CharacterPerformGraph)(this)).Config = (AnimTransPlayableConfig)(((CharacterFaceBinding)(binding)).Config);
				((CharacterPerformGraph)(this)).FaceBinding = (CharacterFaceBinding)(binding);
				if (_characterReactiveLevelGraphCreated)
				{
					((CharacterPerformGraph)(this)).LoadConfigClips();
					((CharacterPerformGraph)(this)).InitAndStartCharacterPerformSystemReactive();
				}
			}
		}

		private void CreatReactiveLevelGraph()
		{
			StoryDebug.Log((string)("animTransPlayableSystem CreatReactiveLevelGraph"), ((0)) != 0);
			((CharacterPerformGraph)(this)).CreatReactiveGraphInitNode();
			((CharacterPerformGraph)(this)).LoadConfigClips();
			((CharacterPerformGraph)(this)).CreatReactiveGraphConnection();
			((CharacterPerformGraph)(this)).CreatReactiveGraphSetDefaultMask();
			((CharacterPerformGraph)(this)).CreatReactiveGraphSetDefaultWeight();
			_characterReactiveLevelGraphCreated = true;
		}

		private void CreatReactiveGraphInitNode()
		{
			_bodyAAnimMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyAAnimMixerNode)).SetNodeName((string)("C类身体A轨混合器"));
			_bodyBAnimMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyBAnimMixerNode)).SetNodeName((string)("C类身体B轨混合器"));
			_bodyASwitchEndStopAndLoopMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetNodeName((string)("C类身体A轨停止/循环混合"));
			_bodyBSwitchEndStopAndLoopMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetNodeName((string)("C类身体B轨停止/循环混合"));
			_bodyAnimMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyAnimMixerNode)).SetNodeName((string)("C类身体A/B轨混合器"));
			MirrorBoneSet mirrorBones = MirrorBoneSet.Resolve((AnimMirrorTable)(((CharacterPerformGraph)(this)).Config.mirrorTable), (Animator)(((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).Animator));
			_bodyAnimAPlayingPlayer = new LogicAnimMirrorPlayer(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, mirrorBones);
			((LogicAnimMirrorPlayer)(_bodyAnimAPlayingPlayer)).SetNodeName((string)("C类身体A轨-播放"));
			_bodyAnimBPlayingPlayer = new LogicAnimMirrorPlayer(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, mirrorBones);
			((LogicAnimMirrorPlayer)(_bodyAnimBPlayingPlayer)).SetNodeName((string)("C类身体B轨-播放"));
			_bodyAnimAStaticPlayer = new LogicAnimMirrorPlayer(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, mirrorBones);
			((LogicAnimMirrorPlayer)(_bodyAnimAStaticPlayer)).SetNodeName((string)("C类身体A轨-静止/呼吸基底"));
			_bodyAnimBStaticPlayer = new LogicAnimMirrorPlayer(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, mirrorBones);
			((LogicAnimMirrorPlayer)(_bodyAnimBStaticPlayer)).SetNodeName((string)("C类身体B轨-静止/呼吸基底"));
			_bodyAnimALoopPlayer = new LogicAnimMirrorPlayer(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, mirrorBones);
			((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).SetNodeName((string)("C类身体A轨-循环"));
			((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).SetLoop(((1)) != 0);
			_bodyAnimBLoopPlayer = new LogicAnimMirrorPlayer(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, mirrorBones);
			((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).SetNodeName((string)("C类身体B轨-循环"));
			((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).SetLoop(((1)) != 0);
			_breathAAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, _animABreathPerformConfig.breathClip);
			((LogicAnimBaseNode)(_breathAAnimNode)).SetNodeName((string)("C类呼吸A轨"));
			_breathBAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, _animBBreathPerformConfig.breathClip);
			((LogicAnimBaseNode)(_breathBAnimNode)).SetNodeName((string)("C类呼吸B轨"));
			((LogicAnimPlayNode)(_breathAAnimNode)).SetLoop(((1)) != 0);
			((LogicAnimPlayNode)(_breathBAnimNode)).SetLoop(((1)) != 0);
			_bodyAddBreathALayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyAddBreathALayerMixerNode)).SetNodeName((string)("C类身体A轨+呼吸"));
			_bodyAddBreathBLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyAddBreathBLayerMixerNode)).SetNodeName((string)("C类身体B轨+呼吸"));
			_animARightHandLocalOverwriteAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_animARightHandLocalOverwriteAnimNode)).SetNodeName((string)("C类A轨右手局部覆写"));
			_animALeftHandLocalOverwriteAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_animALeftHandLocalOverwriteAnimNode)).SetNodeName((string)("C类A轨左手局部覆写"));
			_animBRightHandLocalOverwriteAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_animBRightHandLocalOverwriteAnimNode)).SetNodeName((string)("C类B轨右手局部覆写"));
			_animBLeftHandLocalOverwriteAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_animBLeftHandLocalOverwriteAnimNode)).SetNodeName((string)("C类B轨左手局部覆写"));
			_rightHandGlobalOverwriteGraph = new SimpleAnimTransSubGraph(StartCoroutineIfActive, StopCoroutine);
			((SimpleAnimTransSubGraph)(_rightHandGlobalOverwriteGraph)).Build((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput), (string)("C类右手全局覆写"));
			_leftHandGlobalOverwriteGraph = new SimpleAnimTransSubGraph(StartCoroutineIfActive, StopCoroutine);
			((SimpleAnimTransSubGraph)(_leftHandGlobalOverwriteGraph)).Build((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput), (string)("C类左手全局覆写"));
			_animALocalOverwriteLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_animALocalOverwriteLayerMixerNode)).SetNodeName((string)("C类A轨局部覆写混合"));
			_animBLocalOverwriteLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_animBLocalOverwriteLayerMixerNode)).SetNodeName((string)("C类B轨局部覆写混合"));
			_globalOverwriteLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_globalOverwriteLayerMixerNode)).SetNodeName((string)("C类全局覆写混合"));
			_reactiveAnimWithDebugLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_reactiveAnimWithDebugLayerMixerNode)).SetNodeName((string)("C类根节点(含Debug)"));
			LogicAnimPlayNode logicAnimPlayNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode)).ClipFromConfig = ((1)) != 0;
			_debugMaskAnimNode = logicAnimPlayNode;
			((LogicAnimBaseNode)(_debugMaskAnimNode)).SetNodeName((string)("Debug遮罩节点"));
			_bodyWithFaceLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_bodyWithFaceLayerMixerNode)).SetNodeName((string)("身体+面部混合"));
			_faceBaseLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_faceBaseLayerMixerNode)).SetNodeName((string)("面部基础混合(BS/Bone)"));
			_faceLayeringBlendShapeLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_faceLayeringBlendShapeLayerMixerNode)).SetNodeName((string)("面部BS层眉眼口基础混合"));
			_faceBlendShapeLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_faceBlendShapeLayerMixerNode)).SetNodeName((string)("面部BS层混合"));
			_faceBoneLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 4);
			((LogicAnimBaseNode)(_faceBoneLayerMixerNode)).SetNodeName((string)("面部Bone层混合"));
			LogicAnimPlayNode logicAnimPlayNode2 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode2)).ClipFromConfig = ((1)) != 0;
			_faceBlendShapeLayerMaskAnimNode = logicAnimPlayNode2;
			((LogicAnimBaseNode)(_faceBlendShapeLayerMaskAnimNode)).SetNodeName((string)("面部BS遮罩"));
			LogicAnimPlayNode logicAnimPlayNode3 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode3)).ClipFromConfig = ((1)) != 0;
			_faceBoneLayerMaskAnimNode = logicAnimPlayNode3;
			((LogicAnimBaseNode)(_faceBoneLayerMaskAnimNode)).SetNodeName((string)("面部Bone遮罩"));
			LogicAnimPlayNode logicAnimPlayNode4 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode4)).ClipFromConfig = ((1)) != 0;
			_faceBlankAnimNode = logicAnimPlayNode4;
			((LogicAnimBaseNode)(_faceBlankAnimNode)).SetNodeName((string)("面部空白帧"));
			_eyebrowBlendShapeSetMaskLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).SetNodeName((string)("眉毛BS遮罩混合"));
			_eyesBlendShapeSetMaskLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 5);
			((LogicAnimBaseNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetNodeName((string)("眼睛BS遮罩混合"));
			_mouthBlendShapeSetMaskLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_mouthBlendShapeSetMaskLayerMixerNode)).SetNodeName((string)("嘴巴BS遮罩混合"));
			_eyebrowABlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAClip);
			((LogicAnimBaseNode)(_eyebrowABlendShapeAnimNode)).SetNodeName((string)("眉毛BS-A轨"));
			_eyesABlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAClip);
			((LogicAnimBaseNode)(_eyesABlendShapeAnimNode)).SetNodeName((string)("眼睛BS-A轨"));
			_mouthABlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAClip);
			((LogicAnimBaseNode)(_mouthABlendShapeAnimNode)).SetNodeName((string)("嘴巴BS-A轨"));
			_eyebrowBBlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBClip);
			((LogicAnimBaseNode)(_eyebrowBBlendShapeAnimNode)).SetNodeName((string)("眉毛BS-B轨"));
			_eyesBBlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBClip);
			((LogicAnimBaseNode)(_eyesBBlendShapeAnimNode)).SetNodeName((string)("眼睛BS-B轨"));
			_mouthBBlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBClip);
			((LogicAnimBaseNode)(_mouthBBlendShapeAnimNode)).SetNodeName((string)("嘴巴BS-B轨"));
			_eyebrowBlendShapeAnimMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_eyebrowBlendShapeAnimMixerNode)).SetNodeName((string)("眉毛BS-A/B混合"));
			_eyesBlendShapeAnimMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_eyesBlendShapeAnimMixerNode)).SetNodeName((string)("眼睛BS-A/B混合"));
			_mouthBlendShapeAnimMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_mouthBlendShapeAnimMixerNode)).SetNodeName((string)("嘴巴BS-A/B混合"));
			_eyesBlinkFrameAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, _lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim);
			((LogicAnimBaseNode)(_eyesBlinkFrameAnimNode)).SetNodeName((string)("眼睛眨眼帧"));
			_eyesCloseFrameAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, _lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim);
			((LogicAnimBaseNode)(_eyesCloseFrameAnimNode)).SetNodeName((string)("眼睛闭眼帧"));
			LogicAnimPlayNode logicAnimPlayNode5 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode5)).ClipFromConfig = ((1)) != 0;
			_eyebrowBlendShapeMaskAnimNode = logicAnimPlayNode5;
			((LogicAnimBaseNode)(_eyebrowBlendShapeMaskAnimNode)).SetNodeName((string)("眉毛BS遮罩帧"));
			LogicAnimPlayNode logicAnimPlayNode6 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode6)).ClipFromConfig = ((1)) != 0;
			_eyesBlendShapeMaskAnimNode = logicAnimPlayNode6;
			((LogicAnimBaseNode)(_eyesBlendShapeMaskAnimNode)).SetNodeName((string)("眼睛BS遮罩帧"));
			LogicAnimPlayNode logicAnimPlayNode7 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode7)).ClipFromConfig = ((1)) != 0;
			_mouthBlendShapeMaskAnimNode = logicAnimPlayNode7;
			((LogicAnimBaseNode)(_mouthBlendShapeMaskAnimNode)).SetNodeName((string)("嘴巴BS遮罩帧"));
			LogicAnimPlayNode logicAnimPlayNode8 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode8)).ClipFromConfig = ((1)) != 0;
			_eyebrowBlendShapeBlankFaceAnimNode = logicAnimPlayNode8;
			((LogicAnimBaseNode)(_eyebrowBlendShapeBlankFaceAnimNode)).SetNodeName((string)("眉毛BS空白面部"));
			LogicAnimPlayNode logicAnimPlayNode9 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode9)).ClipFromConfig = ((1)) != 0;
			_eyesBlendShapeBlankFaceAnimNode = logicAnimPlayNode9;
			((LogicAnimBaseNode)(_eyesBlendShapeBlankFaceAnimNode)).SetNodeName((string)("眼睛BS空白面部"));
			LogicAnimPlayNode logicAnimPlayNode10 = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimPlayNode)(logicAnimPlayNode10)).ClipFromConfig = ((1)) != 0;
			_mouthBlendShapeBlankFaceAnimNode = logicAnimPlayNode10;
			((LogicAnimBaseNode)(_mouthBlendShapeBlankFaceAnimNode)).SetNodeName((string)("嘴巴BS空白面部"));
			_faceFullCharacterFaceABlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_faceFullCharacterFaceABlendShapeAnimNode)).SetNodeName((string)("全量动画面部BS-A轨"));
			_faceFullCharacterFaceBBlendShapeAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput);
			((LogicAnimBaseNode)(_faceFullCharacterFaceBBlendShapeAnimNode)).SetNodeName((string)("全量动画面部BS-B轨"));
			_faceFullCharacterFaceAndLayeringBlendShapeMixerNode = new LogicAnimMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 3);
			((LogicAnimBaseNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).SetNodeName((string)("全量动画面部BS/眉眼口BS"));
			_eyebrowBoneSetMaskLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_eyebrowBoneSetMaskLayerMixerNode)).SetNodeName((string)("眉毛Bone遮罩混合"));
			_eyesBoneSetMaskLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_eyesBoneSetMaskLayerMixerNode)).SetNodeName((string)("眼睛Bone遮罩混合"));
			_mouthBoneSetMaskLayerMixerNode = new LogicAnimLayerMixerNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, 2);
			((LogicAnimBaseNode)(_mouthBoneSetMaskLayerMixerNode)).SetNodeName((string)("嘴巴Bone遮罩混合"));
			_eyebrowABoneAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAClip);
			((LogicAnimBaseNode)(_eyebrowABoneAnimNode)).SetNodeName((string)("眉毛Bone-A轨"));
			_eyesABoneAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAClip);
			((LogicAnimBaseNode)(_eyesABoneAnimNode)).SetNodeName((string)("眼睛Bone-A轨"));
			_mouthABoneAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAClip);
			((LogicAnimBaseNode)(_mouthABoneAnimNode)).SetNodeName((string)("嘴巴Bone-A轨"));
			_eyebrowBBoneAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBClip);
			((LogicAnimBaseNode)(_eyebrowBBoneAnimNode)).SetNodeName((string)("眉毛Bone-B轨"));
			_eyesBBoneAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBClip);
			((LogicAnimBaseNode)(_eyesBBoneAnimNode)).SetNodeName((string)("眼睛Bone-B轨"));
			_mouthBBoneAnimNode = new LogicAnimPlayNode(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput, ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBClip);
			((LogicAnimBaseNode)(_mouthBBoneAnimNode)).SetNodeName((string)("嘴巴Bone-B轨"));
		}

		private void CreatReactiveGraphConnection()
		{
			((LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimAStaticPlayer.MirrorNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_breathAAnimNode), (1), ((1)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.noHandBreathMask));
			((LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimBStaticPlayer.MirrorNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_breathBAnimNode), (1), ((1)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.noHandBreathMask));
			((LogicAnimMixerNode)(_bodyAAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimAPlayingPlayer.MirrorNode), (0));
			((LogicAnimMixerNode)(_bodyAAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAddBreathALayerMixerNode), (1));
			((LogicAnimMixerNode)(_bodyBAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimBPlayingPlayer.MirrorNode), (0));
			((LogicAnimMixerNode)(_bodyBAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAddBreathBLayerMixerNode), (1));
			((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAAnimMixerNode), (0));
			((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimALoopPlayer.MirrorNode), (1));
			((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyBAnimMixerNode), (0));
			((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimBLoopPlayer.MirrorNode), (1));
			((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyASwitchEndStopAndLoopMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_animARightHandLocalOverwriteAnimNode), (1), ((0)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.rightHandMask));
			((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_animALeftHandLocalOverwriteAnimNode), (2), ((0)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.leftHandMask));
			((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyBSwitchEndStopAndLoopMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_animBRightHandLocalOverwriteAnimNode), (1), ((0)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.rightHandMask));
			((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_animBLeftHandLocalOverwriteAnimNode), (2), ((0)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.leftHandMask));
			((LogicAnimMixerNode)(_bodyAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_animALocalOverwriteLayerMixerNode), (0));
			((LogicAnimMixerNode)(_bodyAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_animBLocalOverwriteLayerMixerNode), (1));
			((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyAnimMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(((SimpleAnimTransSubGraph)(_rightHandGlobalOverwriteGraph)).RootNode), (1), ((0)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.rightHandMask));
			((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(((SimpleAnimTransSubGraph)(_leftHandGlobalOverwriteGraph)).RootNode), (2), ((0)) != 0, (AvatarMask)(((CharacterPerformGraph)(this)).Config.leftHandMask));
			((LogicAnimMixerNode)(_eyebrowBlendShapeAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowABlendShapeAnimNode), (0));
			((LogicAnimMixerNode)(_eyebrowBlendShapeAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBBlendShapeAnimNode), (1));
			((LogicAnimLayerMixerNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBlendShapeBlankFaceAnimNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBlendShapeAnimMixerNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBlendShapeMaskAnimNode), (2), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimMixerNode)(_eyesBlendShapeAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesABlendShapeAnimNode), (0));
			((LogicAnimMixerNode)(_eyesBlendShapeAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBBlendShapeAnimNode), (1));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBlendShapeBlankFaceAnimNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBlendShapeAnimMixerNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesCloseFrameAnimNode), (2), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBlinkFrameAnimNode), (3), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBlendShapeMaskAnimNode), (4), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimMixerNode)(_mouthBlendShapeAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthABlendShapeAnimNode), (0));
			((LogicAnimMixerNode)(_mouthBlendShapeAnimMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBBlendShapeAnimNode), (1));
			((LogicAnimLayerMixerNode)(_mouthBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBlendShapeBlankFaceAnimNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_mouthBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBlendShapeAnimMixerNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_mouthBlendShapeSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBlendShapeMaskAnimNode), (2), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceLayeringBlendShapeLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBlendShapeSetMaskLayerMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceLayeringBlendShapeLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBlendShapeSetMaskLayerMixerNode), (1), ((1)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceLayeringBlendShapeLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBlendShapeSetMaskLayerMixerNode), (2), ((1)) != 0, (AvatarMask)(null));
			((LogicAnimMixerNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceFullCharacterFaceABlendShapeAnimNode), (0));
			((LogicAnimMixerNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceFullCharacterFaceBBlendShapeAnimNode), (1));
			((LogicAnimMixerNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceLayeringBlendShapeLayerMixerNode), (2));
			((LogicAnimLayerMixerNode)(_faceBlendShapeLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBlendShapeLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceBlendShapeLayerMaskAnimNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyebrowBoneSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowABoneAnimNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyebrowBoneSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBBoneAnimNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyesBoneSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesABoneAnimNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_eyesBoneSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBBoneAnimNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_mouthBoneSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthABoneAnimNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_mouthBoneSetMaskLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBBoneAnimNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyebrowBoneSetMaskLayerMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_eyesBoneSetMaskLayerMixerNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_mouthBoneSetMaskLayerMixerNode), (2), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceBoneLayerMaskAnimNode), (3), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBaseLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceBoneLayerMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_faceBaseLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceBlendShapeLayerMixerNode), (1), ((1)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_bodyWithFaceLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_globalOverwriteLayerMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_bodyWithFaceLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_faceBaseLayerMixerNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_bodyWithFaceLayerMixerNode), (0), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).AddLayerNode((LogicAnimBaseNode)(_debugMaskAnimNode), (1), ((0)) != 0, (AvatarMask)(null));
			((LogicAnimMixerNode)(_cinemaReactiveTransMixerNode)).AddLayerNode((LogicAnimBaseNode)(_reactiveAnimWithDebugLayerMixerNode), (1));
		}

		private void CreatReactiveGraphSetDefaultMask()
		{
			if ((UnityEngine.Object)(_animABreathPerformConfig.breathAvatarMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(_animABreathPerformConfig.breathAvatarMask));
			}
			if ((UnityEngine.Object)(_animBBreathPerformConfig.breathAvatarMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(_animBBreathPerformConfig.breathAvatarMask));
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).Config.rightHandMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(((CharacterPerformGraph)(this)).Config.rightHandMask));
				((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(((CharacterPerformGraph)(this)).Config.rightHandMask));
				((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(((CharacterPerformGraph)(this)).Config.rightHandMask));
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).Config.leftHandMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetLayerAvatarMask((2), (AvatarMask)(((CharacterPerformGraph)(this)).Config.leftHandMask));
				((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetLayerAvatarMask((2), (AvatarMask)(((CharacterPerformGraph)(this)).Config.leftHandMask));
				((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetLayerAvatarMask((2), (AvatarMask)(((CharacterPerformGraph)(this)).Config.leftHandMask));
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).Config) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((CharacterPerformGraph)(this)).Config.noHandBreathMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(((CharacterPerformGraph)(this)).Config.noHandBreathMask));
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).Config.faceBodyPartitionMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_bodyWithFaceLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(((CharacterPerformGraph)(this)).Config.faceBodyPartitionMask));
			}
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(((CharacterPerformGraph)(this)).Config.eyesBoneMask));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetLayerAvatarMask((2), (AvatarMask)(((CharacterPerformGraph)(this)).Config.mouthBoneMask));
		}

		private void CreatReactiveGraphSetDefaultWeight()
		{
			((LogicAnimMixerNode)(_bodyAAnimMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimMixerNode)(_bodyAAnimMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimMixerNode)(_bodyBAnimMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimMixerNode)(_bodyBAnimMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((2), (0f));
			((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((2), (0f));
			((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetInputWeight((2), (0f));
			SimpleAnimTransSubGraph rightHandGlobalOverwriteGraph = _rightHandGlobalOverwriteGraph;
			if (rightHandGlobalOverwriteGraph != null)
			{
				((SimpleAnimTransSubGraph)(rightHandGlobalOverwriteGraph)).ResetSession();
			}
			SimpleAnimTransSubGraph leftHandGlobalOverwriteGraph = _leftHandGlobalOverwriteGraph;
			if (leftHandGlobalOverwriteGraph != null)
			{
				((SimpleAnimTransSubGraph)(leftHandGlobalOverwriteGraph)).ResetSession();
			}
			((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).SetInputWeight((1), (0f));
			((LogicAnimLayerMixerNode)(_bodyWithFaceLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_bodyWithFaceLayerMixerNode)).SetInputWeight((1), (1f));
			((LogicAnimLayerMixerNode)(_faceBaseLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_faceBaseLayerMixerNode)).SetInputWeight((1), (1f));
			((LogicAnimLayerMixerNode)(_faceBlendShapeLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_faceBlendShapeLayerMixerNode)).SetInputWeight((1), (1f));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((1), (1f));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((2), (1f));
			((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((3), (1f));
			((LogicAnimLayerMixerNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).SetInputWeight((2), (1f));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((4), (1f));
			((LogicAnimLayerMixerNode)(_mouthBlendShapeSetMaskLayerMixerNode)).SetInputWeight((0), (1f));
			((LogicAnimLayerMixerNode)(_mouthBlendShapeSetMaskLayerMixerNode)).SetInputWeight((2), (1f));
		}

		private void InitReactiveLevelSystem()
		{
			StoryDebug.Log((string)("animTransPlayableSystem InitReactiveLevelSystem"), ((0)) != 0);
			((CharacterPerformGraph)(this)).LoadBodyAnimA();
			((CharacterPerformGraph)(this)).LoadBreathPerformA((BreathPerformConfig)(_initBreathConfig));
			((CharacterPerformGraph)(this)).LoadEyebrowAnimA();
			((CharacterPerformGraph)(this)).LoadEyesAnimA();
			((CharacterPerformGraph)(this)).LoadMouthAnimA();
			if (!((LogicPerformGraphBase)(this)).IsDormant)
			{
				((CharacterPerformGraph)(this)).ClearGlobalHandOverwrite();
			}
			((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
			if (!((LogicPerformGraphBase)(this)).IsDormant)
			{
				((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RequestEvaluation();
			}
		}

		public void SetReactiveAnimStateToJustInit()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)("SetReactiveAnimStateToJustInit"))), ((0)) != 0);
			_hardCutFrame = -1;
		}

		private void MarkFirstActionHardCutUsed()
		{
			if (_hardCutFrame == -1)
			{
				_hardCutFrame = (((LogicPerformGraphBase)(this)).IsDormant ? (-2) : Time.frameCount);
			}
		}

		private void EndHardCutOnWake()
		{
			if (_hardCutFrame == -2)
			{
				_hardCutFrame = Time.frameCount;
			}
		}

		private void UpdateReactiveLevelSystem(float deltaTime = 0f)
		{
			if (!((CharacterPerformGraph)(this)).CharacterGraphValid() || !((CharacterPerformGraph)(this)).ReactiveComponentValid())
			{
				return;
			}
			((CharacterPerformGraph)(this)).UpdateEyesBlinkState((deltaTime));
			((CharacterPerformGraph)(this)).UpdateEyesCloseState((deltaTime));
			if (_readyEyesTrans && !_lastBlinkConfig.eyesOverwriteConfig.useEyesOverwriteAnim)
			{
				_readyEyesTrans = false;
				_eyesTransExecuteOnce = false;
			}
			if (_readyEyesTrans)
			{
				if (_eyesBlinkInFinish)
				{
					if (!_eyesBlinkOutFinish && !_eyesTransExecuteOnce)
					{
						((CharacterPerformGraph)(this)).ExecuteEyesTrans((EyesPerformConfig)(_lastEyesConfig));
						_eyesTransExecuteOnce = true;
					}
					if (_eyesBlinkOutFinish)
					{
						_readyEyesTrans = false;
					}
				}
				if (_eyesBlinkInFinish && _eyesBlinkOutFinish)
				{
					_readyEyesTrans = false;
				}
			}
			((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).UpdateTransUnit((deltaTime));
			((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).UpdateTransUnit((deltaTime));
			((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).UpdateTransUnit((deltaTime));
			((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).UpdateTransUnit((deltaTime));
			StoryBodyRootMotionDriver bodyRootMotionDriver = _bodyRootMotionDriver;
			if (bodyRootMotionDriver != null)
			{
				((StoryBodyRootMotionDriver)(bodyRootMotionDriver)).Update((deltaTime), (ReactiveAnimTransUnit)(_bodyAnimTransUnit));
			}
			SimpleAnimTransSubGraph rightHandGlobalOverwriteGraph = _rightHandGlobalOverwriteGraph;
			if (rightHandGlobalOverwriteGraph != null)
			{
				((SimpleAnimTransSubGraph)(rightHandGlobalOverwriteGraph)).Update((deltaTime));
			}
			SimpleAnimTransSubGraph leftHandGlobalOverwriteGraph = _leftHandGlobalOverwriteGraph;
			if (leftHandGlobalOverwriteGraph != null)
			{
				((SimpleAnimTransSubGraph)(leftHandGlobalOverwriteGraph)).Update((deltaTime));
			}
			((CharacterPerformGraph)(this)).UpdateReactiveGraphBlendWeight(((_debugMode ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateBodyBreathBlendWeight(LogicAnimMixerNode bodyAnimMixerNode, LogicAnimLayerMixerNode bodyAddBreathLayerMixerNode, LogicAnimMirrorPlayer bodyStaticPlayer, BreathPerformConfig breathConfig, float staticTransWeight, bool forceStaticBranch, bool disableBreath)
		{
			if (bodyAnimMixerNode != null && bodyAddBreathLayerMixerNode != null && bodyStaticPlayer != null)
			{
				float num = Mathf.Clamp01((staticTransWeight));
				bool flag = breathConfig != null && (UnityEngine.Object)(breathConfig.breathClip) != (UnityEngine.Object)(null);
				float num2 = ((disableBreath || !flag) ? 0f : Mathf.Clamp01((breathConfig.breathWeight)));
				BreathAdditiveMode breathAdditiveMode = breathConfig?.breathAdditiveMode ?? BreathAdditiveMode.LayerWeightTransition;
				((LogicAnimLayerMixerNode)(bodyAddBreathLayerMixerNode)).SetInputWeight((0), (1f));
				switch (breathAdditiveMode)
				{
				case BreathAdditiveMode.StaticPoseTransition:
				{
					((LogicAnimMirrorPlayer)(bodyStaticPlayer)).Pause();
					float num3 = (forceStaticBranch ? 1f : num);
					((LogicAnimMixerNode)(bodyAnimMixerNode)).SetInputWeight((0), (1f - num3));
					((LogicAnimMixerNode)(bodyAnimMixerNode)).SetInputWeight((1), (num3));
					((LogicAnimLayerMixerNode)(bodyAddBreathLayerMixerNode)).SetInputWeight((1), (num2));
					break;
				}
				default:
					((LogicAnimMirrorPlayer)(bodyStaticPlayer)).Play();
					((LogicAnimMixerNode)(bodyAnimMixerNode)).SetInputWeight((0), (0f));
					((LogicAnimMixerNode)(bodyAnimMixerNode)).SetInputWeight((1), (1f));
					((LogicAnimLayerMixerNode)(bodyAddBreathLayerMixerNode)).SetInputWeight((1), (num * num2));
					break;
				}
			}
		}

		private void UpdateReactiveGraphBlendWeight(bool isDebugMode)
		{
			if (!isDebugMode)
			{
				((CharacterPerformGraph)(this)).UpdateBodyBreathBlendWeight((LogicAnimMixerNode)(_bodyAAnimMixerNode), (LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode), (LogicAnimMirrorPlayer)(_bodyAnimAStaticPlayer), (BreathPerformConfig)(_animABreathPerformConfig), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStaticTransWeight), ((0)) != 0, ((0)) != 0);
				((CharacterPerformGraph)(this)).UpdateBodyBreathBlendWeight((LogicAnimMixerNode)(_bodyBAnimMixerNode), (LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode), (LogicAnimMirrorPlayer)(_bodyAnimBStaticPlayer), (BreathPerformConfig)(_animBBreathPerformConfig), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStaticTransWeight), ((0)) != 0, ((0)) != 0);
				((LogicAnimMixerNode)(_bodyAnimMixerNode)).SetInputWeight((0), (1f - ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animABTransWeight));
				((LogicAnimMixerNode)(_bodyAnimMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animABTransWeight));
				((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).SetInputWeight((1), (0f));
			}
			else if (_showDebugStep)
			{
				float num = (float)_debugStep / (float)(_fullDebugStep - 1);
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).transA2B)
				{
					num = 1f - num;
				}
				((CharacterPerformGraph)(this)).UpdateBodyBreathBlendWeight((LogicAnimMixerNode)(_bodyAAnimMixerNode), (LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode), (LogicAnimMirrorPlayer)(_bodyAnimAStaticPlayer), (BreathPerformConfig)(_animABreathPerformConfig), (1f), ((1)) != 0, ((1)) != 0);
				((CharacterPerformGraph)(this)).UpdateBodyBreathBlendWeight((LogicAnimMixerNode)(_bodyBAnimMixerNode), (LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode), (LogicAnimMirrorPlayer)(_bodyAnimBStaticPlayer), (BreathPerformConfig)(_animBBreathPerformConfig), (1f), ((1)) != 0, ((1)) != 0);
				((LogicAnimMixerNode)(_bodyAnimMixerNode)).SetInputWeight((0), (1f - num));
				((LogicAnimMixerNode)(_bodyAnimMixerNode)).SetInputWeight((1), (num));
				((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).SetInputWeight((1), (1f));
			}
			else
			{
				((CharacterPerformGraph)(this)).UpdateBodyBreathBlendWeight((LogicAnimMixerNode)(_bodyAAnimMixerNode), (LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode), (LogicAnimMirrorPlayer)(_bodyAnimAStaticPlayer), (BreathPerformConfig)(_animABreathPerformConfig), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStaticTransWeight), ((0)) != 0, ((0)) != 0);
				((CharacterPerformGraph)(this)).UpdateBodyBreathBlendWeight((LogicAnimMixerNode)(_bodyBAnimMixerNode), (LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode), (LogicAnimMirrorPlayer)(_bodyAnimBStaticPlayer), (BreathPerformConfig)(_animBBreathPerformConfig), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStaticTransWeight), ((0)) != 0, ((0)) != 0);
				((LogicAnimMixerNode)(_bodyAnimMixerNode)).SetInputWeight((0), (1f - ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animABTransWeight));
				((LogicAnimMixerNode)(_bodyAnimMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animABTransWeight));
				((LogicAnimLayerMixerNode)(_reactiveAnimWithDebugLayerMixerNode)).SetInputWeight((1), (1f));
			}
			((LogicAnimMixerNode)(_eyebrowBlendShapeAnimMixerNode)).SetInputWeight((0), (1f - ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animABTransWeight));
			((LogicAnimMixerNode)(_eyebrowBlendShapeAnimMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animABTransWeight));
			((LogicAnimMixerNode)(_eyesBlendShapeAnimMixerNode)).SetInputWeight((0), (1f - ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animABTransWeight));
			((LogicAnimMixerNode)(_eyesBlendShapeAnimMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animABTransWeight));
			((LogicAnimMixerNode)(_mouthBlendShapeAnimMixerNode)).SetInputWeight((0), (1f - ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animABTransWeight));
			((LogicAnimMixerNode)(_mouthBlendShapeAnimMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animABTransWeight));
			((LogicAnimLayerMixerNode)(_eyebrowBlendShapeSetMaskLayerMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).weightLerpAB));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).weightLerpAB));
			((LogicAnimLayerMixerNode)(_mouthBlendShapeSetMaskLayerMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).weightLerpAB));
			if (_useFaceBone)
			{
				((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((0), (1f));
				((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((1), (1f));
				((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((2), (1f));
				((LogicAnimLayerMixerNode)(_eyebrowBoneSetMaskLayerMixerNode)).SetInputWeight((0), ((1f - ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animABTransWeight) * ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).weightLerpAB));
				((LogicAnimLayerMixerNode)(_eyebrowBoneSetMaskLayerMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animABTransWeight * ((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).weightLerpAB));
				((LogicAnimLayerMixerNode)(_eyesBoneSetMaskLayerMixerNode)).SetInputWeight((0), ((1f - ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animABTransWeight) * ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).weightLerpAB));
				((LogicAnimLayerMixerNode)(_eyesBoneSetMaskLayerMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animABTransWeight * ((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).weightLerpAB));
				((LogicAnimLayerMixerNode)(_mouthBoneSetMaskLayerMixerNode)).SetInputWeight((0), ((1f - ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animABTransWeight) * ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).weightLerpAB));
				((LogicAnimLayerMixerNode)(_mouthBoneSetMaskLayerMixerNode)).SetInputWeight((1), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animABTransWeight * ((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).weightLerpAB));
			}
			else
			{
				((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((0), (0f));
				((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((1), (0f));
				((LogicAnimLayerMixerNode)(_faceBoneLayerMixerNode)).SetInputWeight((2), (0f));
			}
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((3), (StoryFlowBlendCurve.Evaluate((BlendType)(1), (_eyesBlinkAnimLayerWeight))));
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((2), (StoryFlowBlendCurve.Evaluate((BlendType)(1), (_eyesCloseAnimLayerWeight))));
			((CharacterPerformGraph)(this)).UpdateGlobalHandOverwriteWeight();
		}

		private void InitEyesBlinkState()
		{
			_eyesBlinkDurationTime = 0f;
			_eyesBlinkInFinish = false;
			_eyesBlinkOutFinish = false;
			_eyesTransExecuteOnce = false;
		}

		private void InitEyesCloseState()
		{
			_eyesCloseDurationTime = 0f;
			_eyesCloseInFinish = false;
			_eyesCloseOutFinish = false;
			_eyesCloseHoldTimeControlByEvent = true;
		}

		private void UpdateEyesBlinkState(float deltaTime)
		{
			if (_lastBlinkConfig.eyesOverwriteConfig.useEyesOverwriteAnim)
			{
				_eyesBlinkDurationTime += deltaTime;
				_eyesBlinkAnimLayerWeight = CharacterPerformGraph.EvaluateEyesOverwriteWeight((_eyesBlinkDurationTime), (_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime), (_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime), (_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendOutTime));
				if (_eyesBlinkDurationTime > _lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime)
				{
					_eyesBlinkInFinish = true;
				}
				if (_eyesBlinkDurationTime > _lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime + _lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime + _lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendOutTime)
				{
					_eyesBlinkOutFinish = true;
				}
			}
		}

		private void UpdateEyesCloseState(float deltaTime)
		{
			if (_lastEyesCloseConfig.eyesOverwriteConfig.useEyesOverwriteAnim)
			{
				if (!_eyesCloseHoldTimeControlByEvent || !(_eyesCloseDurationTime >= _lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime))
				{
					_eyesCloseDurationTime += deltaTime;
				}
				_eyesCloseAnimLayerWeight = CharacterPerformGraph.EvaluateEyesOverwriteWeight((_eyesCloseDurationTime), (_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime), (_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime), (_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendOutTime));
				if (_eyesCloseDurationTime > _lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime)
				{
					_eyesCloseInFinish = true;
				}
				if (_eyesCloseDurationTime > _lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime + _lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime + _lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendOutTime)
				{
					_eyesCloseOutFinish = true;
				}
			}
		}

		private static float EvaluateEyesOverwriteWeight(float time, float blendIn, float hold, float blendOut)
		{
			if (blendIn > 0f && time <= blendIn)
			{
				return Mathf.Clamp((time / blendIn), (0f), (1f));
			}
			if (time <= blendIn + hold)
			{
				return 1f;
			}
			if (!(blendOut > 0f))
			{
				return 0f;
			}
			return Mathf.Clamp((1f - (time - blendIn - hold) / blendOut), (0f), (1f));
		}

		public void BodyTransAnim(BodyPerformConfig bodyConfig, MasterPlayMode masterPlayMode, bool evaluateImmediately)
		{
			if (!(UnityEngine.Object)(bodyConfig.bodyPerformConfig.animationClip) == (UnityEngine.Object)(null))
			{
				_masterPlayMode = masterPlayMode;
				bodyConfig.bodyPerformConfig.startCutTime = Mathf.Clamp((bodyConfig.bodyPerformConfig.startCutTime), (0f), (((AnimationClip)(bodyConfig.bodyPerformConfig.animationClip)).length - 1E-06f));
				bodyConfig.bodyPerformConfig.endCutTime = Mathf.Clamp((bodyConfig.bodyPerformConfig.endCutTime), (bodyConfig.bodyPerformConfig.startCutTime), (((AnimationClip)(bodyConfig.bodyPerformConfig.animationClip)).length - 1E-06f));
				if ((UnityEngine.Object)(bodyConfig.breathPerformConfig.breathAvatarMask) == (UnityEngine.Object)(null) && (UnityEngine.Object)(((CharacterPerformGraph)(this)).Config) != (UnityEngine.Object)(null))
				{
					bodyConfig.breathPerformConfig.breathAvatarMask = ((CharacterPerformGraph)(this)).Config.noHandBreathMask;
				}
				switch (bodyConfig.bodyPerformConfig.playingMode)
				{
				case PlayingMode.EndStop:
				case PlayingMode.Loop:
					((CharacterPerformGraph)(this)).StopBodyCoroutine();
					((CharacterPerformGraph)(this)).ExecuteBodyTrans((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)_masterPlayMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
					break;
				case PlayingMode.BlendLoop:
					((CharacterPerformGraph)(this)).StopBodyCoroutine();
					((CharacterPerformGraph)(this)).BodyBlendLoopPlay((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)_masterPlayMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0, (BlendType)((int)bodyConfig.bodyPerformConfig.transABBlendType), (Mathf.Clamp((bodyConfig.bodyPerformConfig.transABFullTime), (0f), (bodyConfig.bodyPerformConfig.endCutTime - bodyConfig.bodyPerformConfig.startCutTime))));
					break;
				case PlayingMode.StartThenLoop:
					((CharacterPerformGraph)(this)).StopBodyCoroutine();
					((CharacterPerformGraph)(this)).BodyStartThenLoopPlay((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)_masterPlayMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0, (BlendType)((int)bodyConfig.bodyPerformConfig.transABBlendType), (Mathf.Clamp((bodyConfig.bodyPerformConfig.transABFullTime), (0f), (bodyConfig.bodyPerformConfig.endCutTime - bodyConfig.bodyPerformConfig.startThenLoopMidTime))));
					break;
				}
			}
		}

		public void PrepareDelayBodyTrans(BodyPerformConfig bodyConfig)
		{
			if (!(UnityEngine.Object)(bodyConfig.bodyPerformConfig.animationClip) == (UnityEngine.Object)(null))
			{
				((CharacterPerformGraph)(this)).StopBodyCoroutine();
			}
		}

		private void StopBodyCoroutine()
		{
			if (_bodyBlendLoopCoroutine != null)
			{
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_bodyBlendLoopCoroutine));
				_bodyBlendLoopCoroutine = null;
			}
			if (_bodyStartThenLoopCoroutine != null)
			{
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_bodyStartThenLoopCoroutine));
				_bodyStartThenLoopCoroutine = null;
			}
		}

		private void BodyBlendLoopPlay(BodyPerformConfig bodyConfig, MasterPlayMode reactiveMode, bool evaluateImmediately, BlendType loopBlendType, float loopBlendTime)
		{
			_bodyBlendLoopCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((CharacterPerformGraph)(this)).BodyBlendLoopTrigger((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0, (BlendType)((int)loopBlendType), (loopBlendTime))));
		}

		private void BodyStartThenLoopPlay(BodyPerformConfig bodyConfig, MasterPlayMode reactiveMode, bool evaluateImmediately, BlendType loopBlendType, float loopBlendTime)
		{
			_bodyStartThenLoopCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((CharacterPerformGraph)(this)).BodyStartThenLoopTrigger((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0, (BlendType)((int)loopBlendType), (loopBlendTime))));
		}

		private static float GetBodyLoopWaitTime(BodyPerformConfig bodyConfig, float loopBlendTime)
		{
			float num = bodyConfig.bodyPerformConfig.endCutTime - bodyConfig.bodyPerformConfig.startCutTime;
			return Mathf.Clamp((num - loopBlendTime), (0f), (num));
		}

		private IEnumerator WaitForAnimTime(float duration)
		{
			float elapsed = 0f;
			do
			{
				yield return null;
				if (!((LogicPerformGraphBase)(this)).IsDormant)
				{
					elapsed += StoryFlowAnimCore.StoryDeltaTime;
				}
			}
			while (elapsed < duration || ((LogicPerformGraphBase)(this)).IsDormant);
		}

		private IEnumerator BodyBlendLoopTrigger(BodyPerformConfig bodyConfig, MasterPlayMode reactiveMode, bool evaluateImmediately, BlendType loopBlendType, float loopBlendTime)
		{
			((CharacterPerformGraph)(this)).ExecuteBodyTrans((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
			bodyConfig.bodyPerformConfig.transABBlendType = loopBlendType;
			bodyConfig.bodyPerformConfig.transABFullTime = loopBlendTime;
			while (true)
			{
				yield return ((CharacterPerformGraph)(this)).WaitForAnimTime((CharacterPerformGraph.GetBodyLoopWaitTime((BodyPerformConfig)(bodyConfig), (loopBlendTime))));
				((CharacterPerformGraph)(this)).ExecuteBodyTrans((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((0)) != 0);
			}
		}

		private IEnumerator BodyStartThenLoopTrigger(BodyPerformConfig bodyConfig, MasterPlayMode reactiveMode, bool evaluateImmediately, BlendType loopBlendType, float loopBlendTime)
		{
			((CharacterPerformGraph)(this)).ExecuteBodyTrans((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
			yield return ((CharacterPerformGraph)(this)).WaitForAnimTime((CharacterPerformGraph.GetBodyLoopWaitTime((BodyPerformConfig)(bodyConfig), (loopBlendTime))));
			bodyConfig.bodyPerformConfig.startCutTime = bodyConfig.bodyPerformConfig.startThenLoopMidTime;
			bodyConfig.bodyPerformConfig.transABBlendType = loopBlendType;
			bodyConfig.bodyPerformConfig.transABFullTime = loopBlendTime;
			while (true)
			{
				((CharacterPerformGraph)(this)).ExecuteBodyTrans((BodyPerformConfig)(bodyConfig), (MasterPlayMode)((int)reactiveMode), ((0)) != 0);
				yield return ((CharacterPerformGraph)(this)).WaitForAnimTime((CharacterPerformGraph.GetBodyLoopWaitTime((BodyPerformConfig)(bodyConfig), (loopBlendTime))));
			}
		}

		private void ExecuteBodyTrans(BodyPerformConfig bodyConfig, MasterPlayMode reactiveMode, bool evaluateImmediately)
		{
			evaluateImmediately = ((CharacterPerformGraph)(this)).ReactiveJustInit & evaluateImmediately;
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				((CharacterPerformGraph)(this)).MarkFirstActionHardCutUsed();
				bodyConfig.bodyPerformConfig.transABFullTime = 0f;
				ReactiveAnimTransUnit bodyAnimTransUnit = _bodyAnimTransUnit;
				if (bodyAnimTransUnit != null)
				{
					((ReactiveAnimTransUnit)(bodyAnimTransUnit)).ResetTransUnit();
				}
			}
			switch (reactiveMode)
			{
			case MasterPlayMode.Reactive:
				bodyConfig.bodyPerformConfig.weight = 0f;
				break;
			case MasterPlayMode.ReactiveCinema:
				bodyConfig.bodyPerformConfig.weight = 1f;
				break;
			case MasterPlayMode.Cinema:
				bodyConfig.bodyPerformConfig.weight = 1f;
				break;
			}
			if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimA)
			{
				((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).Trans((PerformConfigMeta)(bodyConfig.bodyPerformConfig));
				((StoryBodyRootMotionDriver)(((CharacterPerformGraph)(this)).BodyRootMotionDriver)).OnBodyTrans((0), (StoryBodyRootMotionData)(bodyConfig.rootMotion), (PerformConfigMeta)(bodyConfig.bodyPerformConfig));
				((CharacterPerformGraph)(this)).LoadBreathPerformA((BreathPerformConfig)(bodyConfig.breathPerformConfig));
				((CharacterPerformGraph)(this)).LoadBodyAnimA();
				((CharacterPerformGraph)(this)).ApplyBodyBoneMask((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode), (MasterPlayMode)((int)reactiveMode));
			}
			if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimB)
			{
				((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).Trans((PerformConfigMeta)(bodyConfig.bodyPerformConfig));
				((StoryBodyRootMotionDriver)(((CharacterPerformGraph)(this)).BodyRootMotionDriver)).OnBodyTrans((1), (StoryBodyRootMotionData)(bodyConfig.rootMotion), (PerformConfigMeta)(bodyConfig.bodyPerformConfig));
				((CharacterPerformGraph)(this)).LoadBreathPerformB((BreathPerformConfig)(bodyConfig.breathPerformConfig));
				((CharacterPerformGraph)(this)).LoadBodyAnimB();
				((CharacterPerformGraph)(this)).ApplyBodyBoneMask((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode), (MasterPlayMode)((int)reactiveMode));
			}
			((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
			if (evaluateImmediately)
			{
				((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RequestEvaluation();
			}
		}

		private void ApplyBodyBoneMask(LogicAnimLayerMixerNode bodyTrackMixer, MasterPlayMode reactiveMode)
		{
			if ((UnityEngine.Object)(_unfilteredBodyMask) == (UnityEngine.Object)(null))
			{
				AvatarMask avatarMask = new AvatarMask();
				((UnityEngine.Object)(avatarMask)).hideFlags = (HideFlags)(61);
				_unfilteredBodyMask = avatarMask;
			}
			AvatarMask avatarMask2 = ((reactiveMode == MasterPlayMode.Reactive && (UnityEngine.Object)(((CharacterPerformGraph)(this)).Config) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((CharacterPerformGraph)(this)).Config.bodyBoneMask) != (UnityEngine.Object)(null)) ? ((CharacterPerformGraph)(this)).Config.bodyBoneMask : _unfilteredBodyMask);
			if (!(UnityEngine.Object)(((LogicAnimLayerMixerNode)(bodyTrackMixer)).GetLayerAvatarMask((0))) == (UnityEngine.Object)(avatarMask2))
			{
				((LogicAnimLayerMixerNode)(bodyTrackMixer)).SetLayerAvatarMask((0), (AvatarMask)(avatarMask2));
				if ((bodyTrackMixer.LayerMixerPlayable).IsValid())
				{
					StoryFlowAnimFuncManager.SetLayerMixerLayerAvatarMask((bodyTrackMixer.LayerMixerPlayable), (0), (AvatarMask)(avatarMask2));
				}
			}
		}

		private void UpdateFaceAnimLayerWeight()
		{
			if (_bodyAnimTransUnit != null && _faceFullCharacterFaceAndLayeringBlendShapeMixerNode != null && ((LogicAnimBaseNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).IsValid())
			{
				float num = ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).weightA * (1f - ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animABTransWeight);
				float num2 = ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).weightB * ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animABTransWeight;
				((LogicAnimMixerNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).SetInputWeight((0), (num));
				((LogicAnimMixerNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).SetInputWeight((1), (num2));
				((LogicAnimMixerNode)(_faceFullCharacterFaceAndLayeringBlendShapeMixerNode)).SetInputWeight((2), (1f - (num + num2)));
			}
		}

		public void EyebrowTransAnim(EyebrowPerformConfig eyebrowConfig)
		{
			if (!(UnityEngine.Object)(eyebrowConfig.eyebrowPerformConfig.animationClip) == (UnityEngine.Object)(null))
			{
				_lastEyebrowConfig = eyebrowConfig;
				_lastEyebrowConfig.eyebrowPerformConfig.startCutTime = Mathf.Clamp((_lastEyebrowConfig.eyebrowPerformConfig.startCutTime), (0f), (((AnimationClip)(_lastEyebrowConfig.eyebrowPerformConfig.animationClip)).length - 1E-06f));
				_lastEyebrowConfig.eyebrowPerformConfig.endCutTime = Mathf.Clamp((_lastEyebrowConfig.eyebrowPerformConfig.endCutTime), (_lastEyebrowConfig.eyebrowPerformConfig.startCutTime), (((AnimationClip)(_lastEyebrowConfig.eyebrowPerformConfig.animationClip)).length - 1E-06f));
				((CharacterPerformGraph)(this)).ExecuteEyebrowTrans((EyebrowPerformConfig)(_lastEyebrowConfig));
			}
		}

		public void EyesTransAnim(EyesPerformConfig eyesConfig, bool useBlink)
		{
			if (!(UnityEngine.Object)(eyesConfig.eyesPerformConfig.animationClip) == (UnityEngine.Object)(null))
			{
				_lastEyesConfig = eyesConfig;
				_lastEyesConfig.eyesPerformConfig.startCutTime = Mathf.Clamp((_lastEyesConfig.eyesPerformConfig.startCutTime), (0f), (((AnimationClip)(_lastEyesConfig.eyesPerformConfig.animationClip)).length - 1E-06f));
				_lastEyesConfig.eyesPerformConfig.endCutTime = Mathf.Clamp((_lastEyesConfig.eyesPerformConfig.endCutTime), (_lastEyesConfig.eyesPerformConfig.startCutTime), (((AnimationClip)(_lastEyesConfig.eyesPerformConfig.animationClip)).length - 1E-06f));
				if (useBlink)
				{
					_lastEyesConfig.eyesPerformConfig.transABFullTime = 0f;
					_lastEyesConfig.eyesPerformConfig.transABBlendType = BlendType.Linear;
					_readyEyesTrans = true;
				}
				else
				{
					((CharacterPerformGraph)(this)).ExecuteEyesTrans((EyesPerformConfig)(_lastEyesConfig));
					_readyEyesTrans = false;
				}
			}
		}

		public void MouthTransAnim(MouthPerformConfig mouthConfig)
		{
			if ((UnityEngine.Object)(mouthConfig.mouthPerformConfig.animationClip) == (UnityEngine.Object)(null))
			{
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" MouthTransAnim: animationClip is null, mouth trans skipped"))), ((1)) != 0);
				return;
			}
			_lastMouthConfig = mouthConfig;
			_lastMouthConfig.mouthPerformConfig.startCutTime = Mathf.Clamp((_lastMouthConfig.mouthPerformConfig.startCutTime), (0f), (((AnimationClip)(_lastMouthConfig.mouthPerformConfig.animationClip)).length - 1E-06f));
			_lastMouthConfig.mouthPerformConfig.endCutTime = Mathf.Clamp((_lastMouthConfig.mouthPerformConfig.endCutTime), (_lastMouthConfig.mouthPerformConfig.startCutTime), (((AnimationClip)(_lastMouthConfig.mouthPerformConfig.animationClip)).length - 1E-06f));
			((CharacterPerformGraph)(this)).ExecuteMouthTrans((MouthPerformConfig)(_lastMouthConfig));
		}

		private void ExecuteEyebrowTrans(EyebrowPerformConfig eyebrowConfig)
		{
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				eyebrowConfig.eyebrowPerformConfig.transABFullTime = 0f;
				((CharacterPerformGraph)(this)).MarkFirstActionHardCutUsed();
				ReactiveAnimTransUnit eyebrowAnimTransUnit = _eyebrowAnimTransUnit;
				if (eyebrowAnimTransUnit != null)
				{
					((ReactiveAnimTransUnit)(eyebrowAnimTransUnit)).ResetTransUnit();
				}
			}
			eyebrowConfig.eyebrowPerformConfig.loop = eyebrowConfig.eyebrowPerformConfig.playingMode == PlayingMode.Loop;
			if (!((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).inAnimA)
			{
				((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).Trans((PerformConfigMeta)(eyebrowConfig.eyebrowPerformConfig));
				((CharacterPerformGraph)(this)).LoadEyebrowAnimA();
			}
			if (!((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).inAnimB)
			{
				((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).Trans((PerformConfigMeta)(eyebrowConfig.eyebrowPerformConfig));
				((CharacterPerformGraph)(this)).LoadEyebrowAnimB();
			}
		}

		private void ExecuteEyesTrans(EyesPerformConfig eyesConfig)
		{
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				eyesConfig.eyesPerformConfig.transABFullTime = 0f;
				((CharacterPerformGraph)(this)).MarkFirstActionHardCutUsed();
				ReactiveAnimTransUnit eyesAnimTransUnit = _eyesAnimTransUnit;
				if (eyesAnimTransUnit != null)
				{
					((ReactiveAnimTransUnit)(eyesAnimTransUnit)).ResetTransUnit();
				}
			}
			eyesConfig.eyesPerformConfig.loop = eyesConfig.eyesPerformConfig.playingMode == PlayingMode.Loop;
			if (!((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).inAnimA)
			{
				((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).Trans((PerformConfigMeta)(eyesConfig.eyesPerformConfig));
				((CharacterPerformGraph)(this)).LoadEyesAnimA();
			}
			if (!((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).inAnimB)
			{
				((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).Trans((PerformConfigMeta)(eyesConfig.eyesPerformConfig));
				((CharacterPerformGraph)(this)).LoadEyesAnimB();
			}
		}

		private void ExecuteMouthTrans(MouthPerformConfig mouthConfig)
		{
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				mouthConfig.mouthPerformConfig.transABFullTime = 0f;
				((CharacterPerformGraph)(this)).MarkFirstActionHardCutUsed();
				ReactiveAnimTransUnit mouthAnimTransUnit = _mouthAnimTransUnit;
				if (mouthAnimTransUnit != null)
				{
					((ReactiveAnimTransUnit)(mouthAnimTransUnit)).ResetTransUnit();
				}
			}
			mouthConfig.mouthPerformConfig.loop = mouthConfig.mouthPerformConfig.playingMode == PlayingMode.Loop;
			if (!((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).inAnimA)
			{
				((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).Trans((PerformConfigMeta)(mouthConfig.mouthPerformConfig));
				((CharacterPerformGraph)(this)).LoadMouthAnimA();
			}
			if (!((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).inAnimB)
			{
				((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).Trans((PerformConfigMeta)(mouthConfig.mouthPerformConfig));
				((CharacterPerformGraph)(this)).LoadMouthAnimB();
			}
		}

		public bool TransMouthToBlank(out MouthPerformConfig prevMouthConfig)
		{
			if (!((CharacterPerformGraph)(this)).UseProgramCharacterAnim || (UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) == (UnityEngine.Object)(null) || (UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip) == (UnityEngine.Object)(null))
			{
				if (((CharacterPerformGraph)(this)).UseProgramCharacterAnim)
				{
					StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" TransMouthToBlank rejected: blankFaceAnimClip missing, keep animation mouth"))), ((1)) != 0);
				}
				prevMouthConfig = new MouthPerformConfig();
				return false;
			}
			MouthPerformConfig mouthPerformConfig = new MouthPerformConfig();
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip) != (UnityEngine.Object)(null))
			{
				mouthPerformConfig.mouthPerformConfig.animationClip = ((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip;
			}
			mouthPerformConfig.mouthPerformConfig.startCutTime = 0f;
			mouthPerformConfig.mouthPerformConfig.endCutTime = 3f;
			mouthPerformConfig.mouthPerformConfig.playingMode = PlayingMode.EndStop;
			mouthPerformConfig.mouthPerformConfig.transABBlendType = BlendType.EaseInOut;
			mouthPerformConfig.mouthPerformConfig.transABFullTime = 0.3f;
			mouthPerformConfig.mouthPerformConfig.weight = 1f;
			mouthPerformConfig.mouthPerformConfig.mirror = false;
			MouthPerformConfig lastMouthConfig = _lastMouthConfig;
			_lastMouthConfig = mouthPerformConfig;
			((CharacterPerformGraph)(this)).ExecuteMouthTrans((MouthPerformConfig)(_lastMouthConfig));
			prevMouthConfig = lastMouthConfig;
			return true;
		}

		public bool ExecuteBlink(EyesOverwritePerformConfig blinkConfig)
		{
			if (!((CharacterPerformGraph)(this)).UseProgramCharacterAnim)
			{
				return false;
			}
			if (blinkConfig == null || !blinkConfig.eyesOverwriteConfig.useEyesOverwriteAnim || blinkConfig.overwriteType == EyeOverwriteType.None)
			{
				return false;
			}
			_lastBlinkConfig = blinkConfig;
			if (_eyesBlinkAnimLayerWeight == 0f)
			{
				switch (_lastBlinkConfig.overwriteType)
				{
				case EyeOverwriteType.Custom:
					if ((UnityEngine.Object)(_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim) == (UnityEngine.Object)(null) && (UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
					{
						_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeClip;
					}
					break;
				case EyeOverwriteType.CompletelyClose:
					if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
					{
						_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeClip;
					}
					break;
				default:
					if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
					{
						_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeClip;
					}
					break;
				}
				if ((UnityEngine.Object)(_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim) != (UnityEngine.Object)(null))
				{
					_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime = Mathf.Clamp((_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime), (0f), (((AnimationClip)(_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim)).length));
					((CharacterPerformGraph)(this)).LoadEyesBlinkFrame();
					((CharacterPerformGraph)(this)).InitEyesBlinkState();
					return true;
				}
			}
			return false;
		}

		public bool ExecuteCloseEyes(EyesOverwritePerformConfig eyesCloseConfig)
		{
			if (!((CharacterPerformGraph)(this)).UseProgramCharacterAnim)
			{
				return false;
			}
			if (eyesCloseConfig == null || !eyesCloseConfig.eyesOverwriteConfig.useEyesOverwriteAnim || eyesCloseConfig.overwriteType == EyeOverwriteType.None)
			{
				return false;
			}
			_lastEyesCloseConfig = eyesCloseConfig;
			switch (_lastEyesCloseConfig.overwriteType)
			{
			case EyeOverwriteType.Custom:
				if ((UnityEngine.Object)(_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim) == (UnityEngine.Object)(null) && (UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
				{
					_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeClip;
				}
				break;
			case EyeOverwriteType.CompletelyClose:
				if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
				{
					_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeClip;
				}
				break;
			case EyeOverwriteType.HalfClose:
				if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
				{
					_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeHalfClip;
				}
				break;
			default:
				if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).FaceProfile) != (UnityEngine.Object)(null))
				{
					_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((CharacterPerformGraph)(this)).FaceProfile.defaultCloseEyeClip;
				}
				break;
			}
			if ((UnityEngine.Object)(_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim) != (UnityEngine.Object)(null))
			{
				_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime = Mathf.Clamp((_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime), (0f), (((AnimationClip)(_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim)).length));
				_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime = 0f;
				((CharacterPerformGraph)(this)).LoadEyesCloseFrame();
				((CharacterPerformGraph)(this)).InitEyesCloseState();
				return true;
			}
			return false;
		}

		public bool ExecuteOpenEye()
		{
			if (_lastEyesCloseConfig.eyesOverwriteConfig.useEyesOverwriteAnim)
			{
				_eyesCloseHoldTimeControlByEvent = false;
			}
			return true;
		}

		public void ClearProgramFaceState()
		{
			if (((CharacterPerformGraph)(this)).ReactiveLevelGraphIsValid())
			{
				_lastBlinkConfig.eyesOverwriteConfig.useEyesOverwriteAnim = false;
				_lastEyesCloseConfig.eyesOverwriteConfig.useEyesOverwriteAnim = false;
				((CharacterPerformGraph)(this)).InitEyesBlinkState();
				((CharacterPerformGraph)(this)).InitEyesCloseState();
				_eyesCloseHoldTimeControlByEvent = false;
				_eyesBlinkAnimLayerWeight = 0f;
				_eyesCloseAnimLayerWeight = 0f;
				((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((3), (StoryFlowBlendCurve.Evaluate((BlendType)(1), (_eyesBlinkAnimLayerWeight))));
				((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((2), (StoryFlowBlendCurve.Evaluate((BlendType)(1), (_eyesCloseAnimLayerWeight))));
			}
		}

		public void OverWriteLocalHand(bool overWriteRightHand, bool overWriteLeftHand, AnimationClip rightHandClip, AnimationClip leftHandClip)
		{
			if (!((CharacterPerformGraph)(this)).UseProgramCharacterAnim || _animALocalOverwriteLayerMixerNode == null || _animBLocalOverwriteLayerMixerNode == null)
			{
				return;
			}
			if (overWriteRightHand && (UnityEngine.Object)(rightHandClip) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).GetLayerAvatarMask((1))) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).GetLayerAvatarMask((1))) != (UnityEngine.Object)(null))
			{
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimA)
				{
					((CharacterPerformGraph)(this)).LoadAnimARightHand((AnimationClip)(rightHandClip));
					((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((1), (1f));
				}
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimB)
				{
					((CharacterPerformGraph)(this)).LoadAnimBRightHand((AnimationClip)(rightHandClip));
					((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((1), (1f));
				}
			}
			else
			{
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimA)
				{
					((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((1), (0f));
				}
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimB)
				{
					((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((1), (0f));
				}
			}
			if (overWriteLeftHand && (UnityEngine.Object)(leftHandClip) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).GetLayerAvatarMask((2))) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).GetLayerAvatarMask((2))) != (UnityEngine.Object)(null))
			{
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimA)
				{
					((CharacterPerformGraph)(this)).LoadAnimALeftHand((AnimationClip)(leftHandClip));
					((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((2), (1f));
				}
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimB)
				{
					((CharacterPerformGraph)(this)).LoadAnimBLeftHand((AnimationClip)(leftHandClip));
					((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((2), (1f));
				}
			}
			else
			{
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimA)
				{
					((LogicAnimLayerMixerNode)(_animALocalOverwriteLayerMixerNode)).SetInputWeight((2), (0f));
				}
				if (!((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).inAnimB)
				{
					((LogicAnimLayerMixerNode)(_animBLocalOverwriteLayerMixerNode)).SetInputWeight((2), (0f));
				}
			}
		}

		public void ClearGlobalHandOverwrite()
		{
			if (((CharacterPerformGraph)(this)).UseProgramCharacterAnim)
			{
				((CharacterPerformGraph)(this)).OverWriteRightGlobalHand(((0)) != 0, (SimplePerformConfigMeta)(null));
				((CharacterPerformGraph)(this)).OverWriteLeftGlobalHand(((0)) != 0, (SimplePerformConfigMeta)(null));
			}
		}

		public void OverWriteRightGlobalHand(bool overWriteRightHand, SimplePerformConfigMeta config)
		{
			if (((CharacterPerformGraph)(this)).UseProgramCharacterAnim && _globalOverwriteLayerMixerNode != null)
			{
				if (overWriteRightHand && (UnityEngine.Object)(((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).GetLayerAvatarMask((1))) != (UnityEngine.Object)(null) && config != null && (UnityEngine.Object)(config.animationClip) != (UnityEngine.Object)(null))
				{
					CharacterPerformGraph.LoadGlobalHand((SimpleAnimTransSubGraph)(_rightHandGlobalOverwriteGraph), (SimplePerformConfigMeta)(config), (_rightGlobalHandOverwriteWeight));
					_rightGlobalHandOverwriteTargetWeight = 1f;
					((CharacterPerformGraph)(this)).RestartRightHandOverWriteInterp((4f), (2f));
				}
				else
				{
					_rightGlobalHandOverwriteTargetWeight = 0f;
					((CharacterPerformGraph)(this)).RestartRightHandOverWriteInterp((4f), (2f));
				}
			}
		}

		public void OverWriteLeftGlobalHand(bool overWriteLeftHand, SimplePerformConfigMeta config)
		{
			if (((CharacterPerformGraph)(this)).UseProgramCharacterAnim && _globalOverwriteLayerMixerNode != null)
			{
				if (overWriteLeftHand && (UnityEngine.Object)(((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).GetLayerAvatarMask((2))) != (UnityEngine.Object)(null) && config != null && (UnityEngine.Object)(config.animationClip) != (UnityEngine.Object)(null))
				{
					CharacterPerformGraph.LoadGlobalHand((SimpleAnimTransSubGraph)(_leftHandGlobalOverwriteGraph), (SimplePerformConfigMeta)(config), (_leftGlobalHandOverwriteWeight));
					_leftGlobalHandOverwriteTargetWeight = 1f;
					((CharacterPerformGraph)(this)).RestartLeftHandOverWriteInterp((4f), (2f));
				}
				else
				{
					_leftGlobalHandOverwriteTargetWeight = 0f;
					((CharacterPerformGraph)(this)).RestartLeftHandOverWriteInterp((4f), (2f));
				}
			}
		}

		private IEnumerator RightHandOverWriteWeightInterp(float blendInSpeed, float blendOutSpeed)
		{
			while (true)
			{
				yield return new WaitForEndOfFrame();
				if (!((LogicPerformGraphBase)(this)).IsDormant)
				{
					bool flag = _rightGlobalHandOverwriteTargetWeight - _rightGlobalHandOverwriteWeight > 0f;
					_rightGlobalHandOverwriteWeight += (flag ? blendInSpeed : (0f - blendOutSpeed)) * StoryFlowAnimCore.StoryDeltaTime;
					if (flag && _rightGlobalHandOverwriteWeight >= _rightGlobalHandOverwriteTargetWeight)
					{
						_rightGlobalHandOverwriteWeight = _rightGlobalHandOverwriteTargetWeight;
						yield break;
					}
					if (!flag && _rightGlobalHandOverwriteWeight <= _rightGlobalHandOverwriteTargetWeight)
					{
						break;
					}
				}
			}
			_rightGlobalHandOverwriteWeight = _rightGlobalHandOverwriteTargetWeight;
		}

		private void RestartRightHandOverWriteInterp(float blendInSpeed = 4f, float blendOutSpeed = 2f)
		{
			if (_rightGlobalHandOverwriteCoroutine != null)
			{
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_rightGlobalHandOverwriteCoroutine));
			}
			_rightGlobalHandOverwriteCoroutine = null;
			if (!((Behaviour)(this)).isActiveAndEnabled)
			{
				_rightGlobalHandOverwriteWeight = _rightGlobalHandOverwriteTargetWeight;
				((CharacterPerformGraph)(this)).UpdateGlobalHandOverwriteWeight();
			}
			else
			{
				_rightGlobalHandOverwriteCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((CharacterPerformGraph)(this)).RightHandOverWriteWeightInterp((blendInSpeed), (blendOutSpeed))));
			}
		}

		private IEnumerator LeftHandOverWriteWeightInterp(float blendInSpeed, float blendOutSpeed)
		{
			while (true)
			{
				yield return new WaitForEndOfFrame();
				if (!((LogicPerformGraphBase)(this)).IsDormant)
				{
					bool flag = _leftGlobalHandOverwriteTargetWeight > _leftGlobalHandOverwriteWeight;
					_leftGlobalHandOverwriteWeight += (flag ? blendInSpeed : (0f - blendOutSpeed)) * StoryFlowAnimCore.StoryDeltaTime;
					if (flag && _leftGlobalHandOverwriteWeight >= _leftGlobalHandOverwriteTargetWeight)
					{
						_leftGlobalHandOverwriteWeight = _leftGlobalHandOverwriteTargetWeight;
						yield break;
					}
					if (!flag && _leftGlobalHandOverwriteWeight <= _leftGlobalHandOverwriteTargetWeight)
					{
						break;
					}
				}
			}
			_leftGlobalHandOverwriteWeight = _leftGlobalHandOverwriteTargetWeight;
		}

		private void RestartLeftHandOverWriteInterp(float blendInSpeed = 4f, float blendOutSpeed = 2f)
		{
			if (_leftGlobalHandOverwriteCoroutine != null)
			{
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_leftGlobalHandOverwriteCoroutine));
			}
			_leftGlobalHandOverwriteCoroutine = null;
			if (!((Behaviour)(this)).isActiveAndEnabled)
			{
				_leftGlobalHandOverwriteWeight = _leftGlobalHandOverwriteTargetWeight;
				((CharacterPerformGraph)(this)).UpdateGlobalHandOverwriteWeight();
			}
			else
			{
				_leftGlobalHandOverwriteCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((CharacterPerformGraph)(this)).LeftHandOverWriteWeightInterp((blendInSpeed), (blendOutSpeed))));
			}
		}

		private void UpdateGlobalHandOverwriteWeight()
		{
			if (_globalOverwriteLayerMixerNode != null)
			{
				((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetInputWeight((1), (_rightGlobalHandOverwriteWeight));
				((LogicAnimLayerMixerNode)(_globalOverwriteLayerMixerNode)).SetInputWeight((2), (_leftGlobalHandOverwriteWeight));
			}
		}

		private void LoadConfigClips()
		{
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_debugMaskAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).Config.defaultStandIdleClip));
			((LogicAnimPlayNode)(_debugMaskAnimNode)).SetTime((0f));
			((LogicAnimPlayNode)(_debugMaskAnimNode)).Pause();
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_faceBlendShapeLayerMaskAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.faceBSLayerMask));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_faceBoneLayerMaskAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.faceBoneLayerMask));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_faceBlankAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.faceBSBoneBlankClip));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_eyebrowBlendShapeMaskAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.eyebrowMaskAnimClip));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_eyesBlendShapeMaskAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.eyesMaskAnimClip));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_mouthBlendShapeMaskAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.mouthMaskAnimClip));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_eyebrowBlendShapeBlankFaceAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_eyesBlendShapeBlankFaceAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip));
			CharacterPerformGraph.SetConfigClip((LogicAnimPlayNode)(_mouthBlendShapeBlankFaceAnimNode), (AnimationClip)(((CharacterPerformGraph)(this)).FaceProfile.blankFaceAnimClip));
		}

		private static void SetConfigClip(LogicAnimPlayNode node, AnimationClip clip)
		{
			if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(node)).SetAnimationClip((AnimationClip)(clip));
			}
			else
			{
				((LogicAnimPlayNode)(node)).ClearAnimationClip();
			}
		}

		private void LoadEyesBlinkFrame()
		{
			((LogicAnimPlayNode)(_eyesBlinkFrameAnimNode)).SetAnimationClip((AnimationClip)(_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnim));
			((LogicAnimPlayNode)(_eyesBlinkFrameAnimNode)).SetTime((_lastBlinkConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime));
			((LogicAnimPlayNode)(_eyesBlinkFrameAnimNode)).Pause();
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((3), (0f));
		}

		private void LoadEyesCloseFrame()
		{
			((LogicAnimPlayNode)(_eyesCloseFrameAnimNode)).SetAnimationClip((AnimationClip)(_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnim));
			((LogicAnimPlayNode)(_eyesCloseFrameAnimNode)).SetTime((_lastEyesCloseConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime));
			((LogicAnimPlayNode)(_eyesCloseFrameAnimNode)).Pause();
			((LogicAnimLayerMixerNode)(_eyesBlendShapeSetMaskLayerMixerNode)).SetInputWeight((2), (0f));
		}

		private void LoadBodyStaticControllerForBreath(LogicAnimMirrorPlayer player, AnimationClip clip, float startTime, float endTime, bool mirror, BreathPerformConfig breathConfig)
		{
			if (player != null && !(UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
			{
				if (breathConfig != null && breathConfig.breathAdditiveMode == BreathAdditiveMode.StaticPoseTransition)
				{
					((LogicAnimMirrorPlayer)(player)).SetAnimationClip((AnimationClip)(clip), (endTime), (endTime), ((0)) != 0, ((mirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(player)).SetTime((endTime));
					((LogicAnimMirrorPlayer)(player)).Pause();
				}
				else
				{
					((LogicAnimMirrorPlayer)(player)).SetAnimationClip((AnimationClip)(clip), (startTime), (endTime), ((0)) != 0, ((mirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(player)).Play();
				}
			}
		}

		private void LoadBodyAnimA()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip) != (UnityEngine.Object)(null))
			{
				if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.EndStop)
				{
					((LogicAnimMirrorPlayer)(_bodyAnimAPlayingPlayer)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0, ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimAMirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimAPlayingPlayer)).Play();
					((CharacterPerformGraph)(this)).LoadBodyStaticControllerForBreath((LogicAnimMirrorPlayer)(_bodyAnimAStaticPlayer), (AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimAMirror ? ((byte)1) : ((byte)0))) != 0, (BreathPerformConfig)(_animABreathPerformConfig));
					((LogicAnimPlayNode)(_faceFullCharacterFaceABlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((0)) != 0);
					((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetInputWeight((0), (1f));
					((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetInputWeight((1), (0f));
				}
				else if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.Loop)
				{
					((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((1)) != 0, ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimAMirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).SetLoop(((1)) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).Play();
					((LogicAnimPlayNode)(_faceFullCharacterFaceABlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((1)) != 0);
					((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetInputWeight((0), (0f));
					((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetInputWeight((1), (1f));
				}
				else if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.BlendLoop || ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.StartThenLoop)
				{
					((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((0)) != 0, ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimAMirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).SetLoop(((0)) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimALoopPlayer)).Play();
					((LogicAnimPlayNode)(_faceFullCharacterFaceABlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEndTime), ((0)) != 0);
					((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetInputWeight((0), (0f));
					((LogicAnimMixerNode)(_bodyASwitchEndStopAndLoopMixerNode)).SetInputWeight((1), (1f));
				}
				((CharacterPerformGraph)(this)).RegisterBodyAnimEvents((LogicAnimMirrorPlayer)((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.EndStop) ? _bodyAnimAPlayingPlayer : _bodyAnimALoopPlayer), (List<BodyAnimEventItem>)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animAEvents), (new LogicAnimMirrorPlayer[4] { _bodyAnimAStaticPlayer, _bodyAnimBPlayingPlayer, _bodyAnimBStaticPlayer, _bodyAnimBLoopPlayer }));
			}
		}

		private void LoadBodyAnimB()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip) != (UnityEngine.Object)(null))
			{
				if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.EndStop)
				{
					((LogicAnimMirrorPlayer)(_bodyAnimBPlayingPlayer)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0, ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimBMirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimBPlayingPlayer)).Play();
					((CharacterPerformGraph)(this)).LoadBodyStaticControllerForBreath((LogicAnimMirrorPlayer)(_bodyAnimBStaticPlayer), (AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimBMirror ? ((byte)1) : ((byte)0))) != 0, (BreathPerformConfig)(_animBBreathPerformConfig));
					((LogicAnimPlayNode)(_faceFullCharacterFaceBBlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((0)) != 0);
					((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetInputWeight((0), (1f));
					((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetInputWeight((1), (0f));
				}
				else if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.Loop)
				{
					((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((1)) != 0, ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimBMirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).SetLoop(((1)) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).Play();
					((LogicAnimPlayNode)(_faceFullCharacterFaceBBlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((1)) != 0);
					((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetInputWeight((0), (0f));
					((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetInputWeight((1), (1f));
				}
				else if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.BlendLoop || ((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.StartThenLoop)
				{
					((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((0)) != 0, ((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).AnimBMirror ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).SetLoop(((0)) != 0);
					((LogicAnimMirrorPlayer)(_bodyAnimBLoopPlayer)).Play();
					((LogicAnimPlayNode)(_faceFullCharacterFaceBBlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEndTime), ((0)) != 0);
					((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetInputWeight((0), (0f));
					((LogicAnimMixerNode)(_bodyBSwitchEndStopAndLoopMixerNode)).SetInputWeight((1), (1f));
				}
				((CharacterPerformGraph)(this)).RegisterBodyAnimEvents((LogicAnimMirrorPlayer)((((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).playingMode == PlayingMode.EndStop) ? _bodyAnimBPlayingPlayer : _bodyAnimBLoopPlayer), (List<BodyAnimEventItem>)(((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).animBEvents), (new LogicAnimMirrorPlayer[4] { _bodyAnimBStaticPlayer, _bodyAnimAPlayingPlayer, _bodyAnimAStaticPlayer, _bodyAnimALoopPlayer }));
			}
		}

		private void RegisterBodyAnimEvents(LogicAnimMirrorPlayer primaryPlayer, List<BodyAnimEventItem> events, params LogicAnimMirrorPlayer[] excludedPlayers)
		{
			foreach (LogicAnimMirrorPlayer obj in excludedPlayers)
			{
				if (obj != null)
				{
					((LogicAnimMirrorPlayer)(obj)).ClearLogicEvent();
				}
			}
			if (events == null || events.Count == 0)
			{
				return;
			}
			for (int j = 0; j < events.Count; j++)
			{
				BodyAnimEventItem bodyAnimEventItem = events[j];
				if (bodyAnimEventItem == null || bodyAnimEventItem.triggerTimes == null || bodyAnimEventItem.triggerTimes.Count == 0)
				{
					continue;
				}
				BodyAnimEventType eventType = bodyAnimEventItem.eventType;
				if (primaryPlayer != null)
				{
					((LogicAnimMirrorPlayer)(primaryPlayer)).AddLogicEvent((Action)((Action)(() =>
					{
						((CharacterPerformGraph)(this)).DispatchBodyAnimEvent((BodyAnimEventType)((int)eventType));
					})), (List<float>)(bodyAnimEventItem.triggerTimes));
				}
			}
		}

		private void DispatchBodyAnimEvent(BodyAnimEventType eventType)
		{
			if (eventType == BodyAnimEventType.LookAtCorrection)
			{
				if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).LookAtManagerInst) == (UnityEngine.Object)(null))
				{
					((CharacterPerformGraph)(this)).LookAtManagerInst = (LookAtManager)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<LookAtManager>());
				}
				LookAtManager lookAtManager = ((CharacterPerformGraph)(this)).LookAtManagerInst;
				if ((object)lookAtManager != null)
				{
					((LookAtManager)(lookAtManager)).RecaptureReferencePose();
				}
			}
		}

		private void LoadEyebrowAnimA()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_eyebrowABlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyebrowABlendShapeAnimNode)).Play();
				((LogicAnimPlayNode)(_eyebrowABoneAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyebrowABoneAnimNode)).Play();
			}
		}

		private void LoadEyebrowAnimB()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_eyebrowBBlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyebrowBBlendShapeAnimNode)).Play();
				((LogicAnimPlayNode)(_eyebrowBBoneAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyebrowBBoneAnimNode)).Play();
			}
		}

		private void LoadEyesAnimA()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_eyesABlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyesABlendShapeAnimNode)).Play();
				((LogicAnimPlayNode)(_eyesABoneAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyesABoneAnimNode)).Play();
			}
		}

		private void LoadEyesAnimB()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_eyesBBlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyesBBlendShapeAnimNode)).Play();
				((LogicAnimPlayNode)(_eyesBBoneAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_eyesBBoneAnimNode)).Play();
			}
		}

		private void LoadMouthAnimA()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_mouthABlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_mouthABlendShapeAnimNode)).Play();
				((LogicAnimPlayNode)(_mouthABoneAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAClip), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAStartTime), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animAEndTime), ((((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_mouthABoneAnimNode)).Play();
			}
		}

		private void LoadMouthAnimB()
		{
			if ((UnityEngine.Object)(((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_mouthBBlendShapeAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_mouthBBlendShapeAnimNode)).Play();
				((LogicAnimPlayNode)(_mouthBBoneAnimNode)).SetAnimationClip((AnimationClip)(((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBClip), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBStartTime), (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).animBEndTime), ((((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
				((LogicAnimPlayNode)(_mouthBBoneAnimNode)).Play();
			}
		}

		private void LoadBreathPerformA(BreathPerformConfig breathConfig)
		{
			_animABreathPerformConfig = breathConfig ?? new BreathPerformConfig();
			if ((UnityEngine.Object)(_animABreathPerformConfig.breathClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_breathAAnimNode)).SetAnimationClip((AnimationClip)(_animABreathPerformConfig.breathClip));
				((LogicAnimPlayNode)(_breathAAnimNode)).SetLoop(((1)) != 0);
				if (_useRandomBreath)
				{
					((LogicAnimPlayNode)(_breathAAnimNode)).SetTime((UnityEngine.Random.Range((0f), (((AnimationClip)(_animABreathPerformConfig.breathClip)).length))));
				}
			}
			if ((UnityEngine.Object)(_animABreathPerformConfig.breathAvatarMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_bodyAddBreathALayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(_animABreathPerformConfig.breathAvatarMask));
			}
		}

		private void LoadBreathPerformB(BreathPerformConfig breathConfig)
		{
			_animBBreathPerformConfig = breathConfig ?? new BreathPerformConfig();
			if ((UnityEngine.Object)(_animBBreathPerformConfig.breathClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_breathBAnimNode)).SetAnimationClip((AnimationClip)(_animBBreathPerformConfig.breathClip));
				((LogicAnimPlayNode)(_breathBAnimNode)).SetLoop(((1)) != 0);
				if (_useRandomBreath)
				{
					((LogicAnimPlayNode)(_breathBAnimNode)).SetTime((UnityEngine.Random.Range((0f), (((AnimationClip)(_animBBreathPerformConfig.breathClip)).length))));
				}
			}
			if ((UnityEngine.Object)(_animBBreathPerformConfig.breathAvatarMask) != (UnityEngine.Object)(null))
			{
				((LogicAnimLayerMixerNode)(_bodyAddBreathBLayerMixerNode)).SetLayerAvatarMask((1), (AvatarMask)(_animBBreathPerformConfig.breathAvatarMask));
			}
		}

		private void LoadAnimARightHand(AnimationClip rightHandClip)
		{
			if ((UnityEngine.Object)(rightHandClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_animARightHandLocalOverwriteAnimNode)).SetAnimationClip((AnimationClip)(rightHandClip));
			}
		}

		private void LoadAnimALeftHand(AnimationClip leftHandClip)
		{
			if ((UnityEngine.Object)(leftHandClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_animALeftHandLocalOverwriteAnimNode)).SetAnimationClip((AnimationClip)(leftHandClip));
			}
		}

		private void LoadAnimBRightHand(AnimationClip rightHandClip)
		{
			if ((UnityEngine.Object)(rightHandClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_animBRightHandLocalOverwriteAnimNode)).SetAnimationClip((AnimationClip)(rightHandClip));
			}
		}

		private void LoadAnimBLeftHand(AnimationClip leftHandClip)
		{
			if ((UnityEngine.Object)(leftHandClip) != (UnityEngine.Object)(null))
			{
				((LogicAnimPlayNode)(_animBLeftHandLocalOverwriteAnimNode)).SetAnimationClip((AnimationClip)(leftHandClip));
			}
		}

		private static void LoadGlobalHand(SimpleAnimTransSubGraph handGraph, SimplePerformConfigMeta config, float currentLayerWeight)
		{
			if (handGraph != null)
			{
				((SimpleAnimTransSubGraph)(handGraph)).Trans((SimplePerformConfigMeta)(config), (((currentLayerWeight <= 0f) ? ((byte)1) : ((byte)0))) != 0, ((0)) != 0);
			}
		}

		private Coroutine StartCoroutineIfActive(IEnumerator routine)
		{
			if (!((Behaviour)(this)).isActiveAndEnabled)
			{
				return null;
			}
			return ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(routine));
		}

		public bool CheckExecuteBodyTransValid()
		{
			if (_bodyAnimTransUnit == null)
			{
				return false;
			}
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				return true;
			}
			if (((ReactiveAnimTransUnit)(_bodyAnimTransUnit)).CheckExecuteTransValid())
			{
				return !_readyBodyTrans;
			}
			return false;
		}

		public bool CheckExecuteEyebrowTransValid()
		{
			if (_eyebrowAnimTransUnit == null)
			{
				return false;
			}
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				return true;
			}
			if (((ReactiveAnimTransUnit)(_eyebrowAnimTransUnit)).CheckExecuteTransValid())
			{
				return !_readyEyebrowTrans;
			}
			return false;
		}

		public bool CheckExecuteEyesTransValid()
		{
			if (_eyesAnimTransUnit == null)
			{
				return false;
			}
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				return true;
			}
			if (((ReactiveAnimTransUnit)(_eyesAnimTransUnit)).CheckExecuteTransValid())
			{
				return !_readyEyesTrans;
			}
			return false;
		}

		public bool CheckExecuteMouthTransValid()
		{
			if (_mouthAnimTransUnit == null)
			{
				return false;
			}
			if (((CharacterPerformGraph)(this)).ReactiveJustInit)
			{
				return true;
			}
			if (((ReactiveAnimTransUnit)(_mouthAnimTransUnit)).CheckExecuteTransValid())
			{
				return !_readyMouthTrans;
			}
			return false;
		}

		public bool CheckInCloseEyes()
		{
			if (_eyesCloseAnimLayerWeight > 0f)
			{
				return true;
			}
			return false;
		}

		public bool ReactiveComponentValid()
		{
			if (_bodyAnimTransUnit != null && _eyebrowAnimTransUnit != null && _eyesAnimTransUnit != null)
			{
				return _mouthAnimTransUnit != null;
			}
			return false;
		}

		private void DestroyReactiveLevelGraph()
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name), (string)(" DestroyReactiveLevelGraph"))), ((0)) != 0);
			_bodyAnimTransUnit = null;
			_eyebrowAnimTransUnit = null;
			_eyesAnimTransUnit = null;
			_mouthAnimTransUnit = null;
			_lastEyebrowConfig = new EyebrowPerformConfig();
			_lastEyesConfig = new EyesPerformConfig();
			_lastMouthConfig = new MouthPerformConfig();
			_characterReactiveLevelGraphCreated = false;
			_reactiveInitSkipLogged = false;
			_reactiveAnimWithDebugLayerMixerNode = null;
			SimpleAnimTransSubGraph rightHandGlobalOverwriteGraph = _rightHandGlobalOverwriteGraph;
			if (rightHandGlobalOverwriteGraph != null)
			{
				((SimpleAnimTransSubGraph)(rightHandGlobalOverwriteGraph)).Destroy();
			}
			_rightHandGlobalOverwriteGraph = null;
			SimpleAnimTransSubGraph leftHandGlobalOverwriteGraph = _leftHandGlobalOverwriteGraph;
			if (leftHandGlobalOverwriteGraph != null)
			{
				((SimpleAnimTransSubGraph)(leftHandGlobalOverwriteGraph)).Destroy();
			}
			_leftHandGlobalOverwriteGraph = null;
			((CharacterPerformGraph)(this)).StopBodyCoroutine();
		}

		public void SetDebugState(bool debugMode, bool showDebugStep, int fullDebugStep, int debugStep)
		{
			_debugMode = debugMode;
			_showDebugStep = showDebugStep;
			_fullDebugStep = ((fullDebugStep >= 2) ? fullDebugStep : 2);
			_debugStep = Mathf.Clamp((debugStep), (0), (_fullDebugStep - 1));
		}

		private void DebugLogReactive(ReactiveAnimTransUnit animTransUnit)
		{
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("ABTransWeight: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animABTransWeight.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animAStaticTransWeight: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animAStaticTransWeight.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animBStaticTransWeight: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animBStaticTransWeight.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("InAnimA: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).inAnimA.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("inAnimB: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).inAnimB.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("transA2B: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).transA2B.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animASustainTime: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animASustainTime.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animBSustainTime: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animBSustainTime.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animAStartTime: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animAStartTime.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animAEndTime: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).animAEndTime.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("transStaticFullTime: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).transStaticFullTime.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("transABFullTime: "), (string)(((ReactiveAnimTransUnit)(animTransUnit)).transABFullTime.ToString()))), ((0)) != 0);
			StoryDebug.Log((string)("---------------------------------------------------------------------"), ((0)) != 0);
		}

		private void DebugLogCinema(CinemaAnimTransUnit animTransUnit)
		{
			if (animTransUnit != null)
			{
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("UseOutsiteTime: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).UseOutsiteTime.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("OutsiteTime: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).OutsiteTime.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("ABTransWeight: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).animABTransWeight.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("InAnimA: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).inAnimA.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("inAnimB: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).inAnimB.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("transA2B: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).transA2B.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animASustainTime: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).animASustainTime.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("animBSustainTime: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).animBSustainTime.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)("transABFullTime: "), (string)(((CinemaAnimTransUnit)(animTransUnit)).transABFullTime.ToString()))), ((0)) != 0);
				StoryDebug.Log((string)("---------------------------------------------------------------------"), ((0)) != 0);
			}
		}

		public override void Move(float deltaTime, bool evaluateImmediately)
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).PerformMaster) != (UnityEngine.Object)(null))
			{
				((CharacterPerformMaster)(((CharacterPerformGraph)(this)).PerformMaster)).RestoreFullBodyIKBones();
			}
			((CharacterPerformGraph)(this)).UpdateProgramComponentsValid();
			((CharacterPerformGraph)(this)).MoveCharacterGraph((deltaTime));
			((CharacterPerformGraph)(this)).MoveHandHeldGraphs((deltaTime));
		}

		public override void MovePostProcess(float deltaTime, bool evaluateImmediately)
		{
			if (!evaluateImmediately)
			{
				((CharacterPerformGraph)(this)).MoveLookAtSys((deltaTime));
				((CharacterPerformGraph)(this)).MoveFullBodyIK();
				((CharacterPerformGraph)(this)).MoveLipSys();
			}
			_prevEnableProgramComponents = _enableProgramComponents;
			UpdateAfterAnim?.Invoke();
		}

		public override void MoveInEditorMode(float deltaTime)
		{
			if (!Application.isPlaying)
			{
				((LogicPerformGraphBase)(this)).Move((deltaTime), ((0)) != 0);
			}
		}

		public override void MovePostProcessInEditorMode(float deltaTime)
		{
			if (!Application.isPlaying)
			{
				((LogicPerformGraphBase)(this)).MovePostProcess((deltaTime), ((0)) != 0);
			}
		}

		public override void OnPlaybackStarted()
		{
			LookAtManager lookAtManager = ((CharacterPerformGraph)(this)).LookAtManagerInst;
			if ((object)lookAtManager != null)
			{
				FLookAnimator fLookAnimator = lookAtManager.fLookAnimator;
				if ((object)fLookAnimator != null)
				{
					((FLookAnimator)(fLookAnimator)).UpdateReferencePoseOnNextFrame();
				}
			}
		}

		public override void EvaluateDirty(bool force)
		{
			if (force || (((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null && ((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).IsDirty))
			{
				((CharacterPerformGraph)(this)).UpdateBodySystem((0f));
				if (((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null && ((CharacterPerformGraph)(this)).CharacterGraphValid() && ((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).Evaluate((0f)))
				{
					((CharacterPerformGraph)(this)).ReapplyLipSyncBlendShapesImmediately();
					UpdateAfterAnim?.Invoke();
				}
			}
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				return;
			}
			foreach (ObjectLogicAnimGraph value in ((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.Values)
			{
				if (value != null)
				{
					((ObjectLogicAnimGraph)(value)).EvaluateDirty(((force ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		protected override void MarkOutputsDirty()
		{
			if (((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null)
			{
				((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).IsDirty = ((1)) != 0;
			}
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				return;
			}
			foreach (ObjectLogicAnimGraph value in ((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.Values)
			{
				if (value != null)
				{
					((ObjectLogicAnimGraph)(value)).MarkOutputDirty();
				}
			}
		}

		void IStoryFlowActorComponent.OnActorSleep()
		{
			LogicAnimOutputNode logicAnimOutputNode = ((CharacterPerformGraph)(this)).LogicCharacterAnimOutput;
			if (logicAnimOutputNode != null)
			{
				((LogicAnimOutputNode)(logicAnimOutputNode)).Suspend();
			}
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				return;
			}
			foreach (ObjectLogicAnimGraph value in ((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.Values)
			{
				if (value != null)
				{
					LogicAnimOutputNode logicAnimOutputNode2 = ((ObjectLogicAnimGraph)(value)).LogicObjectAnimOutput;
					if (logicAnimOutputNode2 != null)
					{
						((LogicAnimOutputNode)(logicAnimOutputNode2)).Suspend();
					}
				}
			}
		}

		void IStoryFlowActorComponent.OnActorWake()
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).CharacterAnimator) != (UnityEngine.Object)(null) && ((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null)
			{
				((Animator)(((CharacterPerformGraph)(this)).CharacterAnimator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
				((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).SetOutputTarget((Animator)(((CharacterPerformGraph)(this)).CharacterAnimator));
			}
			((LogicPerformGraphBase)(this)).MarkOutputsDirty();
			((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RequestEvaluation();
			((CharacterPerformGraph)(this)).EndHardCutOnWake();
		}

		void IStoryFlowActorComponent.OnActorSessionEnd()
		{
			((MonoBehaviour)(this)).StopAllCoroutines();
			_bodyBlendLoopCoroutine = null;
			_bodyStartThenLoopCoroutine = null;
			_rightGlobalHandOverwriteCoroutine = null;
			_leftGlobalHandOverwriteCoroutine = null;
			LogicAnimOutputNode logicAnimOutputNode = ((CharacterPerformGraph)(this)).LogicCharacterAnimOutput;
			if (logicAnimOutputNode != null)
			{
				((LogicAnimOutputNode)(logicAnimOutputNode)).SetOutputTarget((Animator)(null));
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).CharacterAnimator) != (UnityEngine.Object)(null) && ((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				((Animator)(((CharacterPerformGraph)(this)).CharacterAnimator)).runtimeAnimatorController = (RuntimeAnimatorController)(((CharacterPerformGraph)(this)).OverwriteController);
			}
			LogicAnimOutputNode logicAnimOutputNode2 = ((CharacterPerformGraph)(this)).LogicCharacterAnimOutput;
			if (logicAnimOutputNode2 != null)
			{
				((LogicAnimBaseNode)(logicAnimOutputNode2)).ResetSessionState();
			}
			StoryBodyRootMotionDriver bodyRootMotionDriver = _bodyRootMotionDriver;
			if (bodyRootMotionDriver != null)
			{
				((StoryBodyRootMotionDriver)(bodyRootMotionDriver)).Reset();
			}
			if (((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				((CharacterPerformGraph)(this)).CinemaReactiveTransUnit = (PureTransUnit)(new PureTransUnit(isAInit: true));
				((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).SetInputWeight((1), (0f));
				((LogicAnimLayerMixerNode)(_overWriteLayerMixerNode)).SetInputWeight((2), (0f));
			}
			if (((CharacterPerformGraph)(this)).CinemaLevelGraphIsValid())
			{
				((CharacterPerformGraph)(this)).InitAndStartCharacterPerformSystemCinema();
			}
			if (((CharacterPerformGraph)(this)).ReactiveLevelGraphIsValid())
			{
				((CharacterPerformGraph)(this)).InitAndStartCharacterPerformSystemReactive();
			}
			((CharacterPerformGraph)(this)).SetCinemaAnimStateToJustInit();
			((CharacterPerformGraph)(this)).SetReactiveAnimStateToJustInit();
			((CharacterPerformGraph)(this)).DestroyHandHeldGraphs();
			((CharacterPerformGraph)(this)).UseProgramCharacterAnim = ((1)) != 0;
			_enableProgramComponents = true;
			_prevEnableProgramComponents = true;
			_prevLookAnimatorAmount = 0f;
			_prevEyesAnimatorAmount = 0f;
			_masterPlayMode = MasterPlayMode.None;
			UpdateAfterAnim = null;
		}

		private void ReapplyLipSyncBlendShapesImmediately()
		{
			if (!(UnityEngine.Object)(((CharacterPerformGraph)(this)).LipSyncManagerInst) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(((CharacterPerformGraph)(this)).LipSyncManagerInst.sULipSyncBlendShape) == (UnityEngine.Object)(null))
			{
				((uLipSyncBlendShape)(((CharacterPerformGraph)(this)).LipSyncManagerInst.sULipSyncBlendShape)).ForceApplyBlendShapes();
			}
		}

		private void UpdateProgramComponentsValid()
		{
			if (!((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				_enableProgramComponents = false;
			}
			else
			{
				_enableProgramComponents = ((CharacterPerformGraph)(this)).UseProgramCharacterAnim && ((PureTransUnit)(((CharacterPerformGraph)(this)).CinemaReactiveTransUnit)).ABTransWeight > 0f;
			}
		}

		private void MoveCharacterGraph(float deltaTime = 1E-06f)
		{
			((CharacterPerformGraph)(this)).UpdateBodySystem((deltaTime));
			if (((CharacterPerformGraph)(this)).LogicCharacterAnimOutput != null && ((CharacterPerformGraph)(this)).CharacterGraphValid())
			{
				((LogicAnimBaseNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput)).Move((LogicAnimOutputNode)(((CharacterPerformGraph)(this)).LogicCharacterAnimOutput), (deltaTime));
			}
		}

		private void MoveHandHeldGraphs(float deltaTime = 1E-06f)
		{
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				return;
			}
			foreach (KeyValuePair<int, ObjectLogicAnimGraph> item in ((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs)
			{
				if (item.Value != null)
				{
					((ObjectLogicAnimGraph)(item.Value)).UpdateObjectGraph((deltaTime));
					if (((ObjectLogicAnimGraph)(item.Value)).LogicObjectAnimOutput != null && ((ObjectLogicAnimGraph)(item.Value)).ObjectAnimGraphValid())
					{
						((LogicAnimBaseNode)(((ObjectLogicAnimGraph)(item.Value)).LogicObjectAnimOutput)).Move((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(item.Value)).LogicObjectAnimOutput), (deltaTime));
					}
				}
			}
		}

		private void MoveAudio(float deltaTime = 1E-06f)
		{
			if (((CharacterPerformGraph)(this)).LogicAudioPlayOutput != null)
			{
				((LogicAudioBaseNode)(((CharacterPerformGraph)(this)).LogicAudioPlayOutput)).Move((deltaTime));
			}
		}

		private void MoveLookAtSys(float deltaTime)
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).LookAtManagerInst) == (UnityEngine.Object)(null))
			{
				((CharacterPerformGraph)(this)).LookAtManagerInst = (LookAtManager)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<LookAtManager>());
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).LookAtManagerInst) == (UnityEngine.Object)(null))
			{
				return;
			}
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator) != (UnityEngine.Object)(null) && ((Behaviour)(((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator)).enabled)
			{
				if (_enableProgramComponents != _prevEnableProgramComponents)
				{
					if (_enableProgramComponents)
					{
						if (Mathf.Approximately((((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator.LookAnimatorAmount), (0f)))
						{
							((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator.LookAnimatorAmount = _prevLookAnimatorAmount;
						}
					}
					else
					{
						_prevLookAnimatorAmount = ((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator.LookAnimatorAmount;
						((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator.LookAnimatorAmount = 0f;
					}
				}
				((LookAtManager)(((CharacterPerformGraph)(this)).LookAtManagerInst)).RequestReferencePoseFollow((deltaTime));
				((FLookAnimator)(((CharacterPerformGraph)(this)).LookAtManagerInst.fLookAnimator)).ExecuteLookAnimatorUpdate();
			}
			if (!(UnityEngine.Object)(((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator) != (UnityEngine.Object)(null) || !((Behaviour)(((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator)).enabled)
			{
				return;
			}
			if (_enableProgramComponents != _prevEnableProgramComponents)
			{
				if (_enableProgramComponents)
				{
					if (Mathf.Approximately((((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator.EyesAnimatorAmount), (0f)))
					{
						((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator.EyesAnimatorAmount = _prevEyesAnimatorAmount;
					}
				}
				else
				{
					_prevEyesAnimatorAmount = ((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator.EyesAnimatorAmount;
					((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator.EyesAnimatorAmount = 0f;
				}
			}
			((FEyesAnimator)(((CharacterPerformGraph)(this)).LookAtManagerInst.fEyeAnimator)).ExecuteEyesAnimatorUpdate();
		}

		private void MoveLipSys()
		{
		}

		private void MoveFullBodyIK()
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).PerformMaster) != (UnityEngine.Object)(null))
			{
				((CharacterPerformMaster)(((CharacterPerformGraph)(this)).PerformMaster)).SolveFullBodyIK();
			}
		}

		protected override void Destroy()
		{
			if ((UnityEngine.Object)(((CharacterPerformGraph)(this)).CharacterAnimator) != (UnityEngine.Object)(null))
			{
				((Animator)(((CharacterPerformGraph)(this)).CharacterAnimator)).runtimeAnimatorController = (RuntimeAnimatorController)(((CharacterPerformGraph)(this)).OverwriteController);
			}
			((CharacterPerformGraph)(this)).DestroyCharacterGraph();
			((CharacterPerformGraph)(this)).DestroyHandHeldGraphs();
			if (((CharacterPerformGraph)(this)).LogicAudioPlayOutput != null)
			{
				((LogicAudioPlayNode)(((CharacterPerformGraph)(this)).LogicAudioPlayOutput)).Destroy();
			}
		}

		private void InitHandHeldAnimGraphListItem(int index)
		{
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs = (Dictionary<int, ObjectLogicAnimGraph>)(new Dictionary<int, ObjectLogicAnimGraph>());
			}
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.ContainsKey(index))
			{
				if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index] == null)
				{
					((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index] = new ObjectLogicAnimGraph(StartCoroutine, StopCoroutine, UpdateMode);
				}
			}
			else
			{
				((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.Add(index, new ObjectLogicAnimGraph(StartCoroutine, StopCoroutine, UpdateMode));
			}
		}

		public void TransHandHeldAnim(int index, Animator animator, SimplePerformConfigMeta performConfig, bool evaluateImmediately)
		{
			if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(performConfig.animationClip) == (UnityEngine.Object)(null))
			{
				((CharacterPerformGraph)(this)).InitHandHeldAnimGraphListItem((index));
				((ObjectLogicAnimGraph)(((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index])).TransObjectAnim((Animator)(animator), (SimplePerformConfigMeta)(performConfig), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public void DestroyHandHeldGraph(int index)
		{
			if (((CharacterPerformGraph)(this)).KeyAndValueValid((index)))
			{
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(((ObjectLogicAnimGraph)(((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index])).ObjectAnimator)).gameObject)).name), (string)(" DestroyHandHeldGraph"))), ((0)) != 0);
				((ObjectLogicAnimGraph)(((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index])).DestroyObjectGraph();
				((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.Remove(index);
			}
		}

		private void DestroyHandHeldGraphs()
		{
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				return;
			}
			foreach (KeyValuePair<int, ObjectLogicAnimGraph> item in ((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs)
			{
				if (item.Value != null)
				{
					((ObjectLogicAnimGraph)(item.Value)).DestroyObjectGraph();
				}
			}
			((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.Clear();
		}

		public bool HandHeldGraphValid(int index)
		{
			if (!((CharacterPerformGraph)(this)).KeyAndValueValid((index)))
			{
				return false;
			}
			return ((ObjectLogicAnimGraph)(((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index])).ObjectAnimGraphValid();
		}

		private bool KeyAndValueValid(int index)
		{
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs == null)
			{
				return false;
			}
			if (!((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs.ContainsKey(index))
			{
				return false;
			}
			if (((CharacterPerformGraph)(this)).HandheldLogicAnimGraphs[index] == null)
			{
				return false;
			}
			return true;
		}
	}
}
