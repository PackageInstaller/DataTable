namespace VGame.ModelView
{
	public class CameraComponent : Entity, IAwake, IDestroy, ILateUpdate, IUpdate, IFixedUpdate
	{
		public struct ShakeTask
		{
			public bool Enable;

			public float Timer;

			public float TimeDuration;

			public float TimeDamp;

			public AnimationCurve AmpCurve;

			public AnimationCurve FreCurve;

			public NoiseSettings NoiseProfile;
		}

		public static readonly string SettingPath = GameCfgPath.Key((string)(GameCfgPath.Setting((string)("CameraSetting.json"))));

		[HideInInspector]
		public CameraConf cameraConf;

		[HideInInspector]
		public GameObject VCamsRoot;

		[HideInInspector]
		public GameObject PreBattleVCamsRoot;

		[HideInInspector]
		public Dictionary<CinemachineVirtualCamera, Dictionary<System.Type, CinemachineComponentBase>> cameraCompCache = new Dictionary<CinemachineVirtualCamera, Dictionary<System.Type, CinemachineComponentBase>>();

		[HideInInspector]
		public Camera MainCamera;

		public bool bSetTargetFail;

		public bool bLastBlendNoise;

		public bool bPause;

		[HideInInspector]
		public int delayTaskOwner;

		[HideInInspector]
		public int delayTime;

		[HideInInspector]
		public SwitchVCamDetailConf delayChangeInfo;

		[HideInInspector]
		public int dutchStep;

		public List<SwitchCameraCMD> SwitchCamList = new List<SwitchCameraCMD>();

		public bool bAdvantageDutch;

		public float curDutch;

		public float curDutchMax;

		public float dutchBack;

		public float dutchBackMax;

		public float dutchNormal;

		public float dutchNormalMax;

		[HideInInspector]
		public int lastExecutant = -1;

		[HideInInspector]
		public bool bReachedCommonLimit;

		[HideInInspector]
		public int reachLevelMinusOneCount;

		public int reachLevelMinusOneLimit;

		[HideInInspector]
		public int useHorizontalCommon;

		[HideInInspector]
		public Vector3 curVCamDamping;

		[HideInInspector]
		public int curChangeDampingTime;

		public List<CamLookRootComponent> CLRs = new List<CamLookRootComponent>();

		public int minChangeDampingTime = 5;

		public float changDampingLimit = -649406715;

		public bool bChangeDamping;

		[HideInInspector]
		public float angleThreshold = 479382049;

		[HideInInspector]
		public float angleAdjustMargin;

		[HideInInspector]
		public float angleAdjustSpeed = -649406715;

		[HideInInspector]
		public int frameThreshold = 0x23965891 ^ 597055631;

		[HideInInspector]
		public int curFrame;

		[HideInInspector]
		public float safeZone = -1208726654;

		[HideInInspector]
		public float minLength = -1492999995;

		[HideInInspector]
		public float safeRadiu = 1908845755;

		public BackAngleConf backRange;

		[HideInInspector]
		public FP lastSwitchNormalFrame = (FP)(0);

		public FP autoSwitchNormalCD = (FP)(0);

		public float commonLevel1Limit = -381586132;

		public float commonLevel2Limit = 479382049;

		[HideInInspector]
		public float commonLevel0ChangeValue_Max = 497178723;

		[HideInInspector]
		public float commonLevel0ChangeValue_Min = 479382049;

		[HideInInspector]
		public float commonOverlapLimit = 1625819369;

		[HideInInspector]
		public float commonLevel1ChangeValue_Max = -954085569;

		[HideInInspector]
		public float commonLevel2ChangeValue = -21897952;

		[HideInInspector]
		public float ExecutantOverlapLimit = 479382049;

		[HideInInspector]
		public bool changeWeight = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[HideInInspector]
		public bool bLockCurCam;

		public float maxWeight = 1871682132;

		public float weightScaleUnit = 1908845755;

		public bool bLockPriority;

		public int curCamPriority = ExprUtility.Add((-201418147), (201418157));

		[HideInInspector]
		public string debugLog = "";

		[HideInInspector]
		public string LastCamOwnerName = "";

		public bool FakeExecutantIsEnemy;

		[HideInInspector]
		public string CutsceneCameraName = "Camera01";

		[HideInInspector]
		public int lastModeId = -1;

		[HideInInspector]
		public CinemachineVirtualCamera lastNoiscVCam;

		[HideInInspector]
		public int _modeID;

		[HideInInspector]
		public int backupModeId = -1;

		[HideInInspector]
		public List<CinemachineVirtualCamera> vCams;

		[HideInInspector]
		public List<GameObject> temporaryVCames = new List<GameObject>();

		[HideInInspector]
		public Dictionary<int, Vector3> vCamsDamping;

		[HideInInspector]
		public Dictionary<int, Vector3> vCamsOffset;

		[HideInInspector]
		public Dictionary<int, Vector3> vCamsTrackedOffset;

		[HideInInspector]
		public Dictionary<int, float> vCamsDutch;

		[HideInInspector]
		public Dictionary<int, float> vCamsScreenX;

		[HideInInspector]
		public Dictionary<int, float> vCamsSoftZoneWidth;

		[HideInInspector]
		public Dictionary<int, Vector2> vCamsFov;

		[HideInInspector]
		public Dictionary<int, float> vCamsMinLength;

		[HideInInspector]
		public Dictionary<int, bool> vCamsSymmetryState;

		[HideInInspector]
		public CinemachineVirtualCamera animeCamera;

		[HideInInspector]
		public CinemachineVirtualCamera PrebattleCamera;

		[HideInInspector]
		public int animeRegIDMax;

		[HideInInspector]
		public int curAnimeRegID;

		[HideInInspector]
		public HashSet<string> AnimeCameraLockOwners = new HashSet<string>();

		[HideInInspector]
		public bool bInChangeFov;

		[HideInInspector]
		public FP changFov_CurTime;

		[HideInInspector]
		public FP changFov_CurTimeLimit;

		[HideInInspector]
		public int changFov_Frame;

		[HideInInspector]
		public float changFov_Value;

		[HideInInspector]
		public bool bAimeDelaySwitchCam;

		[HideInInspector]
		public int delayAimeSwitchCamOwner;

		[HideInInspector]
		public SwitchVCamDetailConf delayAimeSwitchCamConf;

		[HideInInspector]
		public bool bTrackBattleCenter;

		[HideInInspector]
		public CameraAnimationCruve CamAnimeCruve;

		[HideInInspector]
		public FP animeCameraTime;

		[HideInInspector]
		public int animeCameraIdx;

		[HideInInspector]
		public int PrebattleCameraIdx;

		[HideInInspector]
		public float PrebattleCamDefaultFov = 943836882;

		[HideInInspector]
		public Transform animeCameraTarget;

		[HideInInspector]
		public GameObject SceneCameraAnimaGo;

		[HideInInspector]
		public GameObject MidpointCameraAnchor;

		[HideInInspector]
		public GameObject SubMidpointCameraAnchor;

		[HideInInspector]
		public Dictionary<int, float> vCameraDefaultDis;

		[HideInInspector]
		public Dictionary<ECameraTemplateType, int> vCamsNameDic;

		[HideInInspector]
		public Dictionary<long, Dictionary<ECameraTemplateType, int>> vCharacterCamsNameDic;

		[HideInInspector]
		public Dictionary<int, long> vCharacterCamOwner;

		[HideInInspector]
		public Camera subCamera;

		[HideInInspector]
		public CinemachineVirtualCamera subAnimeCamera;

		[HideInInspector]
		public CameraAnimationCruve subCamAnimeCruve;

		[HideInInspector]
		public FP subAnimeCameraTime;

		[HideInInspector]
		public ECameraAnimationType subCamAnimeType;

		[HideInInspector]
		public FP subAnimeCameraLogicTime;

		[HideInInspector]
		public FP subAnimeCameraLogicTimeLimit;

		[HideInInspector]
		public int subAnimeCameraIdx;

		[HideInInspector]
		public Transform subAnimeCameraTarget;

		[HideInInspector]
		public bool _isPvpOpening;

		[HideInInspector]
		public int _originMainCameraMask;

		[HideInInspector]
		public int _originAnimeCameraLayer;

		[HideInInspector]
		public Dictionary<int, int> PvpLayerCache = new Dictionary<int, int>();

		[HideInInspector]
		public ShakeTask CurrentShakeTask;

		[HideInInspector]
		public NoiseSettings defaultNoiseProfile;

		[HideInInspector]
		public Dictionary<int, int> curCameraSeqIdx;

		[HideInInspector]
		public bool bInit;

		[HideInInspector]
		public CameraSwitchInfo lastChangeInfo;

		public Dictionary<CinemachineVirtualCamera, Dictionary<System.Type, CinemachineComponentBase>> CameraCompCache => cameraCompCache;

		public ECameraTemplateType curCamPos { get; set; }

		public bool bEditeMode { get; set; }

		public int modeId
		{
			get
			{
								goto __obf_state_873_default;
				__obf_state_873_3:
					return animeCameraIdx;
				__obf_state_873_1:
					if (((GameObject)(((UnityEngine.Component)(animeCamera)).gameObject)).activeSelf)
					{
						goto __obf_state_873_3;
					}
					goto IL_002d;
				__obf_state_873_default:
					if ((UnityEngine.Object)(animeCamera) != (UnityEngine.Object)(null))
					{
						goto __obf_state_873_1;
					}
					goto IL_002d;
				__obf_state_873_0:
					{
						return _modeID;
					}
				IL_002d:
					goto __obf_state_873_0;


			}
			set
			{
				_modeID = value;
			}
		}

		public List<CinemachineVirtualCamera> VCams => vCams;
	}
}
