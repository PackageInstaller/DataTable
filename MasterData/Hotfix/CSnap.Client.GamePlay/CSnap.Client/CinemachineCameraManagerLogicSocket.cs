#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using Cinemachine;
using CustomGamePlay;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class CinemachineCameraManagerLogicSocket : EntityActorLogicSocket
{
	public enum EUpdateMode
	{
		OnMonoUpdate,
		OnLateUpdate,
		OnNetExecute,
		OnExecute
	}

	private CameraEntityActor4Client _parentCameraEntityActor;

	private uint _currentOwnerEntityId;

	private EMoveState _lastFramePlayerMovementFsmState;

	private ESubMoveState _lastFramePlayerMovementFsmSubState;

	private byte _lastFrameWeaponFsmBaseState;

	private byte _lastFrameWeaponFsmUpperAdditiveState;

	private CameraEffectController _cameraEffectController;

	private PoolService _poolService;

	private IPbConfigService _pbConfigService;

	public EUpdateMode updateMode = EUpdateMode.OnLateUpdate;

	public LayerMask CameraColliderAgainst;

	private List<IVirtualCamera> _virtualCameras = new List<IVirtualCamera>();

	private List<ILogicCamera> _outputCameras = new List<ILogicCamera>();

	private Dictionary<string, CameraFollow> timelineCameraDict;

	private const int LowestPriority = -1;

	public bool IsDebugMode;

	public string newEffectName = "CameraShakeConfig_";

	public KeyCode AddEfectKeyCode = KeyCode.L;

	public KeyCode RemoveEfectKeyCode = KeyCode.M;

	public float effectCurveX;

	public bool keepAimPoint = true;

	public float2 clampDistance = new float2(1f, 1000f);

	private static ImpactInfo _impactInfo;

	public EntityInfo4Camera CurrentOwnerInfo;

	[Header("观战其他人时平滑速度")]
	public float ObserverOthersLerpSpeed = 10f;

	public Dictionary<string, CameraEffectConfigBase> CameraEffectDict = new Dictionary<string, CameraEffectConfigBase>();

	private Entity CurrentCameraOwnerEntity => World.GetEntity(_currentOwnerEntityId);

	public IRenderCamera mainObserveCamera { get; private set; }

	public CameraFollow mainControlCamera { get; private set; }

	public ILogicCamera currentCamera { get; private set; }

	private static int CameraTraceFlag => PhysicsLayerDefine.GetBulletCheckAllFlagBasic();

	protected override void OnInit()
	{
		IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
		service?.AddListenerCB(9990u, OnDisConnect);
		service?.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnMatchPhaseChanged);
		Signals.Get<ReconnectBattleSignal>().AddListener(OnReConnect);
		if (_pbConfigService == null)
		{
			_pbConfigService = World.GetService<IPbConfigService>(EServiceType.PbConfig);
		}
		if (_poolService == null)
		{
			_poolService = World.GetService<IService>("NewPoolService") as PoolService;
		}
		_cameraEffectController = new CameraEffectController();
		_parentCameraEntityActor = EntityActor as CameraEntityActor4Client;
		timelineCameraDict = new Dictionary<string, CameraFollow>();
	}

	protected override void OnShutDown()
	{
		if (World != null)
		{
			IMessageSystem service = World.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB(9990u, OnDisConnect);
			service?.RemoveListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnMatchPhaseChanged);
			Signals.Get<ReconnectBattleSignal>().RemoveListener(OnReConnect);
		}
		CameraEffectDict.Clear();
		_cameraEffectController.OnShutDown();
		if (_poolService != null)
		{
			foreach (CameraFollow value in timelineCameraDict.Values)
			{
				_poolService.GetDefault().Release(value.gameObject);
			}
		}
		timelineCameraDict.Clear();
	}

	private void OnDisConnect()
	{
		CameraUtil.SetCameraOwnerEntity(World, 0u);
	}

	protected virtual void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (newValue == EGameMatchPhase.kMatchPhaseGameOver && CurrentCameraOwnerEntity != null)
		{
			CameraUtil.ClearCameraEffect(CurrentCameraOwnerEntity);
		}
	}

	private void OnReConnect(bool success)
	{
		if (success)
		{
			Entity entity = PawnUtil.LocalRoleEntity(World);
			if (entity != null)
			{
				CameraUtil.SetCameraOwnerEntity(World, entity.ID);
			}
		}
	}

	protected void ResetCachedFsmState()
	{
		_lastFramePlayerMovementFsmState = EMoveState.Idle;
		_lastFramePlayerMovementFsmSubState = ESubMoveState.None;
		_lastFrameWeaponFsmBaseState = 0;
		_lastFrameWeaponFsmUpperAdditiveState = 0;
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (updateMode == EUpdateMode.OnMonoUpdate)
		{
			ManagerUpdate(dt);
		}
	}

	protected override void OnNetExecute()
	{
		if (updateMode == EUpdateMode.OnNetExecute)
		{
			float currentFrameCommandFrameInterval = World.CurrentFrameCommandFrameInterval;
			ManagerUpdate(currentFrameCommandFrameInterval);
		}
	}

	protected override void OnExecute()
	{
		if (updateMode == EUpdateMode.OnExecute)
		{
			float currentFrameCommandFrameInterval = World.CurrentFrameCommandFrameInterval;
			ManagerUpdate(currentFrameCommandFrameInterval);
		}
	}

	public void OnSystemUpdate(float deltaTime)
	{
		if (updateMode == EUpdateMode.OnLateUpdate)
		{
			ManagerUpdate(deltaTime);
		}
	}

	private void ManagerUpdate(float deltaTime)
	{
		Transform root = null;
		Entity currentCameraOwnerEntity = CurrentCameraOwnerEntity;
		Quaternion playerRotation = Quaternion.identity;
		if (currentCameraOwnerEntity != null)
		{
			if (currentCameraOwnerEntity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend)
			{
				root = viewExtend.GetLogicGameObject().transform;
			}
			PlayerAimViewComponent component = currentCameraOwnerEntity.GetComponent<PlayerAimViewComponent, Game>();
			if (component != null)
			{
				playerRotation = CSnap.Core.MathAdapter.ToQuaternion(component.LogicAimRotation);
			}
		}
		_cameraEffectController.UpdateCameraEffects(deltaTime, playerRotation, root);
		UpdateCameraDataController(currentCameraOwnerEntity, mainControlCamera, deltaTime);
		foreach (ILogicCamera outputCamera in _outputCameras)
		{
			if (outputCamera.isActivated)
			{
				currentCamera = outputCamera;
				outputCamera.CameraUpdate(deltaTime);
				currentCamera = null;
			}
		}
		mainObserveCamera?.CameraUpdate(deltaTime);
		foreach (ILogicCamera outputCamera2 in _outputCameras)
		{
			if (outputCamera2.isActivated)
			{
				currentCamera = outputCamera2;
				outputCamera2.CameraLateUpdate(deltaTime);
				currentCamera = null;
			}
		}
		_cameraEffectController.ClearFrameState();
		UpdateCameraInfoComponent();
	}

	private string GetSpawnParamKey(CameraSpawnParam param)
	{
		return $"{param.cameraPrefabName}_{param.ownerEntityId}_{param.specificId}";
	}

	public bool TimeLineCameraIsPlaying()
	{
		if (timelineCameraDict.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<string, CameraFollow> item in timelineCameraDict)
		{
			if (item.Value.GetPriority() > 10)
			{
				return true;
			}
		}
		return false;
	}

	public Transform CreateTimelineCamera(CameraSpawnParam param)
	{
		CameraFollow cameraFollow = null;
		GameObject gameObject = _poolService.GetDefault().Spawn(param.cameraPrefabName, null).GetGameObject();
		if (gameObject != null)
		{
			cameraFollow = gameObject.GetComponent<CameraFollow>();
			if (param.ownerEntityId != 0)
			{
				Entity entity = World.GetEntity(param.ownerEntityId);
				if (entity != null)
				{
					_ = World.GetEntityActor<EntityActor>(entity) is ICameraHandler;
				}
			}
			IVirtualCamera virtualCamera = ObtainVirtualCamera(cameraFollow.gameObject);
			if (virtualCamera != null)
			{
				cameraFollow._internalVcam = virtualCamera;
			}
			string spawnParamKey = GetSpawnParamKey(param);
			if (timelineCameraDict.TryGetValue(spawnParamKey, out var value))
			{
				value.SetPriority(-1);
				DeactivateCameraFollow(value);
				timelineCameraDict.Remove(spawnParamKey);
			}
			timelineCameraDict.Add(spawnParamKey, cameraFollow);
		}
		if (cameraFollow != null)
		{
			cameraFollow.ApplySpawnParam(param);
			InitCameraFollow(cameraFollow, param.ownerEntityId, needRecycle: false);
			return cameraFollow.transform;
		}
		return null;
	}

	public void DestroyTimelineCamera(CameraSpawnParam param)
	{
		string spawnParamKey = GetSpawnParamKey(param);
		if (timelineCameraDict.TryGetValue(spawnParamKey, out var value))
		{
			DeactivateCameraFollow(value);
			value.SetPriority(-1);
			timelineCameraDict.Remove(spawnParamKey);
		}
	}

	public void OnObserverChange(uint newCameraOwnerEntityId)
	{
		if (BindOwnerEntity(newCameraOwnerEntityId))
		{
			RoleAvatarInfoComponent component = CurrentCameraOwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component == null)
			{
				SetMainFollow(null);
				return;
			}
			int playerRoleId = (int)component.m_PlayerRoleId;
			RoleBaseConfig roleBaseConfig = _pbConfigService.GetTables().TbRoleBase.Get(playerRoleId);
			if (roleBaseConfig == null)
			{
				return;
			}
			GameObject gameObject = _poolService.GetDefault().Spawn(roleBaseConfig.RoleCameraPrefabName, null).GetGameObject();
			if (!(gameObject == null))
			{
				CameraFollow component2 = gameObject.GetComponent<CameraFollow>();
				IVirtualCamera virtualCamera = ObtainVirtualCamera(component2.gameObject);
				if (virtualCamera != null && component2 != null)
				{
					component2._internalVcam = virtualCamera;
					AddVirtualCamera(virtualCamera);
					InitCameraFollow(component2, newCameraOwnerEntityId);
					_parentCameraEntityActor.SetCurrentVirtualCamera(component2.GetComponent<CinemachineVirtualCameraBase>());
				}
			}
		}
		else
		{
			SetMainFollow(null);
		}
	}

	private bool BindOwnerEntity(uint newCameraOwnerEntityId)
	{
		if (_currentOwnerEntityId != 0)
		{
			_currentOwnerEntityId = 0u;
		}
		if (World.GetEntity(newCameraOwnerEntityId) == null)
		{
			return false;
		}
		_currentOwnerEntityId = newCameraOwnerEntityId;
		return true;
	}

	private void UpdateCameraInfoComponent()
	{
		CameraFollow cameraFollow = mainControlCamera;
		if (!(cameraFollow == null))
		{
			CameraInfoComponent component = Entity.GetComponent<CameraInfoComponent, Game>();
			if (component != null)
			{
				component.CameraDistance = cameraFollow.cameraDataController.CameraData.CameraDistance;
				component.TrackedObjectOffset = CSnap.Core.MathAdapter.ToFloat3(cameraFollow.cameraDataController.CameraData.TrackedObjectOffset);
			}
		}
	}

	private void UpdateCameraDataController(Entity currentCameraOwnerEntity, CameraFollow follow, float deltaTime, bool isFirstTime = false)
	{
		if (currentCameraOwnerEntity != null && follow != null && currentCameraOwnerEntity.GetComponent<PropertyComponent, Game>() != null)
		{
			CameraControllerComponent component = currentCameraOwnerEntity.GetComponent<CameraControllerComponent, Game>();
			if (component != null)
			{
				component.IsCameraDistanceInit = true;
				component.CurrentCameraDistance = GetCurrentCameraDistance(follow);
				UpdateOwnerInfo(currentCameraOwnerEntity, component, follow, deltaTime, isFirstTime);
				UpdateCameraEffectController(component, follow);
				UpdateFsmStateInfo(currentCameraOwnerEntity, follow, isFirstTime);
				UpdateMapInfo(component);
				UpdateCameraData(component, follow);
			}
		}
	}

	private void UpdateMapInfo(CameraControllerComponent cameraControllerComponent)
	{
		if (cameraControllerComponent.CurIDMs == DSConnectionBlackBoard.GameMapId)
		{
			return;
		}
		cameraControllerComponent.CurIDMs = (int)DSConnectionBlackBoard.GameMapId;
		uint modeIdByIdMS = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
		uint sceneIdByIdMS = LevelUtils.GetSceneIdByIdMS(DSConnectionBlackBoard.GameMapId);
		BaseSceneConfig baseSceneConfig = GameConfigManager.GetTables(World).TbBaseSceneConfig.Get((int)sceneIdByIdMS);
		float num = 0f;
		float num2 = 0f;
		if (baseSceneConfig != null)
		{
			if (baseSceneConfig.SceneNearClipPlane > 0f)
			{
				num = baseSceneConfig.SceneNearClipPlane;
			}
			if (baseSceneConfig.SceneFarClipPlane > 0f)
			{
				num2 = baseSceneConfig.SceneFarClipPlane;
			}
		}
		if (num > 0f && num2 > 0f)
		{
			cameraControllerComponent.NearClipPlane = num;
			cameraControllerComponent.FarClipPlane = num2;
			return;
		}
		ModeSceneConfig modeSceneConfig = GameConfigManager.GetTables(World).TbModeSceneConfig.Get((int)modeIdByIdMS);
		if (modeSceneConfig != null)
		{
			if (num == 0f)
			{
				num = modeSceneConfig.DefaultNearClipPlane;
			}
			if (num2 == 0f)
			{
				num2 = modeSceneConfig.DefaultFarClipPlane;
			}
		}
		if (num == 0f)
		{
			num = 0.1f;
		}
		if (num2 == 0f)
		{
			num2 = 1000f;
		}
		cameraControllerComponent.NearClipPlane = num;
		cameraControllerComponent.FarClipPlane = num2;
	}

	private void UpdateCameraData(CameraControllerComponent cameraControllerComponent, CameraFollow follow)
	{
		CameraData cameraData = follow.cameraDataController.CameraData;
		cameraData.FarClipPlane = cameraControllerComponent.FarClipPlane;
		cameraData.NearClipPlane = cameraControllerComponent.NearClipPlane;
	}

	private void UpdateOwnerInfo(Entity cameraOwnerEntity, CameraControllerComponent cameraControllerComponent, CameraFollow follow, float deltaTime, bool isFirstTime = false)
	{
		float3 euler = (isFirstTime ? PawnUtil.GetControlRotationEulerAngles(cameraOwnerEntity) : PawnUtil.GetCameraAimRotationEulerAngles(cameraOwnerEntity));
		EntityInfo4Camera ownerInfo = follow.cameraDataController.OwnerInfo;
		ownerInfo.AimPoint = CSnap.Core.MathAdapter.ToVector3(GetPawnAimPoint(cameraOwnerEntity));
		ownerInfo.IsLocalRole = cameraOwnerEntity.IsLocalRoleEntity();
		ownerInfo.IsDead = PawnUtil.IsDead(cameraOwnerEntity);
		ownerInfo.Velocity = CSnap.Core.MathAdapter.ToVector3(GetPawnVelocity(cameraOwnerEntity));
		ownerInfo.ZoomMagnification = GetPawnZoomMagnification(cameraOwnerEntity);
		if (ownerInfo.IsLocalRole)
		{
			ownerInfo.Rotation = CustomGamePlay.Math.MathAdapter.ToQuaternion(euler);
		}
		else
		{
			Quaternion b = CustomGamePlay.Math.MathAdapter.ToQuaternion(euler);
			ownerInfo.Rotation = Quaternion.Slerp(ownerInfo.Rotation, b, ObserverOthersLerpSpeed * deltaTime);
		}
		ownerInfo.CameraSide = cameraControllerComponent.CameraSide;
		PlayerAimViewComponent component = cameraOwnerEntity.GetComponent<PlayerAimViewComponent, Game>();
		if (component != null)
		{
			component.KeepAimPoint = ownerInfo.KeepAimPoint;
			ownerInfo.KeepAimAt = component.KeepAimAt;
			CurrentOwnerInfo = ownerInfo;
		}
	}

	private void UpdateCameraEffectController(CameraControllerComponent cameraControllerComponent, CameraFollow follow)
	{
		if (true)
		{
			List<string> newCameraEffectList = cameraControllerComponent.NewCameraEffectList;
			List<float> newCameraEffectAttenuationCurveXList = cameraControllerComponent.NewCameraEffectAttenuationCurveXList;
			bool isAiming = false;
			if (newCameraEffectList.Count > 0 && CurrentCameraOwnerEntity != null)
			{
				Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(CurrentCameraOwnerEntity, World);
				if (currentWeaponEntity != null)
				{
					isAiming = WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity);
				}
			}
			for (int i = 0; i < newCameraEffectList.Count; i++)
			{
				AddCameraEffect(newCameraEffectList.get_Item(i), isAiming, newCameraEffectAttenuationCurveXList.get_Item(i));
			}
		}
		cameraControllerComponent.NewCameraEffectList.Clear();
		cameraControllerComponent.NewCameraEffectAttenuationCurveXList.Clear();
		List<CameraUtil.RemoveCameraEffectInfo> removeCameraEffectList = cameraControllerComponent.RemoveCameraEffectList;
		for (int j = 0; j < removeCameraEffectList.Count; j++)
		{
			CameraUtil.RemoveCameraEffectInfo removeCameraEffectInfo = removeCameraEffectList.get_Item(j);
			if (removeCameraEffectInfo.UseLayerToRemove)
			{
				RemoveCameraEffect(removeCameraEffectInfo.EffectLayer, removeCameraEffectInfo.EffectName);
			}
			else
			{
				RemoveCameraEffect(removeCameraEffectInfo.EffectName);
			}
		}
		cameraControllerComponent.RemoveCameraEffectList.Clear();
		follow.cameraDataController.EffectState = _cameraEffectController.state;
		foreach (KeyValuePair<string, CameraFollow> item in timelineCameraDict)
		{
			CameraFollow value = item.Value;
			if (value != null && value.isActiveAndEnabled && value.cameraDataController != null)
			{
				value.cameraDataController.EffectState = _cameraEffectController.state;
			}
		}
	}

	private void UpdateFsmStateInfo(Entity cameraOwnerEntity, CameraFollow follow, bool isFirstTime)
	{
		UpdateOwnerEntityInfo(cameraOwnerEntity, follow, isFirstTime);
		MovementFSMComponent component = cameraOwnerEntity.GetComponent<MovementFSMComponent, Game>();
		if (component != null)
		{
			if (_lastFramePlayerMovementFsmState != component.MoveState)
			{
				OnPlayerMovementFsmStateChanged(follow, _lastFramePlayerMovementFsmState, component.MoveState);
				_lastFramePlayerMovementFsmState = component.MoveState;
			}
			if (_lastFramePlayerMovementFsmSubState != component.SubMoveState)
			{
				OnPlayerMovementFsmSubStateChanged(follow, _lastFramePlayerMovementFsmSubState, component.SubMoveState);
				_lastFramePlayerMovementFsmSubState = component.SubMoveState;
			}
		}
		PlayerCurrentWeaponComponent component2 = cameraOwnerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		Entity entity = World.GetEntity(component2.CurrentWeaponEntityId);
		if (entity != null)
		{
			WeaponFSMComponent component3 = entity.GetComponent<WeaponFSMComponent, Game>();
			if (component3 != null && _lastFrameWeaponFsmBaseState != component3.CurrentBaseState)
			{
				OnRepWeaponEntityFsmBaseStateChanged(follow, _lastFrameWeaponFsmBaseState, component3.CurrentBaseState);
				_lastFrameWeaponFsmBaseState = component3.CurrentBaseState;
			}
			if (component3 != null && _lastFrameWeaponFsmUpperAdditiveState != component3.CurrentUpperAdditiveState)
			{
				OnRepWeaponEntityFsmUpperAdditiveStateChanged(follow, _lastFrameWeaponFsmUpperAdditiveState, component3.CurrentUpperAdditiveState);
				_lastFrameWeaponFsmUpperAdditiveState = component3.CurrentUpperAdditiveState;
			}
		}
	}

	public void OnRepWeaponEntityFsmBaseStateChanged(CameraFollow follow, byte oldState, byte newState)
	{
		EWeaponMainStateType eWeaponMainStateType = (EWeaponMainStateType)oldState;
		if (eWeaponMainStateType == EWeaponMainStateType.WS_EnterHipFire || eWeaponMainStateType == EWeaponMainStateType.WS_Fire)
		{
			follow.SetBool(AnimParamDefine.IsFire, value: false);
		}
		eWeaponMainStateType = (EWeaponMainStateType)newState;
		if (eWeaponMainStateType == EWeaponMainStateType.WS_EnterHipFire || eWeaponMainStateType == EWeaponMainStateType.WS_Fire)
		{
			follow.SetBool(AnimParamDefine.IsFire, value: true);
		}
	}

	public void OnRepWeaponEntityFsmUpperAdditiveStateChanged(CameraFollow follow, byte oldState, byte newState)
	{
		switch ((EWeaponUpperAdditiveStateType)oldState)
		{
		case EWeaponUpperAdditiveStateType.Aim:
			follow.SetBool(AnimParamDefine.IsAim, value: false);
			break;
		case EWeaponUpperAdditiveStateType.AdsActive:
			follow.SetBool(AnimParamDefine.IsAds, value: false);
			break;
		}
		switch ((EWeaponUpperAdditiveStateType)newState)
		{
		case EWeaponUpperAdditiveStateType.Aim:
			follow.SetBool(AnimParamDefine.IsAim, value: true);
			break;
		case EWeaponUpperAdditiveStateType.Zooming:
		case EWeaponUpperAdditiveStateType.AdsActive:
			follow.SetBool(AnimParamDefine.IsAds, value: true);
			break;
		case EWeaponUpperAdditiveStateType.ZoomingRecover:
			follow.SetBool(AnimParamDefine.IsAds, value: false);
			break;
		case EWeaponUpperAdditiveStateType.None:
			follow.SetBool(AnimParamDefine.IsAim, value: false);
			follow.SetBool(AnimParamDefine.IsAds, value: false);
			break;
		}
	}

	public void OnPlayerMovementFsmStateChanged(CameraFollow follow, EMoveState oldState, EMoveState newState)
	{
		if (oldState == EMoveState.Jump)
		{
			follow.SetBool(AnimParamDefine.IsJump, value: false);
		}
		if (newState == EMoveState.Jump)
		{
			follow.SetBool(AnimParamDefine.IsJump, value: true);
		}
	}

	public void OnPlayerMovementFsmSubStateChanged(CameraFollow follow, ESubMoveState oldState, ESubMoveState newState)
	{
		switch (oldState)
		{
		case ESubMoveState.Walk_Gallop:
			follow.SetBool(AnimParamDefine.IsGallop, value: false);
			break;
		case ESubMoveState.Walk_Sprint:
			follow.SetBool(AnimParamDefine.IsSprint, value: false);
			break;
		case ESubMoveState.Idle_Casual:
			follow.SetBool(AnimParamDefine.IsCasual, value: false);
			break;
		}
		switch (newState)
		{
		case ESubMoveState.Walk_Gallop:
			follow.SetBool(AnimParamDefine.IsGallop, value: true);
			break;
		case ESubMoveState.Walk_Sprint:
			follow.SetBool(AnimParamDefine.IsSprint, value: true);
			break;
		case ESubMoveState.Idle_Casual:
			follow.SetBool(AnimParamDefine.IsCasual, value: true);
			break;
		}
	}

	public void OnRepPlayerEntityFsmStateChanged(byte oldState, byte newState)
	{
	}

	private void UpdateOwnerEntityInfo(Entity ownerEntity, CameraFollow follow, bool isFirstTime)
	{
		bool isDead = follow.cameraDataController.OwnerInfo.IsDead;
		follow.SetBool(AnimParamDefine.IsDead, isDead);
		if (isDead)
		{
			if (isFirstTime)
			{
				follow.SetBool(AnimParamDefine.AlreadyDead, value: true);
			}
		}
		else
		{
			follow.SetBool(AnimParamDefine.AlreadyDead, value: false);
		}
	}

	public void InitCameraFollow(CameraFollow cameraFollow, uint cameraFollowOwnerId = 0u, bool needRecycle = true)
	{
		Log.Publish("[Camera Manager] InitCameraFollow" + cameraFollowOwnerId);
		Entity entity = ((cameraFollowOwnerId != 0) ? World.GetEntity(cameraFollowOwnerId) : _parentCameraEntityActor.OwnerEntity);
		BindCameraFollow(cameraFollow, entity);
		if (entity != null && entity.ID != _currentOwnerEntityId)
		{
			if (cameraFollow != null)
			{
				cameraFollow.isUserControlled = true;
				AddOutputCamera(cameraFollow);
				cameraFollow.Activate();
			}
		}
		else if (_parentCameraEntityActor.currentOwnerEntityId != 0)
		{
			SetMainFollow(cameraFollow, needRecycle);
		}
		else
		{
			cameraFollow.isUserControlled = false;
			RemoveOutputCamera(cameraFollow);
			cameraFollow.Deactivate();
		}
	}

	private void BindCameraFollow(CameraFollow cameraFollow, Entity ownerEntity)
	{
		ICameraDataController dataController = new CameraDataController(World, ownerEntity, CameraColliderAgainst);
		cameraFollow.SetDataController(dataController);
		if (ownerEntity != null)
		{
			cameraFollow.SetFollowTarget(World, ownerEntity);
			UpdateCameraDataController(ownerEntity, cameraFollow, Time.deltaTime, isFirstTime: true);
		}
		cameraFollow.ForceInitCameraPos();
		cameraFollow.ForceInitUpdate(Time.deltaTime);
	}

	public void SetMainFollow(CameraFollow cameraFollow, bool needRecycle = true)
	{
		if ((object)mainControlCamera == cameraFollow)
		{
			return;
		}
		ResetCachedFsmState();
		CameraFollow cameraFollow2 = mainControlCamera;
		uint arg = 0u;
		if (cameraFollow2 != null)
		{
			if (cameraFollow2.cameraDataController != null && cameraFollow2.cameraDataController.Entity != null)
			{
				arg = cameraFollow2.cameraDataController.Entity.ID;
			}
			DeactivateCameraFollow(cameraFollow2, needRecycle);
		}
		if (cameraFollow != null)
		{
			cameraFollow.isUserControlled = true;
			AddOutputCamera(cameraFollow);
			cameraFollow.Activate();
		}
		mainControlCamera = cameraFollow;
		World.GetService<IMessageSystem>("MessageService").DoBroadCast(8100u, arg, _parentCameraEntityActor.currentOwnerEntityId, false);
	}

	private void DeactivateCameraFollow(CameraFollow targetCameraFollow, bool needRecycle = true)
	{
		targetCameraFollow.isUserControlled = false;
		RemoveOutputCamera(targetCameraFollow);
		RemoveVirtualCamera(targetCameraFollow._internalVcam);
		targetCameraFollow.Deactivate();
		if (needRecycle)
		{
			Vector3 position = targetCameraFollow.transform.position;
			Quaternion rotation = targetCameraFollow.transform.rotation;
			_poolService.GetDefault().Release(targetCameraFollow.gameObject);
			if (targetCameraFollow != null && targetCameraFollow.transform != null)
			{
				targetCameraFollow.transform.position = position;
				targetCameraFollow.transform.rotation = rotation;
			}
		}
	}

	private CameraFollow FindCameraFollow(IVirtualCamera vcam)
	{
		foreach (ILogicCamera outputCamera in _outputCameras)
		{
			if (outputCamera is CameraFollow cameraFollow && cameraFollow.activeCinemachineCamera == vcam)
			{
				return cameraFollow;
			}
		}
		return null;
	}

	public void SetMainObserver(IRenderCamera renderCamera)
	{
		mainObserveCamera = renderCamera;
	}

	public void AddOutputCamera(ILogicCamera camera)
	{
		_outputCameras.Add(camera);
	}

	public void RemoveOutputCamera(ILogicCamera camera)
	{
		if (_outputCameras.Contains(camera))
		{
			_outputCameras.Remove(camera);
		}
	}

	public void RemoveVirtualCamera(IVirtualCamera virtualCamera)
	{
		if (virtualCamera == null)
		{
			return;
		}
		List<IVirtualCamera> virtualCameras = _virtualCameras;
		virtualCameras.Remove(virtualCamera);
		if (virtualCamera.vcamGameObj == null)
		{
			return;
		}
		Transform transform = virtualCamera.vcamGameObj.transform;
		if (transform.childCount <= 0)
		{
			return;
		}
		List<IVirtualCamera> list = new List<IVirtualCamera>();
		foreach (IVirtualCamera item in virtualCameras)
		{
			if (item.vcamGameObj.transform.IsChildOf(transform))
			{
				list.Add(item);
			}
		}
		foreach (IVirtualCamera item2 in list)
		{
			virtualCameras.Remove(item2);
		}
	}

	public IVirtualCamera ObtainVirtualCamera(GameObject vcamGameObj)
	{
		vcamGameObj.TryGetComponent<CinemachineVirtualCameraBase>(out var component);
		if (component == null)
		{
			return null;
		}
		return CreateVirtualCamera(component);
	}

	public IVirtualCamera ObtainVirtualCamera(object vcam)
	{
		IVirtualCamera virtualCamera = GetVirtualCamera(vcam);
		if (virtualCamera != null)
		{
			return virtualCamera;
		}
		return CreateVirtualCamera(vcam);
	}

	public IVirtualCamera ObtainVirtualCamera(CinemachineVirtualCameraBase vcam)
	{
		IVirtualCamera virtualCamera = GetVirtualCamera(vcam);
		if (virtualCamera != null)
		{
			return virtualCamera;
		}
		return CreateVirtualCamera(vcam);
	}

	public void AddVirtualCamera(IVirtualCamera virtualCamera)
	{
		List<IVirtualCamera> virtualCameras = _virtualCameras;
		virtualCameras.Add(virtualCamera);
		CinemachineVirtualCameraBase[] componentsInChildren = virtualCamera.vcamGameObj.GetComponentsInChildren<CinemachineVirtualCameraBase>(includeInactive: true);
		foreach (CinemachineVirtualCameraBase cinemachineVirtualCameraBase in componentsInChildren)
		{
			IVirtualCamera virtualCamera2 = GetVirtualCamera(cinemachineVirtualCameraBase);
			if (virtualCamera2 == null)
			{
				virtualCamera2 = CreateVirtualCamera(cinemachineVirtualCameraBase);
			}
			if (virtualCamera2 != null)
			{
				virtualCameras.Add(virtualCamera2);
			}
		}
	}

	public static IVirtualCamera CreateVirtualCamera(object vcam)
	{
		if (vcam is IVirtualCamera)
		{
			return vcam as IVirtualCamera;
		}
		if (vcam is CinemachineStateDrivenCamera)
		{
			return new CinemachineStateDrivenCameraHandle(vcam as CinemachineStateDrivenCamera);
		}
		if (vcam is CinemachineVirtualCameraBase)
		{
			return new CinemachineVirtualCameraHandle(vcam as CinemachineVirtualCameraBase);
		}
		return null;
	}

	public IVirtualCamera GetVirtualCamera(object proxy)
	{
		IVirtualCamera result = null;
		if (proxy == null)
		{
			return null;
		}
		foreach (IVirtualCamera virtualCamera in _virtualCameras)
		{
			if (virtualCamera.proxy == proxy)
			{
				result = virtualCamera;
				break;
			}
		}
		return result;
	}

	public IVirtualCamera GetVirtualCamera(GameObject vcamGameObj)
	{
		IVirtualCamera result = null;
		if (vcamGameObj == null)
		{
			return null;
		}
		foreach (IVirtualCamera virtualCamera in _virtualCameras)
		{
			if (virtualCamera.vcamGameObj == vcamGameObj)
			{
				result = virtualCamera;
				break;
			}
		}
		return result;
	}

	public bool IsActiveChild(CinemachineVirtualCameraBase virtualCamera)
	{
		if (mainControlCamera == null || mainControlCamera.activeCinemachineCamera == null)
		{
			return false;
		}
		return virtualCamera.VirtualCameraGameObject == mainControlCamera.activeCinemachineCamera.VirtualCameraGameObject;
	}

	public void AddCameraEffect(string effectAssetName, bool isAiming, float attenuationCurveX = 0f)
	{
		if (!(mainControlCamera != null))
		{
			return;
		}
		if (!CameraEffectDict.TryGetValue(effectAssetName, out var value))
		{
			value = AssetFacade4Battle.LoadAsset<CameraEffectConfigBase>(effectAssetName);
			if (value == null)
			{
				return;
			}
			CameraEffectDict.Add(effectAssetName, value);
		}
		AddShakeEffect(value, isAiming, attenuationCurveX);
	}

	public void RemoveCameraEffect(string effectAssetName)
	{
		_cameraEffectController.RemoveCameraEffect(effectAssetName);
	}

	public void RemoveCameraEffect(CameraEffectLayer effectLayer, string effectAssetName)
	{
		_cameraEffectController.RemoveCameraEffect(effectLayer, effectAssetName);
	}

	public void AddShakeEffect(CameraEffectConfigBase config, bool isAiming, float attenuationCurveX = 0f)
	{
		CameraShakeEffect oneObject = CommonObjectPool.Instance().GetOneObject<CameraShakeEffect>();
		oneObject.Init(config, attenuationCurveX, isAiming);
		_cameraEffectController.AddCameraEffect(oneObject);
	}

	public void RemoveAllCameraEffectOnLayer(CameraEffectLayer layer)
	{
		_cameraEffectController.RemoveAllCameraEffectOnLayer(layer);
	}

	public bool GetCameraEffectExist(CameraEffectLayer layer)
	{
		return _cameraEffectController.GetCameraEffectExist(layer);
	}

	private float GetPawnZoomMagnification(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return 0f;
		}
		return pawnEntity.GetComponent<PlayerAimViewComponent, Game>()?.ZoomMagnification ?? 0f;
	}

	private float3 GetPawnVelocity(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return float3.zero;
		}
		if (pawnEntity.IsAutonomousEntity(World) && pawnEntity.GetEntityActor<IEntityActor>() is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy)
		{
			return kinematicCharacterControllerProxy.GetBaseVelocity();
		}
		return pawnEntity.GetComponent<VelocityComponent, Game>()?.ActualVelocity ?? float3.zero;
	}

	private float3 GetPawnAimPoint(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return float3.zero;
		}
		return pawnEntity.GetComponent<PlayerAimViewComponent, Game>()?.RelativeCameraAimPoint ?? float3.zero;
	}

	private float GetCurrentCameraDistance(CameraFollow cameraFollow)
	{
		float result = 0f;
		if (cameraFollow.follow != null)
		{
			Vector3 a = ((cameraFollow.followMesh != null) ? cameraFollow.followMesh.position : cameraFollow.follow.position);
			Vector3 position = cameraFollow.cameraDataController.CameraData.position;
			result = Vector3.Distance(a, position);
		}
		return result;
	}
}
