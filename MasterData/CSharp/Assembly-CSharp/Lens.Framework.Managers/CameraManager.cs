using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Cinemachine;
using CriWare;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility.CinemachineExtensions;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using Lens.Framework.Utility;
using Lens.Gameplay.DormProcess;
using Lens.Gameplay.Managers.Config;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Story;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Managers;

public class CameraManager : SingletonMono<CameraManager>
{
	public delegate bool BlendOverrideResolver(NewCameraTacticsBase fromTactics, NewCameraTacticsBase toTactics, out CinemachineBlendDefinition blend);

	private static readonly StringBuilder s_activityMessage = new StringBuilder();

	public static int ignoreCameraShakeCount = 0;

	public static EventListHandler<NewCameraTacticsBase, ECameraSwitchState> cameraSwicthStateHandler = new EventListHandler<NewCameraTacticsBase, ECameraSwitchState>();

	private static bool m_isBlend = false;

	public static bool isNeedShowFace = true;

	public static bool uiCanScaleView = true;

	public static bool worldCanScaleView = true;

	private static int m_haveCameraEffectCount = 0;

	private Transform m_virtualPoint;

	public static bool debugIgnoreBirdViewMove = false;

	public static bool lookAtCameraIgnore = true;

	public static bool huizhengIgnore = false;

	public static bool timelineIgnore = false;

	public static bool herotimelineIgnore = false;

	public static bool pettimelineIgnore = false;

	public static bool petTogetherSkillIgnore = false;

	public static bool switchFovTimelineIgnore = false;

	public static bool petZhihuiIgnore = false;

	public static bool breakIgnore = false;

	public static bool resetIgnore = false;

	public static bool bossParametersIgnore = false;

	private static Vector3 s_overrideDamping = Vector3.zero;

	public static readonly HashSet<ECameraType> DampingOverrideTargetTypes = new HashSet<ECameraType>
	{
		ECameraType.NewWorld,
		ECameraType.Rider,
		ECameraType.LookAt,
		ECameraType.PetCatch,
		ECameraType.Photo
	};

	private HashSet<CameraForbidInputReason> m_forbidInputReasons = new HashSet<CameraForbidInputReason>();

	private CinemachineBrain mainCameraBrain;

	private List<NewCameraTacticsBase> tacticsList = new List<NewCameraTacticsBase>();

	private List<NewCameraTacticsBase> removeTacticsList = new List<NewCameraTacticsBase>(4);

	private Dictionary<ECameraType, List<NewCameraTacticsBase>> tacticsDicByType = new Dictionary<ECameraType, List<NewCameraTacticsBase>>();

	public static readonly HashSet<ECameraType> MultiInstanceTypes = new HashSet<ECameraType>
	{
		ECameraType.Common,
		ECameraType.ForeignManaged
	};

	private NewCameraTacticsBase m_currentTactics;

	private NewCameraTacticsBase m_lastTactics;

	private GameObject m_cameraNode;

	private CriAtomListener m_audioListener;

	private CameraColliderMain m_CameraCollider;

	private int cameraCullingMask;

	private bool m_CullingRender = true;

	private List<ICinemachineCamera> m_overMoveCameras = new List<ICinemachineCamera>();

	private Vector2 newWorldInputAxis = Vector2.zero;

	private bool isHeroMoving;

	private float movingDuration;

	private bool isOpeningCameraDirectionAssist;

	private float cameraRecenterVelocity;

	private GameObject m_lookAtNode;

	private GameObject m_followNode;

	private Transform m_followTransform;

	private int m_randomCameraTacticsId = 10000;

	private CameraConfigScriptableObject m_cameraConfig;

	private AssetOperation m_CameraConfigAssetsHandler;

	private Dictionary<ECameraType, CameraConfig> m_cameraConfigDic = new Dictionary<ECameraType, CameraConfig>();

	private static readonly List<BlendOverrideResolver> s_BlendOverrideResolvers = new List<BlendOverrideResolver>();

	private static int m_cameraOriginFrame = 1;

	private static int m_collisionOriginFrame = 1;

	private static int m_cameraIntervalFrame = 1;

	private static int m_collisionIntervalFrame = 1;

	private static int m_rndFrame;

	private static int m_collisionRndFrame;

	private static bool m_updatePause;

	private static bool m_collisionPause;

	private bool m_customFastBlend;

	private bool originInheritPosition;

	private bool m_controlSchemeEventRegistered;

	private static readonly List<WorldCinemachineCollider> s_disabledWorldColliders = new List<WorldCinemachineCollider>();

	private static readonly HashSet<CameraFitReason> s_CameraFitReasons = new HashSet<CameraFitReason>();

	public static Camera mainCamera { get; private set; }

	public static UniversalAdditionalCameraData mainCameraData { get; private set; }

	public static Camera uiCamera { get; private set; }

	public static Camera lightCullingCamera { get; private set; }

	public static UniversalAdditionalCameraData uiCameraData { get; private set; }

	public static bool syncEditorView { get; set; }

	public static bool openDebugLog { get; set; }

	public static bool isControlWithMouse { get; private set; }

	public static bool showCursor { get; private set; }

	public static bool isPassiveSwitchExit { get; private set; } = false;

	public static bool ignoreCameraShake
	{
		get
		{
			return ignoreCameraShakeCount > 0;
		}
		set
		{
			ignoreCameraShakeCount += (value ? 1 : (-1));
		}
	}

	public static bool OpenCameraDirectionAssist { get; set; } = false;

	public static bool IsBlending => m_isBlend;

	public static bool canScaleView
	{
		get
		{
			if (uiCanScaleView)
			{
				return worldCanScaleView;
			}
			return false;
		}
	}

	public static float lookAtLerpSpeed { get; private set; }

	public static bool haveCameraEffectCount => m_haveCameraEffectCount > 0;

	public static bool PadCameraHorizontalFlip { get; set; } = false;

	public static bool PadCameraVerticalFlip { get; set; } = false;

	public static CameraGlobalConfig globalConfig { get; } = new CameraGlobalConfig();

	public static bool huizhengFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return huizhengIgnore;
			}
			return false;
		}
	}

	public static bool timelineFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return timelineIgnore;
			}
			return false;
		}
	}

	public static bool herotimelineFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return herotimelineIgnore;
			}
			return false;
		}
	}

	public static bool pettimelineFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return pettimelineIgnore;
			}
			return false;
		}
	}

	public static bool switchFovTimelineFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return switchFovTimelineIgnore;
			}
			return false;
		}
	}

	public static bool petZhihuiFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return petZhihuiIgnore;
			}
			return false;
		}
	}

	public static bool breakFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return breakIgnore;
			}
			return false;
		}
	}

	public static bool resetFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return resetIgnore;
			}
			return false;
		}
	}

	public static bool petTogetherSkillFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return petTogetherSkillIgnore;
			}
			return false;
		}
	}

	public static bool bossParametersFinalIgnore
	{
		get
		{
			if (lookAtCameraIgnore)
			{
				return bossParametersIgnore;
			}
			return false;
		}
	}

	public static bool IsDampingOverridden { get; private set; } = false;

	public static bool IsForbidInput
	{
		get
		{
			if (SingletonMono<CameraManager>.p_instance != null)
			{
				return SingletonMono<CameraManager>.p_instance.m_forbidInputReasons.Count > 0;
			}
			return false;
		}
	}

	internal static bool IsFollowingVirtualPoint
	{
		get
		{
			if (SingletonMono<CameraManager>.p_instance != null && SingletonMono<CameraManager>.p_instance.m_virtualPoint != null)
			{
				return SingletonMono<CameraManager>.p_instance.m_followTransform == SingletonMono<CameraManager>.p_instance.m_virtualPoint;
			}
			return false;
		}
	}

	public static bool HasActivityMessage => s_activityMessage.Length > 0;

	public override void Initialize(Options options = null)
	{
		globalConfig.Reset();
		m_cameraNode = new GameObject("[VirtualCameraNode]");
		m_cameraNode.transform.localPosition = Vector3.zero;
		m_cameraNode.transform.localEulerAngles = Vector3.zero;
		mainCamera = base.gameObject.GetComponent<Camera>();
		ClearCameraFitForNarrowScreen();
		m_audioListener = mainCamera.GetComponent<CriAtomListener>();
		m_CameraCollider = base.gameObject.GetAddComponent<CameraColliderMain>();
		m_lookAtNode = new GameObject("LookAtNode");
		m_lookAtNode.transform.SetParent(m_cameraNode.transform);
		m_followNode = new GameObject("FollowNode");
		m_followNode.transform.SetParent(m_cameraNode.transform);
		m_followNode.AddComponent<ColliderProbe>();
		mainCameraBrain = mainCamera.GetComponent<CinemachineBrain>();
		if (mainCameraBrain == null)
		{
			mainCameraBrain = mainCamera.gameObject.AddComponent<CinemachineBrain>();
		}
		RegisterCameraEvents();
		mainCameraData = base.gameObject.GetComponent<UniversalAdditionalCameraData>();
		GameObject gameObject = GameObject.Find("[UI Camera]");
		if (gameObject != null)
		{
			uiCamera = gameObject.GetComponent<Camera>();
			uiCameraData = gameObject.GetComponent<UniversalAdditionalCameraData>();
		}
		GameObject gameObject2 = GameObject.Find("[Light Culling Camera]");
		if ((bool)gameObject2)
		{
			lightCullingCamera = gameObject2.GetComponent<Camera>();
		}
		cameraCullingMask = mainCamera.cullingMask;
		m_CullingRender = true;
		mainCameraBrain.m_UpdateMethod = CinemachineBrain.UpdateMethod.ManualUpdate;
		SetCursor(isShow: true);
		m_haveCameraEffectCount = 0;
		m_rndFrame = UnityEngine.Random.Range(0, m_cameraIntervalFrame);
		m_collisionRndFrame = UnityEngine.Random.Range(0, m_collisionIntervalFrame);
	}

	protected override void OnDestroy()
	{
		ClearCameraFitForNarrowScreen();
		UnregisterCameraEvents();
		base.OnDestroy();
	}

	private void RegisterCameraEvents()
	{
		UnregisterCameraEvents();
		mainCameraBrain.m_CameraActivatedEvent.AddListener(OnCameraActivated);
		mainCameraBrain.m_CameraCutEvent.AddListener(OnCameraCut);
		CinemachineCore.GetBlendOverride = (CinemachineCore.GetBlendOverrideDelegate)System.Delegate.Combine(CinemachineCore.GetBlendOverride, new CinemachineCore.GetBlendOverrideDelegate(OnGetBlendOverride));
		TryRegisterControlSchemeEvent();
	}

	private void UnregisterCameraEvents()
	{
		if (mainCameraBrain != null)
		{
			mainCameraBrain.m_CameraActivatedEvent.RemoveListener(OnCameraActivated);
			mainCameraBrain.m_CameraCutEvent.RemoveListener(OnCameraCut);
		}
		CinemachineCore.GetBlendOverride = (CinemachineCore.GetBlendOverrideDelegate)System.Delegate.Remove(CinemachineCore.GetBlendOverride, new CinemachineCore.GetBlendOverrideDelegate(OnGetBlendOverride));
		if (m_controlSchemeEventRegistered)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_controlSchemeEventRegistered = false;
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		PlayLoadCameraSpeed();
	}

	private void TryRegisterControlSchemeEvent()
	{
		if (!m_controlSchemeEventRegistered && Singleton<ExternalManager>.isInstanced)
		{
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_controlSchemeEventRegistered = true;
		}
	}

	public void InitCameraConfig()
	{
		m_CameraConfigAssetsHandler = AssetManager.Instance.LoadAssetSync<CameraConfigScriptableObject>("Config/ast_cameraConfig.asset", EAssetOperationModule.Battle);
		if (m_CameraConfigAssetsHandler.Success)
		{
			m_cameraConfig = m_CameraConfigAssetsHandler.GetAsset<CameraConfigScriptableObject>();
		}
		m_cameraConfigDic.Clear();
		for (int i = 0; i < m_cameraConfig.cameraConfigs.Count; i++)
		{
			m_cameraConfigDic.Add(m_cameraConfig.cameraConfigs.get_Item(i).type, m_cameraConfig.cameraConfigs.get_Item(i));
		}
	}

	public override void EnterGame()
	{
		base.EnterGame();
		EventAdapter<EBattleEvents>.instance?.Listen(EBattleEvents.BattleStateChange, SingletonMono<CameraManager>.p_instance.BattleStateChange);
		GameFlow.flowEvent.Listen(EGameFlowEvent.LateCutWorldStart, OnLateCutWorldStart);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		m_forbidInputReasons.Clear();
		NewCameraTacticsBase[] array = SingletonMono<CameraManager>.p_instance.tacticsList.ToArray();
		foreach (NewCameraTacticsBase obj in array)
		{
			obj.Dispose();
			RemoveTactics(obj);
		}
		SingletonMono<CameraManager>.p_instance.tacticsList.Clear();
		EventAdapter<EBattleEvents>.instance?.Cancel(EBattleEvents.BattleStateChange, SingletonMono<CameraManager>.p_instance.BattleStateChange);
		if (m_virtualPoint != null)
		{
			ExternalManager.Destroy(m_virtualPoint.gameObject);
		}
		GameFlow.flowEvent.Cancel(EGameFlowEvent.LateCutWorldStart, OnLateCutWorldStart);
		SetMainCameraClearFlags(CameraClearFlags.Color);
	}

	public void ToUpdate()
	{
		TryRegisterControlSchemeEvent();
		if (!AzurWorld.Instance.inGame)
		{
			return;
		}
		for (int i = 0; i < tacticsList.Count; i++)
		{
			if (tacticsList.get_Item(i) != null)
			{
				tacticsList.get_Item(i)?.Update();
			}
		}
	}

	public void ToLateUpdate()
	{
		if (!AzurWorld.Instance.inGame)
		{
			return;
		}
		Vector3 beforePos = CameraPosStreamingDebug.CaptureCamPos();
		m_currentTactics?.UpdateNode();
		CameraSetUtility.LateUpdate();
		for (int i = 0; i < tacticsList.Count; i++)
		{
			if (tacticsList.get_Item(i) != null && tacticsList.get_Item(i).enable)
			{
				tacticsList.get_Item(i)?.LateUpdate();
			}
		}
		if (mainCameraBrain.gameObject.activeSelf && mainCameraBrain.enabled)
		{
			if (mainCameraBrain.IsBlending && HasOverMoveCamera(mainCameraBrain.ActiveBlend))
			{
				AccelerateCurrentBlend(0.1f);
			}
			ClearOverMoveCamera();
			UpdateCameraDirectionAssist();
			mainCameraBrain.ManualUpdate();
		}
		CameraPosStreamingDebug.Notify("ToLateUpdate", beforePos);
		bool flag = mainCameraBrain.IsBlending;
		if (!flag && (flag != m_isBlend || (m_currentTactics != null && m_currentTactics.blendType == EBlendType.Enter)))
		{
			for (int num = tacticsList.Count - 1; num >= 0; num--)
			{
				NewCameraTacticsBase newCameraTacticsBase = tacticsList.get_Item(num);
				if (newCameraTacticsBase != null && newCameraTacticsBase.enable)
				{
					if (newCameraTacticsBase == m_currentTactics)
					{
						if (m_currentTactics is WorldCommonCameraTacticsManager worldCommonCameraTacticsManager && worldCommonCameraTacticsManager.TryGoToNextCamera())
						{
							flag = true;
						}
						else
						{
							newCameraTacticsBase.OnSwitchEnterFinish();
							cameraSwicthStateHandler?.Invoke(newCameraTacticsBase, ECameraSwitchState.SwitchEnterFinish);
							if (openDebugLog)
							{
								AppendActivityMessage(newCameraTacticsBase.GetNameWithType() + ":进入完成");
							}
						}
					}
					else if (newCameraTacticsBase == m_lastTactics)
					{
						newCameraTacticsBase.OnSwitchExitFinish();
						cameraSwicthStateHandler?.Invoke(newCameraTacticsBase, ECameraSwitchState.SwitchExitFinish);
						if (openDebugLog)
						{
							AppendActivityMessage(newCameraTacticsBase.GetNameWithType() + ":退出完成");
						}
					}
				}
			}
		}
		if (m_currentTactics != null && m_currentTactics.enable && mainCameraBrain.m_DefaultBlend.m_Style == CinemachineBlendDefinition.Style.Cut && m_currentTactics is WorldCommonCameraTacticsManager worldCommonCameraTacticsManager2)
		{
			worldCommonCameraTacticsManager2.TryGoToNextCamera();
		}
		m_isBlend = flag;
		for (int j = 0; j < tacticsList.Count; j++)
		{
			if (tacticsList.get_Item(j) != null)
			{
				if (tacticsList.get_Item(j).cineMachineCamera.IsNull())
				{
					removeTacticsList.Add(tacticsList.get_Item(j));
				}
				else
				{
					tacticsList.get_Item(j)?.RefreshLastFrameEnable();
				}
			}
		}
		foreach (NewCameraTacticsBase removeTactics in removeTacticsList)
		{
			RemoveTactics(removeTactics);
		}
		removeTacticsList.Clear();
		m_CameraCollider.Tick(Time.deltaTime);
	}

	private void UpdateCameraDirectionAssist()
	{
		if (OpenCameraDirectionAssist)
		{
			if (isHeroMoving && newWorldInputAxis.sqrMagnitude < 0.04f)
			{
				movingDuration += Time.deltaTime;
				if (movingDuration >= BattleConfigManager.Data.cameraDirectionAssistDelay && !isOpeningCameraDirectionAssist)
				{
					isOpeningCameraDirectionAssist = true;
					cameraRecenterVelocity = 0f;
				}
			}
			else
			{
				movingDuration = 0f;
				isOpeningCameraDirectionAssist = false;
			}
		}
		else
		{
			isOpeningCameraDirectionAssist = false;
			movingDuration = 0f;
		}
		newWorldInputAxis = Vector2.zero;
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics != null && tactics.cameraType == ECameraType.NewWorld && !(tactics.pov == null) && isOpeningCameraDirectionAssist && EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity)
		{
			Vector3 forward = tactics.cineMachineCamera.transform.forward;
			forward.y = 0f;
			forward.Normalize();
			Vector3 forward2 = aliveEntity.transform.forward;
			forward2.y = 0f;
			forward2.Normalize();
			float num = Vector3.Angle(forward, forward2);
			float cameraDirectionAssistSpeed = BattleConfigManager.Data.cameraDirectionAssistSpeed;
			if (num < BattleConfigManager.Data.cameraDirectionAssistMinAngle - BattleConfigManager.Data.cameraDirectionAssistBufferAngle || num > BattleConfigManager.Data.cameraDirectionAssistMaxAngle + BattleConfigManager.Data.cameraDirectionAssistBufferAngle)
			{
				cameraDirectionAssistSpeed = 0f;
			}
			else if (num < BattleConfigManager.Data.cameraDirectionAssistMinAngle)
			{
				float num2 = (BattleConfigManager.Data.cameraDirectionAssistMinAngle - num) / BattleConfigManager.Data.cameraDirectionAssistBufferAngle;
				cameraDirectionAssistSpeed = BattleConfigManager.Data.cameraDirectionAssistSpeed * (1f - num2);
			}
			else if (num > BattleConfigManager.Data.cameraDirectionAssistMaxAngle)
			{
				float num3 = (num - BattleConfigManager.Data.cameraDirectionAssistMaxAngle) / BattleConfigManager.Data.cameraDirectionAssistBufferAngle;
				cameraDirectionAssistSpeed = BattleConfigManager.Data.cameraDirectionAssistSpeed * (1f - num3);
			}
			else
			{
				cameraDirectionAssistSpeed = BattleConfigManager.Data.cameraDirectionAssistSpeed;
			}
			float target = Mathf.Atan2(forward2.x, forward2.z) * 57.29578f;
			float value = tactics.pov.m_HorizontalAxis.Value;
			cameraRecenterVelocity = Mathf.Lerp(cameraRecenterVelocity, cameraDirectionAssistSpeed, Time.deltaTime * 10f);
			float value2 = Mathf.MoveTowardsAngle(value, target, cameraRecenterVelocity * Time.deltaTime);
			tactics.pov.m_HorizontalAxis.Value = value2;
		}
	}

	private void BattleStateChange(EBattleEvents id, VarList args)
	{
		EBattleFieldState eBattleFieldState = (EBattleFieldState)args.GetInt(1);
		switch ((EBattleFieldType)args.GetInt(3))
		{
		case EBattleFieldType.WorldImmediateBattle:
			switch (eBattleFieldState)
			{
			case EBattleFieldState.EnterState:
				uiCanScaleView = true;
				worldCanScaleView = true;
				isNeedShowFace = false;
				break;
			case EBattleFieldState.FinishState:
			case EBattleFieldState.InterruptExitState:
				uiCanScaleView = true;
				worldCanScaleView = true;
				isNeedShowFace = true;
				break;
			}
			break;
		case EBattleFieldType.PetFightBatle:
			switch (eBattleFieldState)
			{
			case EBattleFieldState.EnterState:
				uiCanScaleView = false;
				worldCanScaleView = false;
				isNeedShowFace = false;
				break;
			case EBattleFieldState.FinishState:
			case EBattleFieldState.InterruptExitState:
				uiCanScaleView = true;
				worldCanScaleView = true;
				isNeedShowFace = true;
				break;
			}
			break;
		}
	}

	private void OnLateCutWorldStart(EGameFlowEvent id, VarList args)
	{
		SetMainCameraClearFlags(CameraClearFlags.Skybox);
	}

	private void OnCameraCut(CinemachineBrain arg0)
	{
		for (int num = SingletonMono<CameraManager>.p_instance.tacticsList.Count - 1; num >= 0; num--)
		{
			NewCameraTacticsBase newCameraTacticsBase = SingletonMono<CameraManager>.p_instance.tacticsList.get_Item(num);
			if (newCameraTacticsBase == m_currentTactics)
			{
				if (!(m_currentTactics is WorldCommonCameraTacticsManager worldCommonCameraTacticsManager) || !worldCommonCameraTacticsManager.TryGoToNextCamera())
				{
					newCameraTacticsBase?.OnSwitchEnterFinish();
					cameraSwicthStateHandler?.Invoke(newCameraTacticsBase, ECameraSwitchState.SwitchEnterFinish);
					if (openDebugLog)
					{
						AppendActivityMessage(newCameraTacticsBase.GetNameWithType() + ":cut进入");
						AppendActivityMessage(newCameraTacticsBase.GetNameWithType() + ":进入完成");
					}
				}
			}
			else if (newCameraTacticsBase == m_lastTactics)
			{
				newCameraTacticsBase?.OnSwitchExitFinish();
				cameraSwicthStateHandler?.Invoke(newCameraTacticsBase, ECameraSwitchState.SwitchExitFinish);
				if (openDebugLog)
				{
					AppendActivityMessage(newCameraTacticsBase.GetNameWithType() + ":退出完成");
				}
			}
		}
	}

	private void OnCameraActivated(ICinemachineCamera to, ICinemachineCamera from)
	{
		NewCameraTacticsBase tacticsByCamera = GetTacticsByCamera(from, isForce: false);
		NewCameraTacticsBase tacticsByCamera2 = GetTacticsByCamera(to);
		CinemachineVirtualCamera cinemachineVirtualCamera = from as CinemachineVirtualCamera;
		m_lastTactics = m_currentTactics;
		m_currentTactics = tacticsByCamera2;
		isPassiveSwitchExit = cinemachineVirtualCamera != null && cinemachineVirtualCamera.enabled;
		if (openDebugLog)
		{
			AppendActivityMessage(tacticsByCamera2.GetNameWithType() + ":激活了");
		}
		tacticsByCamera2?.OnSwitchEnter();
		cameraSwicthStateHandler?.Invoke(tacticsByCamera2, ECameraSwitchState.SwitchEnter);
		if (openDebugLog)
		{
			AppendActivityMessage(tacticsByCamera2.GetNameWithType() + ":开始进入");
		}
		tacticsByCamera?.OnSwitchExit();
		cameraSwicthStateHandler?.Invoke(tacticsByCamera, ECameraSwitchState.SwitchExit);
		if (openDebugLog)
		{
			AppendActivityMessage(tacticsByCamera.GetNameWithType() + ":开始退出");
		}
	}

	public static void RegisterBlendOverrideResolver(BlendOverrideResolver resolver)
	{
		if (resolver != null && !s_BlendOverrideResolvers.Contains(resolver))
		{
			s_BlendOverrideResolvers.Add(resolver);
		}
	}

	public static void UnregisterBlendOverrideResolver(BlendOverrideResolver resolver)
	{
		if (resolver != null)
		{
			s_BlendOverrideResolvers.Remove(resolver);
		}
	}

	private static bool TryResolveRegisteredBlendOverride(NewCameraTacticsBase fromTactics, NewCameraTacticsBase toTactics, out CinemachineBlendDefinition blend)
	{
		for (int num = s_BlendOverrideResolvers.Count - 1; num >= 0; num--)
		{
			if (s_BlendOverrideResolvers.get_Item(num)(fromTactics, toTactics, out blend))
			{
				return true;
			}
		}
		blend = default;
		return false;
	}

	private CinemachineBlendDefinition OnGetBlendOverride(ICinemachineCamera fromvcam, ICinemachineCamera tovcam, CinemachineBlendDefinition defaultblend, MonoBehaviour owner)
	{
		if (fromvcam == null || tovcam == null)
		{
			return defaultblend;
		}
		if (owner != mainCameraBrain)
		{
			return defaultblend;
		}
		NewCameraTacticsBase tacticsByCamera = GetTacticsByCamera(fromvcam as CinemachineVirtualCamera, isForce: false);
		NewCameraTacticsBase tacticsByCamera2 = GetTacticsByCamera(tovcam as CinemachineVirtualCamera);
		if (tacticsByCamera == null || tacticsByCamera2 == null)
		{
			return defaultblend;
		}
		if (TryResolveRegisteredBlendOverride(tacticsByCamera, tacticsByCamera2, out var blend))
		{
			return blend;
		}
		if (tacticsByCamera.TryOverrideOutgoingBlend(tacticsByCamera2, out var blend2))
		{
			return blend2;
		}
		if (tacticsByCamera2.TryOverrideIncomingBlend(tacticsByCamera, out blend2))
		{
			return blend2;
		}
		bool flag = tacticsByCamera2.IsForceEnterBlendOnce();
		CameraBlendData cameraBlendData = (flag ? null : GetBlendConfigWithTwoCameras(tacticsByCamera.cameraType, tacticsByCamera2.cameraType));
		if (cameraBlendData != null)
		{
			if (!cameraBlendData.useDefault)
			{
				return GetCinemachineBlendDefinition(cameraBlendData.style, cameraBlendData.blendTime, cameraBlendData.blendCurve);
			}
			return defaultblend;
		}
		if (WorldCameraManager.TryGetTaskCameraGazePreemptBlend(tacticsByCamera, tacticsByCamera2, out var blend3))
		{
			return blend3;
		}
		bool flag2 = tacticsByCamera2.lastFrameEnable && !flag;
		NewCameraTacticsBase newCameraTacticsBase = (flag2 ? tacticsByCamera : tacticsByCamera2);
		if (openDebugLog)
		{
			AppendActivityMessage(newCameraTacticsBase.GetNameWithType() + ":" + (flag2 ? "自然退出" : "切入"));
		}
		ApplyBlendHint(tacticsByCamera, tacticsByCamera2, newCameraTacticsBase, flag2);
		return ResolveBlendDefinition(newCameraTacticsBase, flag2, defaultblend);
	}

	private void ApplyBlendHint(NewCameraTacticsBase fromTactics, NewCameraTacticsBase toTactics, NewCameraTacticsBase hintSource, bool isNaturalExit)
	{
		if (hintSource.blendHintDefinitionCustom.IsValid)
		{
			BlendHintDefinitionCustom blendHintDefinitionCustom = hintSource.blendHintDefinitionCustom;
			fromTactics.cineMachineCamera.m_Transitions.m_InheritPosition = blendHintDefinitionCustom.inheritPosition;
			fromTactics.cineMachineCamera.m_Transitions.m_BlendHint = blendHintDefinitionCustom.blendType;
			toTactics.cineMachineCamera.m_Transitions.m_InheritPosition = blendHintDefinitionCustom.inheritPosition;
			toTactics.cineMachineCamera.m_Transitions.m_BlendHint = blendHintDefinitionCustom.blendType;
			return;
		}
		bool flag = fromTactics.defaultConfig != null && fromTactics.defaultConfig.exitBlendData.inheritPosition;
		if (toTactics.defaultConfig != null)
		{
			toTactics.cineMachineCamera.m_Transitions.m_BlendHint = toTactics.defaultConfig.blendType;
			flag |= toTactics.defaultConfig.enterBlendData.inheritPosition;
		}
		if (isNaturalExit || toTactics.defaultConfig != null)
		{
			toTactics.cineMachineCamera.m_Transitions.m_InheritPosition = flag;
		}
	}

	private CinemachineBlendDefinition ResolveBlendDefinition(NewCameraTacticsBase source, bool isNaturalExit, CinemachineBlendDefinition fallback)
	{
		if (source.blendDefinitionCustom.IsValid)
		{
			return GetCinemachineBlendDefinition(source.blendDefinitionCustom.m_Style, source.blendDefinitionCustom.BlendTime, source.blendDefinitionCustom.m_CustomCurve);
		}
		if (source.defaultConfig == null)
		{
			return fallback;
		}
		CameraBlendData blendData = (isNaturalExit ? source.defaultConfig.exitBlendData : source.defaultConfig.enterBlendData);
		return GetCinemachineBlendDefinition(blendData);
	}

	private CameraBlendData GetBlendConfigWithTwoCameras(ECameraType from, ECameraType to)
	{
		for (int i = 0; i < m_cameraConfig.customBlend.Count; i++)
		{
			CameraCustomBlendData cameraCustomBlendData = m_cameraConfig.customBlend.get_Item(i);
			if (cameraCustomBlendData.fromCameraType == ECameraType.All && cameraCustomBlendData.toCameraType == ECameraType.All)
			{
				Debug.LogError("All CameraType can not be blend! 哪个老六配的！！！！");
				return null;
			}
			if (cameraCustomBlendData.fromCameraType == ECameraType.All && cameraCustomBlendData.toCameraType == to)
			{
				return cameraCustomBlendData.blendData;
			}
			if (cameraCustomBlendData.toCameraType == ECameraType.All && cameraCustomBlendData.fromCameraType == from)
			{
				return cameraCustomBlendData.blendData;
			}
			if (cameraCustomBlendData.fromCameraType == from && cameraCustomBlendData.toCameraType == to)
			{
				return cameraCustomBlendData.blendData;
			}
		}
		return null;
	}

	private CinemachineBlendDefinition GetCinemachineBlendDefinition(CameraBlendData blendData)
	{
		return GetCinemachineBlendDefinition(blendData.style, blendData.blendTime, blendData.blendCurve);
	}

	private static CinemachineBlendDefinition GetCinemachineBlendDefinition(CinemachineBlendDefinition.Style style, float blendTime, AnimationCurve blendCurve)
	{
		CinemachineBlendDefinition result = new CinemachineBlendDefinition(style, blendTime);
		result.m_CustomCurve = blendCurve;
		return result;
	}

	private static ForeignManagedCameraTacticsManager CreateForeignManagedTactics(GameObject cinemachineCameraPrefab)
	{
		RemoveTacticsWithType(ECameraType.ForeignManaged);
		return CreateTactics<ForeignManagedCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.ForeignManaged, isAutoDispose: false, isSetParent: false);
	}

	private static void TrySyncDampingOverrideOnCreate(NewCameraTacticsBase tactics)
	{
		if (tactics != null && IsDampingOverridden && DampingOverrideTargetTypes.Contains(tactics.cameraType))
		{
			tactics.ApplyDampingOverride(s_overrideDamping);
		}
	}

	public static void AppendActivityMessage(string message)
	{
		s_activityMessage.AppendLine(message);
	}

	public static T CreateTactics<T>(GameObject cinemachineCameraPrefab, ECameraType cameraType, bool isAutoDispose = false, bool isSetParent = true, bool canSwitchSame = false) where T : NewCameraTacticsBase
	{
		SingletonMono<CameraManager>.p_instance.m_cameraConfigDic.TryGetValue(cameraType, out var value);
		NewCameraTacticsBase aliveTacticsByType = GetAliveTacticsByType(cameraType);
		NewCameraTacticsBase newCameraTacticsBase;
		if (aliveTacticsByType == null || MultiInstanceTypes.Contains(cameraType))
		{
			newCameraTacticsBase = ClassManager.Get<T>();
			if (!SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(cameraType, out var value2))
			{
				value2 = new List<NewCameraTacticsBase>();
				SingletonMono<CameraManager>.p_instance.tacticsDicByType.Add(cameraType, value2);
			}
			value2.Add(newCameraTacticsBase);
			SingletonMono<CameraManager>.p_instance.tacticsList.Add(newCameraTacticsBase);
		}
		else
		{
			newCameraTacticsBase = aliveTacticsByType;
			if (!canSwitchSame || GetTactics().cameraType != cameraType)
			{
				MJLog.LogError("[CameraPlay] 类型 {0} 不支持多实例，且使用了外部传入的相机创建，禁止重复创建", cameraType, ELogModule.CameraPlay);
				return aliveTacticsByType as T;
			}
			newCameraTacticsBase.cameraType = ECameraType.SwitchOutTemp;
			if (!SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(cameraType, out var value3))
			{
				value3 = new List<NewCameraTacticsBase>();
				SingletonMono<CameraManager>.p_instance.tacticsDicByType.Add(cameraType, value3);
			}
			value3.Remove(newCameraTacticsBase);
			if (value3.Count == 0)
			{
				SingletonMono<CameraManager>.p_instance.tacticsDicByType.Remove(cameraType);
			}
			if (!SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(ECameraType.SwitchOutTemp, out var value4))
			{
				value4 = new List<NewCameraTacticsBase>();
				SingletonMono<CameraManager>.p_instance.tacticsDicByType.Add(ECameraType.SwitchOutTemp, value4);
			}
			value4.Add(newCameraTacticsBase);
		}
		GameObject cameraNode = SingletonMono<CameraManager>.p_instance.m_cameraNode;
		newCameraTacticsBase.cameraTacticsId = GenerateRandomCameraTacticsId();
		newCameraTacticsBase.defaultConfig = value;
		newCameraTacticsBase.Initialize(cinemachineCameraPrefab, cameraNode, cameraType, isAutoDispose, isSetParent);
		newCameraTacticsBase.SetEnabled(canSwitchSame);
		TrySyncDampingOverrideOnCreate(newCameraTacticsBase);
		return newCameraTacticsBase as T;
	}

	public static T CreateTactics<T>(ECameraType cameraType, bool isAutoDispose = false) where T : NewCameraTacticsBase
	{
		if (openDebugLog)
		{
			AppendActivityMessage($"{cameraType}:新建相机");
		}
		SingletonMono<CameraManager>.p_instance.m_cameraConfigDic.TryGetValue(cameraType, out var value);
		if (value != null)
		{
			NewCameraTacticsBase aliveTacticsByType = GetAliveTacticsByType(cameraType);
			if (aliveTacticsByType != null && !MultiInstanceTypes.Contains(cameraType))
			{
				return aliveTacticsByType as T;
			}
			GameObject cameraNode = SingletonMono<CameraManager>.p_instance.m_cameraNode;
			if (openDebugLog)
			{
				AppendActivityMessage($"{cameraType}:新建相机成功");
			}
			T val = ClassManager.Get<T>();
			val.cameraTacticsId = GenerateRandomCameraTacticsId();
			val.Initialize(UnityEngine.Object.Instantiate(value.obj), cameraNode, value.type, isAutoDispose);
			val.defaultConfig = value;
			val.SetPriority(value.priority);
			val.SetEnabled(isEnable: false);
			SingletonMono<CameraManager>.p_instance.tacticsList.Add(val);
			if (!SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(cameraType, out var value2))
			{
				value2 = new List<NewCameraTacticsBase>();
				SingletonMono<CameraManager>.p_instance.tacticsDicByType.Add(cameraType, value2);
			}
			value2.Add(val);
			TrySyncDampingOverrideOnCreate(val);
			return val;
		}
		if (openDebugLog)
		{
			AppendActivityMessage($"{cameraType}:新建相机失败");
		}
		return null;
	}

	public static int GenerateRandomCameraTacticsId()
	{
		return ++SingletonMono<CameraManager>.p_instance.m_randomCameraTacticsId;
	}

	public static PetBreakSkillCameraTacticsManager CreatePetBreakTactics()
	{
		return CreateTactics<PetBreakSkillCameraTacticsManager>(ECameraType.PetBreak);
	}

	public static TimelineOverCameraTacticsManager CreateTimelineOverCameraTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<TimelineOverCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.TimelineOver, isAutoDispose: true);
	}

	public static NewBigWorldCameraTacticsManager CreateBigWorldTactics()
	{
		NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = CreateTactics<NewBigWorldCameraTacticsManager>(ECameraType.NewWorld);
		newBigWorldCameraTacticsManager.SetEnabled(isEnable: true);
		return newBigWorldCameraTacticsManager;
	}

	public static StoryCameraTacticsManager CreateStoryTactics()
	{
		return CreateTactics<StoryCameraTacticsManager>(ECameraType.Story, isAutoDispose: true);
	}

	public static DormProcessCameraTacticsManager CreateHomeDormTactics()
	{
		return CreateTactics<DormProcessCameraTacticsManager>(ECameraType.HomeDorm);
	}

	public static MenuCameraTacticsManager CreateMenuTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<MenuCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.Menu, isAutoDispose: true);
	}

	public static HomeCollectCameraTacticsManager CreateHomeTactics(GameObject cinemachineCameraPrefab)
	{
		HomeCollectCameraTacticsManager homeCollectCameraTacticsManager = CreateTactics<HomeCollectCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.HomeCollect);
		homeCollectCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.EaseInOut,
			IsValid = true
		};
		homeCollectCameraTacticsManager.SetEnabled(isEnable: true);
		return homeCollectCameraTacticsManager;
	}

	public static NewCameraTacticsBase CreateCommonTactics(GameObject cinemachineCameraPrefab, bool enable, bool highPriority = false)
	{
		NewCameraTacticsBase newCameraTacticsBase = CreateTactics<NewCameraTacticsBase>(cinemachineCameraPrefab, ECameraType.Common);
		newCameraTacticsBase.blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.Cut,
			IsValid = true
		};
		newCameraTacticsBase.SetEnabled(enable);
		if (highPriority)
		{
			newCameraTacticsBase.SetPriority(10);
		}
		return newCameraTacticsBase;
	}

	public static DungeonCameraTacticsManager CreateDungeonTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<DungeonCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.Dungeon, isAutoDispose: true);
	}

	public static HomeBuildCameraTacticsManager CreateHomeBuildTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<HomeBuildCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.HomeBuild, isAutoDispose: true);
	}

	public static NpcKiBoDuelCameraTacticsManager CreateNpcKiBoDuelTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<NpcKiBoDuelCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.NpcKiBoDuel, isAutoDispose: true);
	}

	public static NpcShopCameraTacticsManager CreateNpcShopTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<NpcShopCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.NpcShop, isAutoDispose: true);
	}

	public static NpcAreaLevelCameraTacticsManager CreateNpcAreaLevelTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<NpcAreaLevelCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.NpcAreaLevel, isAutoDispose: true);
	}

	public static CustomizeCameraTacticsManager CreateCustomizeTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<CustomizeCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.Customize, isAutoDispose: true);
	}

	public static PhotoCameraTacticsManager CreatePhotoTactics(GameObject cinemachineCameraPrefab)
	{
		PhotoCameraTacticsManager photoCameraTacticsManager = CreateTactics<PhotoCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.Photo, isAutoDispose: true);
		photoCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.Cut,
			IsValid = true
		};
		photoCameraTacticsManager.SetEnabled(isEnable: true);
		return photoCameraTacticsManager;
	}

	public static PlayableCameraTacticsManager CreatePlayableTactics(GameObject cinemachineCameraPrefab)
	{
		PlayableCameraTacticsManager playableCameraTacticsManager = CreateTactics<PlayableCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.PlayAble, isAutoDispose: true);
		playableCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.Cut,
			IsValid = true
		};
		playableCameraTacticsManager.SetEnabled(isEnable: true);
		return playableCameraTacticsManager;
	}

	public static BattleCommonTacticsManager CreateBattleCommonTactics()
	{
		return CreateTactics<BattleCommonTacticsManager>(ECameraType.BattleCommon);
	}

	public static WorldCommonCameraTacticsManager CreateWorldCommonTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<WorldCommonCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.WorldCommon, isAutoDispose: true);
	}

	public static WorldCameraAnimTacticsManager CreateWorldCameraAnimTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<WorldCameraAnimTacticsManager>(cinemachineCameraPrefab, ECameraType.WorldCameraAnim, isAutoDispose: true);
	}

	public static PetUltimateSkillCommonTacticsManager CreatPetCommonTactics()
	{
		return CreateTactics<PetUltimateSkillCommonTacticsManager>(ECameraType.PetCommon);
	}

	public static PetCatchTacticsManager CreatPetCatchTactics()
	{
		return CreateTactics<PetCatchTacticsManager>(ECameraType.PetCatch);
	}

	public static TaskWorldCameraGazeTacticsManager CreateTaskWorldCameraGazeTactics()
	{
		return CreateTactics<TaskWorldCameraGazeTacticsManager>(ECameraType.TaskWorldCameraGaze);
	}

	public static LookAtCameraTacticsManager CreateLookAtTactics()
	{
		LookAtCameraTacticsManager lookAtCameraTacticsManager = CreateTactics<LookAtCameraTacticsManager>(ECameraType.LookAt);
		lookAtCameraTacticsManager.SetSelfEnable(isEnable: false);
		return lookAtCameraTacticsManager;
	}

	public static RiderCameraTacticsManager CreateRiderTactics()
	{
		return CreateTactics<RiderCameraTacticsManager>(ECameraType.Rider);
	}

	public static SoftLockCameraTacticsManager CreateSoftLockTactics(GameObject cinemachineCameraPrefab)
	{
		return CreateTactics<SoftLockCameraTacticsManager>(cinemachineCameraPrefab, ECameraType.SoftLock, isAutoDispose: true);
	}

	public static BirdViewCameraTacticsManager CreateBirdViewTactics()
	{
		return CreateTactics<BirdViewCameraTacticsManager>(ECameraType.BirdView);
	}

	public static BirdViewRotateCameraTacticsManager CreateBirdViewRotateTactics()
	{
		return CreateTactics<BirdViewRotateCameraTacticsManager>(ECameraType.BirdViewRotate);
	}

	public static void RemoveTacticsWithType(ECameraType type)
	{
		if (!SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(type, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num) != null && !value.get_Item(num).cineMachineCamera.IsNull())
			{
				NewCameraTacticsBase tactics = value.get_Item(num);
				value.RemoveAt(num);
				if (value.Count == 0)
				{
					SingletonMono<CameraManager>.p_instance.tacticsDicByType.Remove(type);
				}
				RemoveTactics(tactics);
				return;
			}
			NewCameraTacticsBase newCameraTacticsBase = value.get_Item(num);
			value.RemoveAt(num);
			SingletonMono<CameraManager>.p_instance.tacticsList.Remove(newCameraTacticsBase);
			ClassManager.Free(newCameraTacticsBase);
		}
		SingletonMono<CameraManager>.p_instance.tacticsDicByType.Remove(type);
	}

	public static void RemoveAllTacticsWithType(ECameraType type)
	{
		if (SingletonMono<CameraManager>.p_instance == null || !SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(type, out var value))
		{
			return;
		}
		List<NewCameraTacticsBase> list = new List<NewCameraTacticsBase>(value.Count);
		for (int i = 0; i < value.Count; i++)
		{
			NewCameraTacticsBase newCameraTacticsBase = value.get_Item(i);
			if (newCameraTacticsBase == null || newCameraTacticsBase.cineMachineCamera.IsNull())
			{
				SingletonMono<CameraManager>.p_instance.tacticsList.Remove(newCameraTacticsBase);
				if (newCameraTacticsBase != null)
				{
					ClassManager.Free(newCameraTacticsBase);
				}
			}
			else
			{
				list.Add(newCameraTacticsBase);
			}
		}
		SingletonMono<CameraManager>.p_instance.tacticsDicByType.Remove(type);
		for (int j = 0; j < list.Count; j++)
		{
			RemoveTactics(list.get_Item(j));
		}
	}

	public static void RemoveTactics(NewCameraTacticsBase tactics)
	{
		if (tactics == null)
		{
			return;
		}
		if (SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(tactics.cameraType, out var value))
		{
			value.Remove(tactics);
			if (value.Count == 0)
			{
				SingletonMono<CameraManager>.p_instance.tacticsDicByType.Remove(tactics.cameraType);
			}
		}
		SingletonMono<CameraManager>.p_instance.tacticsList.Remove(tactics);
		if (!tactics.cineMachineCamera.IsNull())
		{
			VirtualCameraInputProvider virtualCameraInputProvider = tactics.cineMachineCamera?.GetComponent<VirtualCameraInputProvider>();
			if (virtualCameraInputProvider != null)
			{
				virtualCameraInputProvider.XYAxisName = "";
				virtualCameraInputProvider.ZAxisName = "";
				virtualCameraInputProvider.enabled = false;
			}
		}
		ClassManager.Free(tactics);
	}

	public static NewCameraTacticsBase GetAliveTacticsByType(ECameraType cameraType)
	{
		List<NewCameraTacticsBase> allAliveTacticsByType = GetAllAliveTacticsByType(cameraType);
		if (allAliveTacticsByType == null || allAliveTacticsByType.Count == 0)
		{
			return null;
		}
		return allAliveTacticsByType.get_Item(allAliveTacticsByType.Count - 1);
	}

	public static List<NewCameraTacticsBase> GetAllAliveTacticsByType(ECameraType cameraType)
	{
		if (SingletonMono<CameraManager>.p_instance == null)
		{
			return null;
		}
		if (!SingletonMono<CameraManager>.p_instance.tacticsDicByType.TryGetValue(cameraType, out var value))
		{
			return null;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num) == null || value.get_Item(num).cineMachineCamera.IsNull())
			{
				NewCameraTacticsBase newCameraTacticsBase = value.get_Item(num);
				value.RemoveAt(num);
				SingletonMono<CameraManager>.p_instance.tacticsList.Remove(newCameraTacticsBase);
				if (newCameraTacticsBase != null)
				{
					ClassManager.Free(newCameraTacticsBase);
				}
			}
		}
		if (value.Count == 0)
		{
			SingletonMono<CameraManager>.p_instance.tacticsDicByType.Remove(cameraType);
			return null;
		}
		return value;
	}

	public static NewCameraTacticsBase GetTactics(int cameraTacticsId)
	{
		if (SingletonMono<CameraManager>.p_instance == null)
		{
			return null;
		}
		for (int i = 0; i < SingletonMono<CameraManager>.p_instance.tacticsList.Count; i++)
		{
			NewCameraTacticsBase newCameraTacticsBase = SingletonMono<CameraManager>.p_instance.tacticsList.get_Item(i);
			if (newCameraTacticsBase != null && !newCameraTacticsBase.cineMachineCamera.IsNull() && newCameraTacticsBase.cameraTacticsId == cameraTacticsId)
			{
				return newCameraTacticsBase;
			}
		}
		return null;
	}

	public static NewCameraTacticsBase GetTactics(ECameraType cameraType)
	{
		return GetAliveTacticsByType(cameraType);
	}

	public static NewCameraTacticsBase GetTactics()
	{
		if (SingletonMono<CameraManager>.p_instance == null || SingletonMono<CameraManager>.p_instance.m_currentTactics == null)
		{
			return null;
		}
		return SingletonMono<CameraManager>.p_instance.m_currentTactics;
	}

	public static NewCameraTacticsBase GetLastTactics()
	{
		if (SingletonMono<CameraManager>.p_instance == null || SingletonMono<CameraManager>.p_instance.m_lastTactics == null)
		{
			return null;
		}
		return SingletonMono<CameraManager>.p_instance.m_lastTactics;
	}

	public static NewCameraTacticsBase GetTactics(CinemachineVirtualCamera virtualCamera)
	{
		if (SingletonMono<CameraManager>.p_instance == null)
		{
			return null;
		}
		foreach (KeyValuePair<ECameraType, List<NewCameraTacticsBase>> item in SingletonMono<CameraManager>.p_instance.tacticsDicByType)
		{
			foreach (NewCameraTacticsBase item2 in item.Value)
			{
				if (item2.GetVirtualCamera() == virtualCamera)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public static ECameraType GetTacticsType()
	{
		return GetTactics()?.cameraType ?? ECameraType.None;
	}

	public static NewCameraTacticsBase GetTacticsByCamera(ICinemachineCamera cinemachine, bool isForce = true)
	{
		if (cinemachine == null)
		{
			return null;
		}
		CinemachineVirtualCamera cinemachineVirtualCamera = cinemachine as CinemachineVirtualCamera;
		foreach (NewCameraTacticsBase tactics in SingletonMono<CameraManager>.p_instance.tacticsList)
		{
			if (tactics.cineMachineCamera == cinemachineVirtualCamera)
			{
				if (tactics.cameraType == ECameraType.ForeignManaged && GetTactics() != tactics && !isForce)
				{
					return null;
				}
				return tactics;
			}
		}
		if (isForce && cinemachine is CinemachineVirtualCamera && (bool)cinemachine.VirtualCameraGameObject)
		{
			return CreateForeignManagedTactics(cinemachine.VirtualCameraGameObject);
		}
		return null;
	}

	public static CinemachineVirtualCameraBase GetCurrentCamera()
	{
		return GetTactics()?.cineMachineCamera;
	}

	public static bool IsCameraBusy()
	{
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics != null && tactics.cameraType == ECameraType.NewWorld && !IsBlending)
		{
			return false;
		}
		return true;
	}

	public static bool IsBattleCamera(ECameraType type)
	{
		if (type != ECameraType.NewWorld)
		{
			return type == ECameraType.PetBreak;
		}
		return true;
	}

	public static bool IsCurrentCamera(ECameraType type)
	{
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics == null)
		{
			return false;
		}
		return tactics.cameraType == type;
	}

	public static void SetBrainBlendStyle(int blendStyle)
	{
		SetBrainBlendStyle((CinemachineBlendDefinition.Style)blendStyle);
	}

	public static void SetBrainBlendStyle(CinemachineBlendDefinition.Style blendStyle)
	{
		SingletonMono<CameraManager>.p_instance.mainCameraBrain.m_DefaultBlend.m_Style = blendStyle;
	}

	public static void SetBrainBlendTime(float blendTime)
	{
		SingletonMono<CameraManager>.p_instance.mainCameraBrain.m_DefaultBlend.m_Time = blendTime;
	}

	public static void SetBrainBlendCurve(AnimationCurve curve)
	{
		if (curve != null)
		{
			SingletonMono<CameraManager>.p_instance.mainCameraBrain.m_DefaultBlend.m_CustomCurve = curve;
			SingletonMono<CameraManager>.p_instance.mainCameraBrain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.Custom;
		}
	}

	public void AccelerateCurrentBlend(float fastForwardSeconds)
	{
		if (mainCameraBrain == null || !mainCameraBrain.IsBlending || m_customFastBlend)
		{
			return;
		}
		CinemachineBlend activeBlend = mainCameraBrain.ActiveBlend;
		if (activeBlend == null || activeBlend.BlendCurve == null)
		{
			return;
		}
		float timeInBlend = activeBlend.TimeInBlend;
		float duration = activeBlend.Duration;
		if (!(timeInBlend >= duration) && !(duration <= 0f))
		{
			float num = timeInBlend / duration;
			float blendWeight = activeBlend.BlendWeight;
			AnimationCurve animationCurve = new AnimationCurve();
			animationCurve.AddKey(new Keyframe(num, blendWeight));
			float value = num + fastForwardSeconds / duration;
			value = Mathf.Clamp01(value);
			animationCurve.AddKey(new Keyframe(value, 1f));
			if (value < 1f)
			{
				animationCurve.AddKey(new Keyframe(1f, 1f));
			}
			activeBlend.BlendCurve = animationCurve;
			mainCameraBrain.ActiveBlend = activeBlend;
			m_customFastBlend = true;
		}
	}

	public static bool CopyCameraParam(ECameraType source, ECameraType target, bool onlyPov, bool copyDefaultParam = true, bool copyPosition = false, bool useDefaultParamFov = false)
	{
		NewCameraTacticsBase tactics = GetTactics(source);
		NewCameraTacticsBase tactics2 = GetTactics(target);
		if (tactics == null || tactics2 == null)
		{
			return false;
		}
		CinemachineVirtualCamera cineMachineCamera = tactics.cineMachineCamera;
		CinemachineVirtualCamera cineMachineCamera2 = tactics2.cineMachineCamera;
		if (cineMachineCamera == null || cineMachineCamera2 == null)
		{
			return false;
		}
		if (cineMachineCamera == cineMachineCamera2)
		{
			return true;
		}
		if (!onlyPov)
		{
			cineMachineCamera2.m_Lens.FieldOfView = (useDefaultParamFov ? tactics.DefaultFOV : cineMachineCamera.m_Lens.FieldOfView);
			cineMachineCamera2.m_Lens.Dutch = cineMachineCamera.m_Lens.Dutch;
		}
		if (!onlyPov)
		{
			CinemachineFramingTransposer cinemachineComponent = cineMachineCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
			CinemachineFramingTransposer cinemachineComponent2 = cineMachineCamera2.GetCinemachineComponent<CinemachineFramingTransposer>();
			if (cinemachineComponent != null && cinemachineComponent2 != null)
			{
				cinemachineComponent2.m_TrackedObjectOffset = cinemachineComponent.m_TrackedObjectOffset;
				cinemachineComponent2.m_CameraDistance = cinemachineComponent.m_CameraDistance;
			}
			CinemachineCameraOffset component = cineMachineCamera.GetComponent<CinemachineCameraOffset>();
			CinemachineCameraOffset component2 = cineMachineCamera2.GetComponent<CinemachineCameraOffset>();
			if ((bool)component && (bool)component2)
			{
				component2.m_Offset = component.m_Offset;
				component2.m_ApplyAfter = component.m_ApplyAfter;
			}
			else if ((bool)component2)
			{
				component2.m_Offset = Vector3.zero;
				component2.m_ApplyAfter = CinemachineCore.Stage.Body;
			}
			else if ((bool)component)
			{
				component2 = cineMachineCamera2.gameObject.AddComponent<CinemachineCameraOffset>();
				component2.m_Offset = component.m_Offset;
				component2.m_ApplyAfter = component.m_ApplyAfter;
			}
		}
		CinemachinePOV cinemachineComponent3 = cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		CinemachinePOV cinemachineComponent4 = cineMachineCamera2.GetCinemachineComponent<CinemachinePOV>();
		if (cinemachineComponent3 != null && cinemachineComponent4 != null)
		{
			cinemachineComponent4.m_VerticalAxis.Value = cinemachineComponent3.m_VerticalAxis.Value;
			cinemachineComponent4.m_HorizontalAxis.Value = cinemachineComponent3.m_HorizontalAxis.Value;
			if (copyDefaultParam)
			{
				tactics2.SetPovDefaultParams(tactics);
			}
		}
		if (copyDefaultParam)
		{
			tactics2.SetDefaultParams(tactics);
		}
		if (copyPosition)
		{
			cineMachineCamera2.transform.position = cineMachineCamera.transform.position;
		}
		return true;
	}

	public static void SetFollowTarget(Transform followTarget)
	{
		SingletonMono<CameraManager>.p_instance.m_followTransform = followTarget;
		if (followTarget != null)
		{
			SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform.position = followTarget.position;
			SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform.rotation = followTarget.rotation;
		}
	}

	public static void SetCustomFollowPosition(Vector3 position, Quaternion rotation)
	{
		SingletonMono<CameraManager>.p_instance.m_followTransform = null;
		SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform.position = position;
		SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform.position = position;
	}

	public static void SetLookAtFollowLerpSpeed(float speed)
	{
		lookAtLerpSpeed = speed;
	}

	public static void SetSoftZoneHeight(float height, bool reset = false)
	{
		if (SingletonMono<CameraManager>.p_instance.m_currentTactics != null)
		{
			SingletonMono<CameraManager>.p_instance.m_currentTactics.SetSoftZoneHeight(height, reset);
		}
	}

	public static void SetHaveCameraEffect(bool haveCameraEffect)
	{
		if (haveCameraEffect)
		{
			m_haveCameraEffectCount++;
		}
		else
		{
			m_haveCameraEffectCount = MyMath.Max(0, m_haveCameraEffectCount - 1);
		}
	}

	public static void BirdViewRotateEaseToInitial()
	{
		(GetTactics(ECameraType.BirdViewRotate) as BirdViewRotateCameraTacticsManager)?.EaseToInitial();
	}

	public static void BirdViewRotateEaseToBest()
	{
		(GetTactics(ECameraType.BirdViewRotate) as BirdViewRotateCameraTacticsManager)?.EaseToBest();
	}

	public static BirdViewRotateNewCameraTacticsManager CreateBirdViewRotateNewTactics()
	{
		return CreateTactics<BirdViewRotateNewCameraTacticsManager>(ECameraType.BirdViewRotateNew);
	}

	public static void BirdViewRotateNewEaseToInitial()
	{
		(GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager)?.EaseToInitial();
	}

	public static void BirdViewRotateNewEaseToBest()
	{
		(GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager)?.EaseToBest();
	}

	public static LastKillCameraTacticsManager CreateLastKillTactics()
	{
		return CreateTactics<LastKillCameraTacticsManager>(ECameraType.LastKill);
	}

	public static void SetCameraForbidInput(bool forbid, CameraForbidInputReason reason)
	{
		if (forbid)
		{
			SingletonMono<CameraManager>.p_instance.m_forbidInputReasons.Add(reason);
		}
		else
		{
			SingletonMono<CameraManager>.p_instance.m_forbidInputReasons.Remove(reason);
		}
	}

	public static void SetControlCameraWithMouse(bool value, CameraForbidInputReason reason = CameraForbidInputReason.Common)
	{
		SetCameraForbidInput(!value, reason);
	}

	public static void SetUpdateIntervalFrame(float precent)
	{
		m_cameraIntervalFrame = Mathf.CeilToInt(100f / precent) * m_cameraOriginFrame;
		m_rndFrame = UnityEngine.Random.Range(0, m_cameraIntervalFrame);
		m_updatePause = Mathf.Approximately(precent, 0f);
		if (precent < 100f)
		{
			MJLog.LogError("不处于相机合理更新频率范围-{0}", precent, ELogModule.Entity);
		}
	}

	public static void SetCollisionIntervalFrame(float precent)
	{
		m_collisionIntervalFrame = Mathf.CeilToInt(100f / precent) * m_collisionOriginFrame;
		m_collisionRndFrame = UnityEngine.Random.Range(0, m_collisionIntervalFrame);
		m_collisionPause = Mathf.Approximately(precent, 0f);
	}

	public void OnCameraAxisInput(ICinemachineCamera vcam, int axis, float axisValue)
	{
		if (axis != 0 && axis != 1)
		{
			return;
		}
		NewCameraTacticsBase tactics = GetTactics(ECameraType.SoftLock);
		if (tactics == null || vcam != tactics.cineMachineCamera)
		{
			if (Mathf.Abs(axisValue) > BattleConfigManager.Data.inputInterruptCameraBlendThreshold)
			{
				AddOverMoveCamera(vcam);
			}
			NewCameraTacticsBase tactics2 = GetTactics(ECameraType.NewWorld);
			if (tactics2 != null && vcam == tactics2.cineMachineCamera)
			{
				newWorldInputAxis.set_Item(axis, axisValue);
			}
		}
	}

	public void OnCharacterMoveChanged(bool isMoving)
	{
		isHeroMoving = isMoving;
	}

	public void AddOverMoveCamera(ICinemachineCamera vcam)
	{
		if (!m_overMoveCameras.Contains(vcam))
		{
			m_overMoveCameras.Add(vcam);
		}
	}

	public bool HasOverMoveCamera(CinemachineBlend blend = null)
	{
		if (blend == null)
		{
			return false;
		}
		if (m_overMoveCameras.Count <= 0)
		{
			return false;
		}
		NewCameraTacticsBase tactics = GetTactics(ECameraType.SoftLock);
		if (tactics != null && tactics.cineMachineCamera != null && (blend.CamA == tactics.cineMachineCamera || blend.CamB == tactics.cineMachineCamera))
		{
			return false;
		}
		if (m_overMoveCameras.Contains(blend.CamB))
		{
			return !m_overMoveCameras.Contains(blend.CamA);
		}
		return false;
	}

	public void ClearOverMoveCamera()
	{
		m_overMoveCameras.Clear();
		if (!mainCameraBrain.IsBlending)
		{
			m_customFastBlend = false;
		}
	}

	public static void SetCursor(bool isShow)
	{
		if (!isShow && Application.isEditor && MultiPlatformMgr.platform == EPlatform.Mobile)
		{
			isShow = true;
		}
		bool flag = isShow && !showCursor && RuntimeConfigurationManager.IsCloudGame && MultiPlatformMgr.platform == EPlatform.Standalone && !InputManager.IsEnableGamePad;
		showCursor = isShow;
		if (showCursor)
		{
			UCursor.visible = true;
			UCursor.lockState = CursorLockMode.None;
			if (flag)
			{
				Mouse.current?.WarpCursorPosition(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f));
			}
		}
		else
		{
			UCursor.visible = false;
			if (!InputManager.IsEnableGamePad)
			{
				UCursor.lockState = CursorLockMode.Locked;
			}
		}
		if (InputManager.IsEnableGamePad)
		{
			UCursor.visible = false;
			InputManager.SetVirtualCursorVisible(isEnable: false);
		}
		else
		{
			InputManager.SetVirtualCursorVisible(isEnable: false);
		}
		UIManager.gamepadConfigMap.UpdateVirtualCursorVisibility();
	}

	public static void SetVirtualCursor(bool isShow)
	{
		if (InputManager.IsEnableGamePad)
		{
			if (isShow)
			{
				UCursor.visible = SingletonMono<InputManager>.Instance?.VirtualMouseInput?.isUsingSystemCursor == true;
				UCursor.lockState = CursorLockMode.None;
				InputManager.SetVirtualMouseEnable(isEnable: true);
				InputManager.SetVirtualCursorVisible(isEnable: true);
			}
			else
			{
				UCursor.visible = false;
				InputManager.SetVirtualMouseEnable(isEnable: false);
				InputManager.SetVirtualCursorVisible(isEnable: false);
			}
		}
	}

	public static void SetVirtualCursorUseSystemCursor(bool useSystemCursor)
	{
		VirtualMouseInput virtualMouseInput = SingletonMono<InputManager>.Instance?.VirtualMouseInput;
		if (virtualMouseInput == null)
		{
			return;
		}
		VirtualMouseInput.CursorMode cursorMode = (useSystemCursor ? VirtualMouseInput.CursorMode.HardwareCursorIfAvailable : VirtualMouseInput.CursorMode.SoftwareCursor);
		if (virtualMouseInput.cursorMode != cursorMode)
		{
			virtualMouseInput.cursorMode = cursorMode;
			if (InputManager.IsEnableGamePad)
			{
				UCursor.visible = virtualMouseInput.isUsingSystemCursor && virtualMouseInput.isShowCursor;
			}
		}
	}

	public static void SetCurSorState(CursorLockMode mode)
	{
		UCursor.lockState = mode;
	}

	public static void SetMainCameraClearFlags(CameraClearFlags flags)
	{
		mainCamera.clearFlags = flags;
	}

	public static bool TrySetMainCameraState(bool isActive)
	{
		bool flag = GetMainCameraState() != isActive;
		if (flag)
		{
			SetMainCameraState(isActive);
		}
		return flag;
	}

	public static void SetMainCameraState(bool isActive)
	{
		if (isActive)
		{
			if ((bool)uiCamera)
			{
				uiCameraData.renderType = CameraRenderType.Overlay;
				if (!mainCameraData.cameraStack.Contains(uiCamera))
				{
					mainCameraData.cameraStack.Add(uiCamera);
				}
			}
			mainCamera.enabled = true;
			return;
		}
		mainCamera.enabled = false;
		if ((bool)uiCamera)
		{
			if (mainCameraData.cameraStack.Contains(uiCamera))
			{
				mainCameraData.cameraStack.Remove(uiCamera);
			}
			uiCameraData.renderType = CameraRenderType.Base;
		}
	}

	public static void SetMainCameraRenderState(bool isActive)
	{
		if (!(SingletonMono<CameraManager>.p_instance == null) && !(mainCamera == null) && isActive != SingletonMono<CameraManager>.p_instance.m_CullingRender)
		{
			if (isActive)
			{
				SetCameraCullingMask(SingletonMono<CameraManager>.p_instance.cameraCullingMask);
				SingletonMono<CameraManager>.p_instance.m_CullingRender = true;
				SingletonMono<CameraManager>.p_instance.mainCameraBrain.ManualUpdate();
			}
			else
			{
				SingletonMono<CameraManager>.p_instance.m_CullingRender = false;
				SetCameraCullingMask(0);
			}
		}
	}

	public static bool GetMainCameraState()
	{
		return mainCamera.enabled;
	}

	public static void ChangeCameraCullingMask(int layer, bool resume)
	{
		if (!(SingletonMono<CameraManager>.p_instance == null) && !(mainCamera == null))
		{
			if (resume)
			{
				SetCameraCullingMask(SingletonMono<CameraManager>.p_instance.cameraCullingMask);
			}
			else
			{
				SetCameraCullingMask(1 << layer);
			}
		}
	}

	private static void SetCameraCullingMask(int layer)
	{
		mainCamera.cullingMask = layer;
	}

	public static void SetUIVisibleByCameraCulling(bool b)
	{
		if (b)
		{
			uiCamera.cullingMask = (1 << LayerMask.NameToLayer("UI")) | (1 << LayerMask.NameToLayer("UI_TopLayer")) | (1 << LayerMask.NameToLayer("UI_PersistentLayer"));
			return;
		}
		uiCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("UI"));
		uiCamera.cullingMask &= ~(1 << LayerMask.NameToLayer("UI_TopLayer"));
	}

	public static void ChangeUICameraProjection(bool orthographic, int fov = 30)
	{
		if (!(uiCamera == null))
		{
			if (orthographic)
			{
				uiCamera.orthographic = true;
				return;
			}
			uiCamera.orthographic = false;
			uiCamera.fieldOfView = fov;
		}
	}

	public static void SetCameraFitForNarrowScreen(float aspect, float shift)
	{
		CameraFitForNarrowScreen orAddComponent = mainCamera.gameObject.GetOrAddComponent<CameraFitForNarrowScreen>();
		if (!(orAddComponent == null))
		{
			orAddComponent.SetCameraFitForNarrowScreen(aspect, shift);
		}
	}

	public static bool IsCameraTypeDampingOverridden(ECameraType cameraType)
	{
		if (!IsDampingOverridden)
		{
			return false;
		}
		return DampingOverrideTargetTypes.Contains(cameraType);
	}

	public static void SetDampingOverride(Vector3 damping)
	{
		if (SingletonMono<CameraManager>.p_instance == null)
		{
			return;
		}
		if (IsDampingOverridden)
		{
			MJLog.LogError("SetDampingOverride 重复调用，当前已处于覆盖状态，请检查调用逻辑是否缺少 CancelDampingOverride", ELogModule.CameraPlay);
		}
		IsDampingOverridden = true;
		s_overrideDamping = damping;
		for (int i = 0; i < SingletonMono<CameraManager>.p_instance.tacticsList.Count; i++)
		{
			NewCameraTacticsBase newCameraTacticsBase = SingletonMono<CameraManager>.p_instance.tacticsList.get_Item(i);
			if (newCameraTacticsBase != null && DampingOverrideTargetTypes.Contains(newCameraTacticsBase.cameraType))
			{
				newCameraTacticsBase.ApplyDampingOverride(damping);
			}
		}
	}

	public static void CancelDampingOverride()
	{
		if (!(SingletonMono<CameraManager>.p_instance == null))
		{
			if (!IsDampingOverridden)
			{
				MJLog.LogError("CancelDampingOverride 错误调用，当前未处于覆盖状态，请检查调用逻辑是否重复取消或未先调用 SetDampingOverride", ELogModule.CameraPlay);
			}
			IsDampingOverridden = false;
			for (int i = 0; i < SingletonMono<CameraManager>.p_instance.tacticsList.Count; i++)
			{
				SingletonMono<CameraManager>.p_instance.tacticsList.get_Item(i)?.RestoreDampingFromOverride();
			}
		}
	}

	public static void ApplyCameraCollider(WorldCinemachineCollider comp)
	{
		SingletonMono<CameraManager>.p_instance.m_CameraCollider.ApplyCameraCollider(comp);
	}

	public static void SetCameraColliderIsInFace(bool isInFace)
	{
		SingletonMono<CameraManager>.p_instance.m_CameraCollider.isInFace = isInFace;
	}

	public static bool GetCameraColliderEnableStatus()
	{
		return SingletonMono<CameraManager>.p_instance.m_CameraCollider.Enable;
	}

	public static void SetCameraColliderEnableStatus(bool isEnabled)
	{
		SingletonMono<CameraManager>.p_instance.m_CameraCollider.Enable = isEnabled;
	}

	public static void SetWorldCameraColliderEnable(bool enable)
	{
		if (enable)
		{
			for (int i = 0; i < s_disabledWorldColliders.Count; i++)
			{
				if (s_disabledWorldColliders.get_Item(i) != null)
				{
					s_disabledWorldColliders.get_Item(i).enabled = true;
				}
			}
			s_disabledWorldColliders.Clear();
		}
		else
		{
			DisableAndRecordWorldCollider(GetTactics());
			DisableAndRecordWorldCollider(GetTactics(ECameraType.NewWorld));
		}
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics != null && tactics.collider != null)
		{
			ApplyCameraCollider(tactics.collider);
		}
	}

	private static void DisableAndRecordWorldCollider(NewCameraTacticsBase tactics)
	{
		if (tactics != null && !(tactics.collider == null) && tactics.collider.enabled)
		{
			tactics.collider.enabled = false;
			if (!s_disabledWorldColliders.Contains(tactics.collider))
			{
				s_disabledWorldColliders.Add(tactics.collider);
			}
		}
	}

	public static GameObject GetCameraNode()
	{
		return SingletonMono<CameraManager>.p_instance?.m_cameraNode;
	}

	public static GameObject GetLookAtNode()
	{
		return SingletonMono<CameraManager>.p_instance?.m_lookAtNode;
	}

	public static GameObject GetFollowNode()
	{
		return SingletonMono<CameraManager>.p_instance?.m_followNode;
	}

	public static Transform GetFollowTransform()
	{
		return SingletonMono<CameraManager>.p_instance?.m_followTransform;
	}

	public static void EnterBattle()
	{
		foreach (NewCameraTacticsBase tactics in SingletonMono<CameraManager>.p_instance.tacticsList)
		{
			tactics.OnEnterBattle();
		}
	}

	public static void ExitBattle()
	{
		foreach (NewCameraTacticsBase tactics in SingletonMono<CameraManager>.p_instance.tacticsList)
		{
			tactics.OnExitBattle();
		}
	}

	public static CinemachineBrain GetMainCameraBrain()
	{
		return SingletonMono<CameraManager>.p_instance.mainCameraBrain;
	}

	public static CriAtomListener GetCriAtomListener()
	{
		return SingletonMono<CameraManager>.p_instance.m_audioListener;
	}

	public static void ClearActivityMessage()
	{
		s_activityMessage.Clear();
	}

	public static List<NewCameraTacticsBase> GetTacticsList()
	{
		return SingletonMono<CameraManager>.p_instance.tacticsList;
	}

	public static string GetActivityMessage()
	{
		return s_activityMessage.ToString();
	}

	public static CameraFixedFollow GetFixedFollow()
	{
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics is PhotoCameraTacticsManager photoCameraTacticsManager)
		{
			return photoCameraTacticsManager.FixedFollow;
		}
		if (tactics is PlayableCameraTacticsManager playableCameraTacticsManager)
		{
			return playableCameraTacticsManager.FixedFollow;
		}
		if (tactics?.cineMachineCamera != null)
		{
			return tactics?.cineMachineCamera?.GetComponent<CameraFixedFollow>();
		}
		return null;
	}

	public static void ActivateTactics(ECameraType type, CinemachineBlendDefinition.Style blendStyle = CinemachineBlendDefinition.Style.Cut, int blendDurationMs = 0)
	{
		if (NeedDestroyOnExit(type) && GetTactics(type) != null)
		{
			MJLog.LogError("[CameraPlay] 重复激活相机类型: {0}", type, ELogModule.CameraPlay);
		}
		else
		{
			SwitchToCamera(type, blendStyle, blendDurationMs);
		}
	}

	public static void ActivateTactics(int cameraTacticsId, CinemachineBlendDefinition.Style blendStyle = CinemachineBlendDefinition.Style.Cut, int blendDurationMs = 0)
	{
		NewCameraTacticsBase tactics = GetTactics(cameraTacticsId);
		if (tactics != null)
		{
			if (blendDurationMs > 0)
			{
				tactics.blendDefinitionCustom = new BlendDefinitionCustom
				{
					m_Style = blendStyle,
					m_Time = (float)blendDurationMs / 1000f,
					IsValid = true
				};
			}
			tactics.SetEnabled(isEnable: true);
		}
	}

	public static void DeactivateTactics(ECameraType type)
	{
		NewCameraTacticsBase tactics = GetTactics(type);
		if (tactics != null)
		{
			DisablePlayTactics(tactics);
		}
	}

	public static void DeactivateTactics(int cameraTacticsId)
	{
		NewCameraTacticsBase tactics = GetTactics(cameraTacticsId);
		if (tactics != null)
		{
			DisablePlayTactics(tactics);
		}
	}

	private static void SwitchToCamera(ECameraType type, CinemachineBlendDefinition.Style blendStyle = CinemachineBlendDefinition.Style.Cut, int blendDurationMs = 0)
	{
		NewCameraTacticsBase orCreatePlayTactics = GetOrCreatePlayTactics(type);
		if (orCreatePlayTactics != null)
		{
			if (blendDurationMs > 0)
			{
				orCreatePlayTactics.blendDefinitionCustom = new BlendDefinitionCustom
				{
					m_Style = blendStyle,
					m_Time = (float)blendDurationMs / 1000f,
					IsValid = true
				};
			}
			orCreatePlayTactics.SetEnabled(isEnable: true);
		}
	}

	private static void DisablePlayTactics(NewCameraTacticsBase tactics)
	{
		if (tactics != null)
		{
			if (tactics is PhotoCameraTacticsManager photoCameraTacticsManager)
			{
				photoCameraTacticsManager.OnExitCleanup();
			}
			tactics.SetEnabled(isEnable: false);
			tactics.Dispose();
			RemoveTactics(tactics);
		}
	}

	private static bool NeedDestroyOnExit(ECameraType type)
	{
		if (type == ECameraType.PlayAble || type == ECameraType.Photo || (uint)(type - 40) <= 5u)
		{
			return true;
		}
		return false;
	}

	public static void PlayCreateVirtualPoint(Vector3 position = default(Vector3), Vector3 rotation = default(Vector3), bool immediate = true)
	{
		Vector3 beforePos = CameraPosStreamingDebug.CaptureCamPos();
		if (SingletonMono<CameraManager>.p_instance.m_virtualPoint == null)
		{
			SingletonMono<CameraManager>.p_instance.m_virtualPoint = new GameObject("VirtualPoint").transform;
			SingletonMono<CameraManager>.p_instance.m_virtualPoint.SetParent(UniversalRenderPipeline.rootNode);
		}
		SingletonMono<CameraManager>.p_instance.m_virtualPoint.localPosition = position;
		SingletonMono<CameraManager>.p_instance.m_virtualPoint.localEulerAngles = rotation;
		GetTactics()?.SetCameraPOVHV(rotation.y, 0f);
		PlayBindTarget(SingletonMono<CameraManager>.p_instance.m_virtualPoint, immediate);
		CameraPosStreamingDebug.Notify($"PlayCreateVirtualPoint pos:{position}", beforePos);
	}

	public static void PlayBindTarget(Transform target, bool immediate = false)
	{
		Vector3 beforePos = CameraPosStreamingDebug.CaptureCamPos();
		string arg = ((target != null) ? $"{target.name}:{target.position}" : "null");
		SetFollowTarget(target);
		if (target != null)
		{
			SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform.position = target.position;
			SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform.rotation = target.rotation;
			SingletonMono<CameraManager>.p_instance.m_followNode.transform.position = target.position;
			SingletonMono<CameraManager>.p_instance.m_followNode.transform.rotation = target.rotation;
		}
		SingletonMono<CameraManager>.p_instance.ToLateUpdate();
		if (immediate)
		{
			PlayUpdateCameraStateImmediately();
		}
		CameraPosStreamingDebug.Notify($"PlayBindTarget target:{arg} imm:{immediate}", beforePos);
	}

	public static void PlayUpdateCameraStateImmediately()
	{
		Vector3 beforePos = CameraPosStreamingDebug.CaptureCamPos();
		GetMainCameraBrain().ManualUpdate();
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics == null)
		{
			tactics = GetTactics(ECameraType.NewWorld);
		}
		if (!(tactics.cineMachineCamera == null))
		{
			CinemachineVirtualCamera cineMachineCamera = tactics.cineMachineCamera;
			tactics.BindCameraTargetsForImmediateUpdate(SingletonMono<CameraManager>.p_instance.m_followNode.transform, SingletonMono<CameraManager>.p_instance.m_lookAtNode.transform);
			Transform follow = cineMachineCamera.Follow;
			if (follow != null)
			{
				Vector3 positionDelta = follow.position - cineMachineCamera.transform.position;
				cineMachineCamera.OnTargetObjectWarped(follow, positionDelta);
			}
			cineMachineCamera.InternalUpdateCameraState(GetMainCameraBrain().DefaultWorldUp, -1f);
			mainCamera.transform.SetPositionAndRotation(cineMachineCamera.State.FinalPosition, cineMachineCamera.State.FinalOrientation);
			GetMainCameraBrain().ManualUpdate();
			CameraPosStreamingDebug.Notify("PlayUpdateCameraStateImmediately", beforePos);
		}
	}

	public static void PlaySetBlend(CinemachineBlendDefinition.Style type = CinemachineBlendDefinition.Style.Cut, int duration = 0)
	{
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics != null && duration > 0)
		{
			tactics.blendDefinitionCustom = new BlendDefinitionCustom
			{
				m_Style = type,
				m_Time = (float)duration / 1000f,
				IsValid = true
			};
		}
	}

	public static void PlayChangeCamDistance(Vector3 camDistance, NewCameraTacticsBase tactic = null)
	{
		NewCameraTacticsBase newCameraTacticsBase = tactic ?? GetTactics();
		if (newCameraTacticsBase != null)
		{
			if (newCameraTacticsBase is PlayableCameraTacticsManager playableCameraTacticsManager)
			{
				playableCameraTacticsManager.SetFollowDistance(camDistance.x, camDistance.y, camDistance.z);
				return;
			}
			newCameraTacticsBase.SetCameraMinDis(camDistance.x);
			newCameraTacticsBase.SetCameraMaxDis(camDistance.y);
			newCameraTacticsBase.SetCameraDis(camDistance.z);
		}
	}

	public static void PlayChangeCamDistanceWithSensitivity(Vector3 camDistance, NewCameraTacticsBase tactic = null, NewCameraTacticsBase activeTactics = null)
	{
		NewCameraTacticsBase newCameraTacticsBase = activeTactics ?? GetTactics();
		NewCameraTacticsBase newCameraTacticsBase2 = tactic ?? newCameraTacticsBase;
		if (newCameraTacticsBase2 != null)
		{
			float num = newCameraTacticsBase?.GetCameraDis() ?? 0f;
			float num2 = ((newCameraTacticsBase?.pov != null) ? newCameraTacticsBase.pov.m_HorizontalAxis.m_MaxSpeed : 0f);
			PlayChangeCamDistance(camDistance, newCameraTacticsBase2);
			float z = camDistance.z;
			if (num > 0f && z > 0f && num2 > 0f)
			{
				float f = z / num;
				f = Mathf.Sqrt(f);
				newCameraTacticsBase2.SetCameraSpeed(num2 / f);
			}
		}
	}

	public static void PlayCopyCameraParam(ECameraType source, bool onlyPOV, bool copyDefaultParam, bool copyPosition)
	{
		NewCameraTacticsBase tactics = GetTactics();
		if (tactics != null)
		{
			CopyCameraParam(source, tactics.cameraType, onlyPOV, copyDefaultParam, copyPosition);
		}
	}

	public static void PlayLoadCameraSpeed()
	{
		NewCameraTacticsBase tactics = GetTactics(ECameraType.NewWorld);
		NewCameraTacticsBase tactics2 = GetTactics(ECameraType.Rider);
		tactics?.LoadSpeedAndDampingSettings();
		tactics2?.LoadSpeedAndDampingSettings();
		(GetTactics(ECameraType.KiboCatch) as KiboCatchCameraTacticsManager)?.LoadKiboCatchCameraSpeedAndDampingSettings();
	}

	private static NewCameraTacticsBase GetOrCreatePlayTactics(ECameraType type)
	{
		switch (type)
		{
		case ECameraType.NewWorld:
		{
			NewCameraTacticsBase newCameraTacticsBase2 = GetTactics(ECameraType.NewWorld);
			if (newCameraTacticsBase2 == null)
			{
				newCameraTacticsBase2 = CreateBigWorldTactics();
				CreateLookAtTactics();
			}
			return newCameraTacticsBase2;
		}
		case ECameraType.Story:
		{
			NewCameraTacticsBase newCameraTacticsBase3 = GetTactics(ECameraType.Story);
			if (newCameraTacticsBase3 == null)
			{
				newCameraTacticsBase3 = CreateStoryTactics();
			}
			return newCameraTacticsBase3;
		}
		case ECameraType.Dungeon:
			return CreateDungeonTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_dungeonEntryCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.HomeBuild:
			return CreateHomeBuildTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_collectionCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.NpcKiBoDuel:
			return CreateNpcKiBoDuelTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_cinemachineVirtualNpcKiBoDuelCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.NpcShop:
			return CreateNpcShopTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_cinemachineVirtualNpcCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.NpcAreaLevel:
			return CreateNpcAreaLevelTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_cinemachineVirtualNpcKiBoDuelCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.Customize:
			return CreateCustomizeTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_cinemachineVirtualCustomizeCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.Photo:
			return CreatePhotoTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_photoCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.PlayAble:
			return CreatePlayableTactics(PrefabManager.Instance.Instantiate("Program/Camera/pre_playableCamera.prefab", EAssetOperationModule.Camera));
		case ECameraType.HomeDorm:
		{
			NewCameraTacticsBase newCameraTacticsBase = GetTactics(ECameraType.HomeDorm);
			if (newCameraTacticsBase == null)
			{
				newCameraTacticsBase = CreateHomeDormTactics();
			}
			return newCameraTacticsBase;
		}
		default:
			MJLog.LogError("[CameraPlay] Unknown ECameraType: {0}", type, ELogModule.CameraPlay);
			return null;
		}
	}

	internal static void SetCameraFitFOrNarrowScreen(CameraFitReason reason, bool enable)
	{
		if (enable ? s_CameraFitReasons.Add(reason) : s_CameraFitReasons.Remove(reason))
		{
			ApplyCameraFitForNarrowScreen();
		}
	}

	private static void ClearCameraFitForNarrowScreen()
	{
		s_CameraFitReasons.Clear();
		ApplyCameraFitForNarrowScreen();
	}

	private static void ApplyCameraFitForNarrowScreen()
	{
		if (mainCamera == null)
		{
			return;
		}
		if (s_CameraFitReasons.Count == 0)
		{
			CameraFitForNarrowScreen component = mainCamera.GetComponent<CameraFitForNarrowScreen>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
		else
		{
			mainCamera.gameObject.GetOrAddComponent<CameraFitForNarrowScreen>().enabled = true;
		}
	}
}
