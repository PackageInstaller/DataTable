using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Flows;
using Cinemachine;
using Gameplay.Utility.CinemachineExtensions;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NewBigWorldCameraTacticsManager : NewCameraTacticsBase
{
	private CameraFixedFollowBase m_fixFollow;

	private CinemachineComposer m_composer;

	private float BigWorldFOV;

	private float BigWorldDis;

	private Vector2 BigWorldRotateAngle;

	private bool m_isEnterBattle;

	private float m_battleCameraMiniDistance;

	private float m_battleCameraMaxDistance;

	private CameraDoTweenParameters m_cameraDoTweenParameters;

	private MyCurve m_enterBattleCurve;

	private float m_enterBattleCurveTime;

	private MyCurve m_exitBattleCurve;

	private float m_exitBattleCurveTime;

	private CameraResetComponent m_resetComponent;

	private Dictionary<EWorldCameraType, CameraStateConfig> m_switchConfigs;

	private CinemachineCameraShake m_ShakeExtension;

	private WorldCameraContext m_Ctx;

	private EffectsComponent m_ShakeComponent;

	private GameObject worldStaticCamera;

	private Dictionary<EWorldCameraType, List<CameraStateConfig>> m_entityCameraConfigList = new Dictionary<EWorldCameraType, List<CameraStateConfig>>();

	public CameraStateConfig currentconfig;

	private static int entityCameraOrderindex;

	private const float FusionTime = 0.35f;

	private float _time = -1f;

	private float _accTime;

	private Vector3 _targetRot;

	private Vector3 _startRot;

	public float battleCameraMiniDistance => m_battleCameraMiniDistance;

	public float battleCameraMaxDistance => m_battleCameraMaxDistance;

	public CameraFixedFollowBase fixFollow => m_fixFollow;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_fixFollow = cameraPrefab.GetComponent<CameraFixedFollowBase>();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		m_battleCameraMiniDistance = BattleConfigManager.Data.battleCameraMiniDistance;
		m_battleCameraMaxDistance = BattleConfigManager.Data.battleCameraMaxDistance;
		DefaultCameraPriorityType = ECameraPriorityType.MainCamera;
		m_composer = cineMachineCamera.GetCinemachineComponent<CinemachineComposer>();
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		m_cameraDoTweenParameters = cinemachineCameraPrefab.GetOrAddComponent<CameraDoTweenParameters>();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		m_resetComponent = AddOrGetCameraComponent<CameraResetComponent>(this);
		AddOrGetCameraComponent<CameraBehaviorComponent>(null);
	}

	protected override void InitializeDefaultParam()
	{
		base.InitializeDefaultParam();
		BigWorldFOV = DefaultFOV;
		BigWorldDis = DefaultDis;
		if (m_cameraDoTweenParameters.curveDic.TryGetValue(CameraTweenType.EnterBattle, out var value))
		{
			m_enterBattleCurve = MyCurve.Generate(value.Curve);
			m_enterBattleCurveTime = value.Duration;
		}
		if (m_cameraDoTweenParameters.curveDic.TryGetValue(CameraTweenType.ExitBattle, out var value2))
		{
			m_exitBattleCurve = MyCurve.Generate(value2.Curve);
			m_exitBattleCurveTime = value2.Duration;
		}
		BigWorldRotateAngle = new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue);
		InitConfigList();
	}

	private void InitConfigList()
	{
		m_entityCameraConfigList.Add(EWorldCameraType.Common, new List<CameraStateConfig>());
		m_entityCameraConfigList.Add(EWorldCameraType.Battle, new List<CameraStateConfig>());
		m_entityCameraConfigList.Add(EWorldCameraType.BossBattle, new List<CameraStateConfig>());
		m_entityCameraConfigList.Add(EWorldCameraType.PetTransform, new List<CameraStateConfig>());
		CameraStateConfig item = new CameraStateConfig
		{
			index = ++entityCameraOrderindex,
			priority = -2,
			type = EWorldCameraType.Common,
			path = null,
			assetHandle = default,
			fov = BigWorldFOV,
			dis = BigWorldDis,
			followDistanceMin = BattleConfigManager.Data.worldCameraMinDistance,
			followDistanceMax = BattleConfigManager.Data.worldCameraMaxDistance,
			rotateAngleX = BigWorldRotateAngle.x,
			rotateAngleY = BigWorldRotateAngle.y,
			obj = cinemachineCameraPrefab,
			offset = Vector3.zero
		};
		CameraStateConfig item2 = new CameraStateConfig
		{
			index = ++entityCameraOrderindex,
			priority = -1,
			type = EWorldCameraType.Battle,
			path = null,
			assetHandle = default,
			fov = BattleConfigManager.Data.battleFOV,
			dis = BattleConfigManager.Data.battleDis,
			followDistanceMin = BattleConfigManager.Data.battleCameraMiniDistance,
			followDistanceMax = BattleConfigManager.Data.battleCameraMaxDistance,
			rotateAngleX = BattleConfigManager.Data.battleRotateAngleY.x,
			rotateAngleY = BattleConfigManager.Data.battleRotateAngleY.y,
			obj = cinemachineCameraPrefab,
			offset = Vector3.zero
		};
		m_entityCameraConfigList.get_Item(EWorldCameraType.Common).Add(item);
		m_entityCameraConfigList.get_Item(EWorldCameraType.Battle).Add(item2);
		currentconfig = item;
	}

	private void CheckCameraChange()
	{
		CameraStateConfig firstEntityCameraPath = GetFirstEntityCameraPath();
		if (firstEntityCameraPath.index != currentconfig.index)
		{
			CameraStateConfig config = firstEntityCameraPath;
			bool isFadeOut = false;
			if (currentconfig.priority > firstEntityCameraPath.priority)
			{
				config = currentconfig;
				isFadeOut = true;
			}
			GetCurveParams(config, isFadeOut, out var curve, out var time);
			currentconfig = firstEntityCameraPath;
			SwitchToState(firstEntityCameraPath, curve, time);
		}
	}

	private void GetCurveParams(CameraStateConfig config, bool isFadeOut, out MyCurve curve, out float time)
	{
		if (config.type == EWorldCameraType.PetTransform)
		{
			if (isFadeOut)
			{
				curve = BattleConfigManager.Data.petTransformCameraFadeOutCurve;
				time = BattleConfigManager.Data.petTransformCameraFadeOutTime;
			}
			else
			{
				curve = BattleConfigManager.Data.petTransformCameraFadeInCurve;
				time = BattleConfigManager.Data.petTransformCameraFadeInTime;
			}
		}
		else if (config.type == EWorldCameraType.BossBattle)
		{
			if (isFadeOut)
			{
				curve = BattleConfigManager.Data.bossUnlockCameraFadeOutCurve;
				time = BattleConfigManager.Data.bossUnlockCameraFadeOutTime;
			}
			else
			{
				curve = BattleConfigManager.Data.bossUnlockCameraFadeInCurve;
				time = BattleConfigManager.Data.bossUnlockCameraFadeInTime;
			}
		}
		else if (isFadeOut)
		{
			curve = m_exitBattleCurve;
			time = m_exitBattleCurveTime;
		}
		else
		{
			curve = m_enterBattleCurve;
			time = m_enterBattleCurveTime;
		}
	}

	private void SwitchToState(CameraStateConfig config, MyCurve curve, float time)
	{
		DefaultFOV = config.fov;
		DefaultDis = config.dis;
		m_fixFollow.distanceMin = Mathf.Min(m_fixFollow.distanceMin, config.followDistanceMin);
		m_fixFollow.distanceMax = Mathf.Max(m_fixFollow.distanceMax, config.followDistanceMax);
		(m_fixFollow as CameraFixedFollow).SetEntityOffset(config.offset);
		DefaultOffset = (m_fixFollow as CameraFixedFollow).GetNormalCamOffsetConfig();
		ResetAllBehavior(curve, time, unscaleTime: true, (bool flag) =>
		{
			m_fixFollow.distanceMin = config.followDistanceMin;
			m_fixFollow.distanceMax = config.followDistanceMax;
		});
		pov.m_VerticalAxis.m_MinValue = config.rotateAngleX;
		pov.m_VerticalAxis.m_MaxValue = config.rotateAngleY;
		ResetToCameraInfo(config.obj);
	}

	public override void OnEnterBattle()
	{
		base.OnEnterBattle();
		m_isEnterBattle = true;
		CheckCameraChange();
		if (m_fixFollow is CameraFixedFollow)
		{
			((CameraFixedFollow)m_fixFollow).ZoomOutWithTarget();
		}
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		m_isEnterBattle = false;
		CheckCameraChange();
		for (int num = m_entityCameraConfigList.get_Item(EWorldCameraType.Battle).Count - 1; num >= 0; num--)
		{
			CameraStateConfig cameraStateConfig = m_entityCameraConfigList.get_Item(EWorldCameraType.Battle).get_Item(num);
			if (cameraStateConfig.path != null)
			{
				cameraStateConfig.assetHandle.Dispose();
				m_entityCameraConfigList.get_Item(EWorldCameraType.Battle).RemoveAt(num);
			}
		}
	}

	public override void Update()
	{
		base.Update();
		if (_time >= 0f)
		{
			_time -= Time.deltaTime;
			float y = Vector3.Lerp(_startRot, _targetRot, 1f - _time / _accTime).y;
			pov.m_HorizontalAxis.Value = y;
		}
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		if (m_Ctx != null)
		{
			m_Ctx.Enable = enable;
			float deltaTime = Time.deltaTime;
			m_ShakeComponent.WorldUpdate(deltaTime);
			m_Ctx.CurrentTime += deltaTime;
		}
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		enable = true;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		if (!GameFlow.inLoading || !CameraManager.IsFollowingVirtualPoint)
		{
			CameraManager.SetFollowTarget(null);
		}
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		LoadSpeedAndDampingSettings();
	}

	public override void OnSwitchExit()
	{
		p_isBlending = true;
		blendType = EBlendType.Exit;
		base.OnSwitchExit();
	}

	public override void Dispose()
	{
		foreach (KeyValuePair<EWorldCameraType, List<CameraStateConfig>> entityCameraConfig in m_entityCameraConfigList)
		{
			foreach (CameraStateConfig item in entityCameraConfig.Value)
			{
				if (item.path != null)
				{
					ExternalManager.Destroy(item.obj);
					AssetOperation assetHandle = item.assetHandle;
					assetHandle.Dispose();
				}
			}
		}
		foreach (KeyValuePair<EWorldCameraType, List<CameraStateConfig>> entityCameraConfig2 in m_entityCameraConfigList)
		{
			entityCameraConfig2.Value.Clear();
		}
		m_entityCameraConfigList.Clear();
	}

	public override void CompleteRotateCam()
	{
		if (!(_time < 0f))
		{
			_time = -1f;
			pov.m_HorizontalAxis.Value = _targetRot.y;
		}
	}

	public void RotateCam()
	{
		EntityHandle lookAtTarget = LockUtility.GetLookAtTarget(EntityManager.ControllingEntity);
		if (lookAtTarget == null || !lookAtTarget.IsValid())
		{
			return;
		}
		AliveEntity entity = lookAtTarget.GetEntity<AliveEntity>();
		if (entity == null || EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid())
		{
			return;
		}
		AliveEntity entity2 = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			float num = Vector3.SignedAngle(cinemachineCameraPrefab.transform.forward, entity.transform.position - entity2.transform.position, Vector3.up);
			Vector3 eulerAngles = cinemachineCameraPrefab.transform.rotation.eulerAngles;
			_targetRot = new Vector3(eulerAngles.x, eulerAngles.y + num / 2f, eulerAngles.z);
			_startRot = eulerAngles;
			if (Mathf.Abs(num) > 70f)
			{
				_time = 0.35f;
				_accTime = 0.35f;
			}
			else if (Mathf.Abs(num) < 70f)
			{
				_time = -1f;
			}
		}
	}

	public int ChangeWorldCameraParams(EWorldCameraType type, string path, int priority, float minDistance = 0f, float maxDistance = 0f)
	{
		if (string.IsNullOrEmpty(path))
		{
			return -1;
		}
		foreach (CameraStateConfig item in m_entityCameraConfigList.get_Item(type))
		{
			if (item.path == path)
			{
				CheckCameraChange();
				return -1;
			}
		}
		CameraStateConfig config = new CameraStateConfig
		{
			index = ++entityCameraOrderindex,
			priority = priority,
			type = type,
			path = path,
			assetHandle = default
		};
		if (type == EWorldCameraType.Battle || type == EWorldCameraType.BossBattle)
		{
			config.followDistanceMin = BattleConfigManager.Data.battleCameraMiniDistance;
			config.followDistanceMax = BattleConfigManager.Data.battleCameraMaxDistance;
			config.rotateAngleX = BattleConfigManager.Data.battleRotateAngleY.x;
			config.rotateAngleY = BattleConfigManager.Data.battleRotateAngleY.y;
		}
		else
		{
			config.followDistanceMin = ((minDistance > 0f) ? minDistance : BattleConfigManager.Data.worldCameraMinDistance);
			config.followDistanceMax = ((maxDistance > 0f) ? maxDistance : BattleConfigManager.Data.worldCameraMaxDistance);
			config.rotateAngleX = BigWorldRotateAngle.x;
			config.rotateAngleY = BigWorldRotateAngle.y;
		}
		ExternalManager.LoadAssetSyncNew<GameObject>(path, (Object o, AssetOperation h) =>
		{
			InitConfigByAsset(ref config, h);
			m_entityCameraConfigList.get_Item(type).Add(config);
			CheckCameraChange();
		});
		return entityCameraOrderindex;
	}

	private void InitConfigByAsset(ref CameraStateConfig config, AssetOperation handle)
	{
		config.assetHandle = handle;
		GameObject gameObject = handle.GetAsset<Object>() as GameObject;
		CinemachineVirtualCamera component = gameObject.GetComponent<CinemachineVirtualCamera>();
		CinemachineFramingTransposer cinemachineComponent = component.GetCinemachineComponent<CinemachineFramingTransposer>();
		config.fov = component.m_Lens.FieldOfView;
		config.dis = cinemachineComponent.m_CameraDistance;
		config.followDistanceMin = Mathf.Min(config.followDistanceMin, cinemachineComponent.m_CameraDistance);
		config.followDistanceMax = Mathf.Max(config.followDistanceMax, cinemachineComponent.m_CameraDistance);
		config.obj = gameObject;
		config.offset = cinemachineComponent.m_TrackedObjectOffset;
	}

	public void ResetWorldCameraParams(int removeIndex)
	{
		if (removeIndex == -1)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<EWorldCameraType, List<CameraStateConfig>> entityCameraConfig in m_entityCameraConfigList)
		{
			for (int i = 0; i < entityCameraConfig.Value.Count; i++)
			{
				if (entityCameraConfig.Value.get_Item(i).index == removeIndex)
				{
					CameraStateConfig cameraStateConfig = entityCameraConfig.Value.get_Item(i);
					if (cameraStateConfig.path != null)
					{
						cameraStateConfig.assetHandle.Dispose();
					}
					entityCameraConfig.Value.RemoveAt(i);
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			CheckCameraChange();
		}
	}

	private CameraStateConfig GetFirstEntityCameraPath()
	{
		CameraStateConfig result = default;
		int num = -1;
		foreach (KeyValuePair<EWorldCameraType, List<CameraStateConfig>> entityCameraConfig in m_entityCameraConfigList)
		{
			if (!CheckTypeActive(entityCameraConfig.Key))
			{
				continue;
			}
			for (int i = 0; i < entityCameraConfig.Value.Count; i++)
			{
				CameraStateConfig cameraStateConfig = entityCameraConfig.Value.get_Item(i);
				if (num == -1 || cameraStateConfig.priority > result.priority || (cameraStateConfig.priority == result.priority && i < num))
				{
					result = cameraStateConfig;
					num = i;
				}
			}
		}
		return result;
	}

	private bool CheckTypeActive(EWorldCameraType type)
	{
		return type switch
		{
			EWorldCameraType.Common => true, 
			EWorldCameraType.Battle => m_isEnterBattle, 
			EWorldCameraType.BossBattle => m_isEnterBattle, 
			_ => true, 
		};
	}

	private void ResetToCameraInfo(GameObject obj)
	{
		CinemachineFramingTransposer componentInChildren = obj.GetComponentInChildren<CinemachineFramingTransposer>();
		transposer.m_LookaheadTime = componentInChildren.m_LookaheadTime;
		transposer.m_LookaheadSmoothing = componentInChildren.m_LookaheadSmoothing;
		transposer.m_LookaheadIgnoreY = componentInChildren.m_LookaheadIgnoreY;
		transposer.m_TargetMovementOnly = componentInChildren.m_TargetMovementOnly;
		transposer.m_ScreenX = componentInChildren.m_ScreenX;
		transposer.m_ScreenY = componentInChildren.m_ScreenY;
		transposer.m_DeadZoneWidth = componentInChildren.m_DeadZoneWidth;
		transposer.m_DeadZoneHeight = componentInChildren.m_DeadZoneHeight;
		transposer.m_DeadZoneDepth = componentInChildren.m_DeadZoneDepth;
		transposer.m_UnlimitedSoftZone = componentInChildren.m_UnlimitedSoftZone;
		transposer.m_SoftZoneWidth = componentInChildren.m_SoftZoneWidth;
		transposer.m_SoftZoneHeight = componentInChildren.m_SoftZoneHeight;
		transposer.m_BiasX = componentInChildren.m_BiasX;
		transposer.m_BiasY = componentInChildren.m_BiasY;
		transposer.m_CenterOnActivate = componentInChildren.m_CenterOnActivate;
	}

	public void ResetCameraDirectionToCharacterOrientation()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				float cameraPOVHorizontal = Vector3.SignedAngle(Vector3.forward, entity.transform.forward, Vector3.up);
				SetCameraPOVHorizontal(cameraPOVHorizontal);
				SetCameraPOVVertical(15f);
				SetCameraDis(DefaultDis);
				SetCameraFov(DefaultFOV);
			}
		}
	}

	public void ResetCameraDirectionToRevertCharacterOrientation()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid())
		{
			AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				float cameraPOVHorizontal = Vector3.SignedAngle(Vector3.forward, -entity.transform.forward, Vector3.up);
				SetCameraPOVHorizontal(cameraPOVHorizontal);
				SetCameraPOVVertical(15f);
				SetCameraDis(DefaultDis);
				SetCameraFov(DefaultFOV);
			}
		}
	}

	public override void OnSetFixFollowCameraOffset(EntityHandle entity)
	{
		CameraFixedFollow cameraFixedFollow = fixFollow as CameraFixedFollow;
		cameraFixedFollow.RefreshEntityHipOffset(entity);
		DefaultOffset = cameraFixedFollow.GetNormalCamOffsetConfig();
		cameraFixedFollow.PlayOffset();
	}

	private void InitShake()
	{
		m_ShakeExtension = cineMachineCamera.gameObject.AddComponent<CinemachineCameraShake>();
		m_ShakeExtension.updateNotByTime = true;
		m_ShakeExtension.enabled = false;
		m_Ctx = new WorldCameraContext();
		m_Ctx.Initialize(cineMachineCamera, null, null);
		m_Ctx.ShakeExtension = m_ShakeExtension;
		m_ShakeComponent = AddOrGetCameraComponent<EffectsComponent>(m_Ctx);
		m_Ctx.OnShakeInfoChanged = (WorldCameraShakeInfo info) =>
		{
			if (cameraType != ECameraType.LookAt)
			{
				SetCameraDamping(info.damping, reset: false, changeX: false);
			}
		};
		m_Ctx.OnShakeComplete = () =>
		{
			if (cameraType != ECameraType.LookAt)
			{
				SetCameraDamping(1f, reset: true, changeX: false);
			}
		};
	}

	public void SetShakeInfo(WorldCameraShakeInfo info, float currentTime)
	{
		if (!BattleManager.GetFinalKilled() && !CameraManager.ignoreCameraShake)
		{
			if (m_Ctx == null)
			{
				InitShake();
			}
			m_ShakeComponent.SetShakeInfo(info);
			m_Ctx.CurrentTime = currentTime;
		}
	}

	public void SetShakeInfo(List<WorldCameraShakeInfo> infos)
	{
		if (!BattleManager.GetFinalKilled() && !CameraManager.ignoreCameraShake)
		{
			if (m_Ctx == null)
			{
				InitShake();
			}
			m_ShakeComponent.SetShakeInfos(infos);
			m_Ctx.CurrentTime = 0f;
		}
	}

	public void ClearShakeInfo()
	{
		m_ShakeComponent?.ClearShake();
		m_Ctx?.OnShakeComplete?.Invoke();
	}
}
