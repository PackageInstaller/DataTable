using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Tools;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.World;

public class CameraFixedFollow : CameraFixedFollowBase
{
	public const float FACE_MAX_FOV = 30f;

	public const float FACE_MIN_FOV = 20f;

	[Header("特写远近变化速度")]
	public float faceDistanceSpeed = 0.5f;

	[Header("特写最大距离")]
	public float faceMaxDistance = 2f;

	[Header("特写最小距离")]
	public float faceMinDistance = 1.9f;

	private Vector3 m_faceOffset = new Vector3(0f, 0f, 0f);

	public Vector3 entityHipOffset = new Vector3(0f, 0f, 0f);

	private float m_photoPinchSpeed = 0.025f;

	private bool m_isPC;

	[Header("特写fov")]
	public float faceFOV = 50f;

	[SerializeField]
	private float maxFaceFov = 30f;

	[SerializeField]
	private float minFaceFov = 20f;

	[Header("特写动画时间")]
	public float faceAnimTime = 0.5f;

	private bool isFaceAnimTime;

	public float delayZoomTime = 0.12f;

	private float m_curDelayTime;

	public Action<float> zoomInAction;

	public Action<float> zoomOutAction;

	private bool m_register;

	private float fixScale = 1f;

	public bool isInFace { get; private set; }

	public Vector3 normalOffset { get; private set; }

	public Vector3 entityOffset { get; private set; } = new Vector3(0f, 0f, 0f);

	private float m_normalFOV => CameraManager.GetTactics(m_virCamera).DefaultFOV;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventManager.AddEvent(Lens.Gameplay.Modules.BigWorld.EEventType.SwitchControlEntity, OnSwitchControllingEntity);
		EventManager.AddEvent(Lens.Gameplay.Modules.BigWorld.EEventType.SwitchHeroEntity, OnSwitchControllingEntity);
		m_isPC = AppConfigManager.IsPcPlatform;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		TryRegister3CEntityEvent();
	}

	private void TryRegister3CEntityEvent()
	{
		if (!m_register)
		{
			m_register = AzurWorld.playerMgr.myPlayerUnit.Register3CEntityEvent(OnPlayerEventCheck);
		}
	}

	private void OnPlayerEventCheck(EUIEventType type, Lens.Gameplay.Modules.BigWorld.BaseEventArgs args)
	{
		if (type == EUIEventType.CameraLookAtNotice && ((CameraLookAtNoticeArgs)args).isLookAt)
		{
			ZoomOutWithTarget();
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		EventManager.RemoveEvent(Lens.Gameplay.Modules.BigWorld.EEventType.SwitchControlEntity, OnSwitchControllingEntity);
		EventManager.RemoveEvent(Lens.Gameplay.Modules.BigWorld.EEventType.SwitchHeroEntity, OnSwitchControllingEntity);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		if (m_register)
		{
			AzurWorld.playerMgr.myPlayerUnit?.Unregister3CEntityEvent(OnPlayerEventCheck);
			m_register = false;
		}
		if (isInFace)
		{
			ZoomOutWithTarget();
		}
	}

	private void OnDestroy()
	{
	}

	private void OnSwitchControllingEntity(Lens.Gameplay.Modules.BigWorld.EEventType type, Lens.Gameplay.Modules.BigWorld.BaseEventArgs args)
	{
		SwitchControllingEntity(type, args);
	}

	public void SwitchControllingEntity(Lens.Gameplay.Modules.BigWorld.EEventType type, Lens.Gameplay.Modules.BigWorld.BaseEventArgs args, bool force = false)
	{
		if (args is CommonIntEventArgs e && EntityManager.MainPlayer?.entity?.data.entityId != e.entityId)
		{
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(m_virCamera);
		if (m_virCamera == null || tactics == null || EntityManager.ControllingEntity == null || !m_virCamera.enabled)
		{
			return;
		}
		if (EntityManager.ControllingEntity.entity is MountEntity mountEntity)
		{
			if (mountEntity.data.entityType == EEntityType.Mount && mountEntity.data.rider?.GetEntity<AliveEntity>() != null && ((tactics is RiderCameraTacticsManager || tactics is PhotoCameraTacticsManager) | force))
			{
				Vector3 vector = Vector3.zero;
				fixScale = 1f;
				if (mountEntity.data.mountProperty is MountVehicleProperty mountVehicleProperty)
				{
					fixScale = EntityManager.GetMountScale(mountVehicleProperty.config.scalebyRiderE).z;
					vector = EntityManager.GetMountOffset(mountVehicleProperty.config.saddleOffsetbyRiderE) * fixScale;
				}
				TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(mountEntity.data.rider.GetEntity<AliveEntity>().data.unitConfig.id);
				float y = data.fallowCamShift * fixScale;
				float y2 = data.focusCamShift * fixScale;
				Vector3 zero = Vector3.zero;
				zero.y = y;
				Vector3 zero2 = Vector3.zero;
				zero2.y = y2;
				SetFaceOffset(zero, zero2 + vector);
				RefreshEntityHipOffset(EntityManager.ControllingEntity);
				tactics.SetCameraDefaultOffset(GetNormalCamOffsetConfig(), isApply: false);
				PlayOffset();
			}
		}
		else
		{
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.unitConfig.id);
			float fallowCamShift = data2.fallowCamShift;
			float focusCamShift = data2.focusCamShift;
			Vector3 zero3 = Vector3.zero;
			zero3.y = fallowCamShift;
			Vector3 zero4 = Vector3.zero;
			zero4.y = focusCamShift;
			SetFaceOffset(zero3, zero4);
			RefreshEntityHipOffset(EntityManager.ControllingEntity);
			tactics.SetCameraDefaultOffset(GetNormalCamOffsetConfig(), isApply: false);
			PlayOffset();
		}
	}

	protected override void On_PinchHandle(Gesture gesture)
	{
		if (!CinemachineCore.Instance.IsLive(m_virCamera))
		{
			return;
		}
		float num = gesture.deltaPinch;
		if (!canPinch || isFaceAnimTime || !CameraManager.canScaleView || (CameraManager.GetTactics() != null && CameraManager.GetTactics().freezePinch))
		{
			return;
		}
		if (isInFace)
		{
			float num2 = (distanceMax - distanceMin) / (maxFaceFov - minFaceFov);
			num = num * faceDistanceSpeed * num2;
		}
		else if (LuaShitManager.PhotoManager.DoFunc<bool>("isInPhoto") && !m_isPC && !InputManager.IsEnableGamePad)
		{
			num *= m_photoPinchSpeed;
		}
		float cameraDistance = m_virCameraTransposer.m_CameraDistance;
		float num3 = m_virCameraTransposer.m_CameraDistance - num;
		PlayDistance(Mathf.Clamp(num3, distanceMin, distanceMax));
		if (!CameraManager.isNeedShowFace)
		{
			return;
		}
		if (isInFace)
		{
			float t = (m_virCameraTransposer.m_CameraDistance - distanceMin) / (distanceMax - distanceMin);
			float fov = Mathf.Lerp(minFaceFov, maxFaceFov, t);
			PlayFaceTargetFov(fov, 0.1f);
		}
		if (isInFace)
		{
			if (num < 0f && cameraDistance == distanceMax && num3 > distanceMax)
			{
				m_curDelayTime += Time.deltaTime;
				if (m_curDelayTime >= delayZoomTime / 2f)
				{
					ZoomOutWithTarget();
					m_curDelayTime = 0f;
				}
			}
			else
			{
				m_curDelayTime = 0f;
			}
		}
		else if (num > 0f && cameraDistance == distanceMin && num3 <= distanceMin)
		{
			m_curDelayTime += Time.deltaTime;
			if (m_curDelayTime >= delayZoomTime)
			{
				ZoomInWithTarget();
				m_curDelayTime = 0f;
			}
		}
		else
		{
			m_curDelayTime = 0f;
		}
	}

	public void ZoomInWithTarget()
	{
		if (InputManager.IsForbid())
		{
			m_curDelayTime = 0f;
		}
		else
		{
			if (!CinemachineCore.Instance.IsLive(m_virCamera) || CameraManager.IsCurrentCamera(ECameraType.SoftLock))
			{
				return;
			}
			CameraManager.GetTactics(m_virCamera).StopAllBehavior();
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity == null || (aliveEntity.state.currentFsmStateType != EFsmStateType.Skill && aliveEntity.data.aliveState == EEntityAliveState.Alive))
			{
				isFaceAnimTime = false;
				distanceMax = faceMaxDistance;
				faceMinDistance = faceMaxDistance - 0.1f;
				distanceMin = faceMinDistance;
				isInFace = true;
				EntityManager.SetAllHudVisible(show: false);
				SetHideDamageAndFloatingBar(showState: false);
				float num = m_virCamera.LookAt.rotation.eulerAngles.y - 180f;
				int num2 = 0;
				if (math.abs(m_virCameraPOV.m_HorizontalAxis.Value - num) > 180f)
				{
					num = ((!(num > 0f)) ? (num + 360f) : (num - 360f));
				}
				m_virCameraTransposer.m_CameraDistance = faceMaxDistance;
				isFaceAnimTime = true;
				if (EntityManager.ControllingEntity != null && !AzurWorld.photoMgr.pagePhotoOpened)
				{
					HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
					heroSetIKWeightTransmitArgs.weight = 0f;
					EntityManager.ControllingEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
					heroSetIKWeightTransmitArgs.Free();
					EntityManager.ControllingEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.CameraZoomIn, null);
				}
				ExternalManager.DispatchEvent(EExternalEventType.CameraZoomIn);
				if (Azur.Gameplay.UI.UIManager.GetPage(UIPageName.pagePhoto) == null)
				{
					Azur.Gameplay.UI.UIManager.Open(UIPageName.pageFaceIn);
				}
				PlayZoomInAnim(maxFaceFov, faceAnimTime, GetFaceOffsetConfig(), num, num2, faceMaxDistance);
				zoomInAction?.Invoke(m_virCameraTransposer.m_CameraDistance);
				CameraManager.SetCameraColliderIsInFace(isInFace: true);
			}
		}
	}

	private void SetHideDamageAndFloatingBar(bool showState)
	{
		(Lens.Gameplay.Modules.BigWorld.UI.UIManager.GetBlock<DamageTextBlock>() as DamageTextBlock).SetRenderState(showState);
		(Lens.Gameplay.Modules.BigWorld.UI.UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock).head_root?.gameObject.SetActive(showState);
	}

	public void ZoomOutWithTarget(bool action = true)
	{
		if (!isInFace)
		{
			return;
		}
		isFaceAnimTime = false;
		EntityManager.SetAllHudVisible(show: true);
		SetHideDamageAndFloatingBar(showState: true);
		ZoomOutCameraDisSet();
		isInFace = false;
		if (EntityManager.ControllingEntity != null && !AzurWorld.photoMgr.pagePhotoOpened)
		{
			AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
			if (entity.state.currentFsmStateType == EFsmStateType.Idle)
			{
				HeroSetIKWeightTransmitArgs heroSetIKWeightTransmitArgs = ClassManager.Get<HeroSetIKWeightTransmitArgs>();
				heroSetIKWeightTransmitArgs.weight = 1f;
				entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.SetIKWeight, heroSetIKWeightTransmitArgs);
				heroSetIKWeightTransmitArgs.Free();
			}
			entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.CameraZoomOut, null);
		}
		if (!CinemachineCore.Instance.IsLive(m_virCamera))
		{
			m_virCameraTransposer.m_TrackedObjectOffset = GetNormalCamOffsetConfig();
			m_virCamera.m_Lens.FieldOfView = m_normalFOV;
		}
		else
		{
			PlayZoomOutAnim();
		}
		if (action)
		{
			ExternalManager.DispatchEvent(EExternalEventType.CameraZoomOut);
			if (Azur.Gameplay.UI.UIManager.GetPage(UIPageName.pageFaceIn) != null)
			{
				Azur.Gameplay.UI.UIManager.Close(UIPageName.pageFaceIn);
			}
			zoomOutAction?.Invoke(m_virCameraTransposer.m_CameraDistance);
		}
		CameraManager.SetCameraColliderIsInFace(isInFace: false);
	}

	public void SetFaceOffset(Vector3 normal, Vector3 face)
	{
		m_faceOffset = face;
		normalOffset = normal;
	}

	public void PlayOffset()
	{
		CameraManager.GetTactics(m_virCamera).SwitchPlayOffset(isInFace ? GetFaceOffsetConfig() : GetNormalCamOffsetConfig());
	}

	public void PlayFaceTargetFov(float fov, float time, Action<bool> callback = null)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(m_virCamera);
		tactics.StopBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV);
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, fov, MyCurve.liner, 0.1f, unscaleTime: false, callback);
	}

	public void PlayDistance(float dis, float time = 0.1f)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(m_virCamera);
		tactics.StopBehavior(CameraBehaviorComponent.BehaviorEnum.EDis);
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, dis, MyCurve.liner, time, unscaleTime: false);
	}

	public void ApplyGamepadPinch(float stickY)
	{
		if (!(Mathf.Abs(stickY) < CameraManager.globalConfig.CAMERA_ZOOM_CONTROLLER_THRESHOLD))
		{
			On_PinchHandle(new Gesture
			{
				deltaPinch = stickY * 0.2f
			});
		}
	}

	public void ApplyGamepadRotate(float stickX, float stickY)
	{
		if (!(m_virCameraPOV == null))
		{
			CameraGlobalConfig globalConfig = CameraManager.globalConfig;
			if (CameraManager.PadCameraHorizontalFlip)
			{
				stickX = 0f - stickX;
			}
			if (CameraManager.PadCameraVerticalFlip)
			{
				stickY = 0f - stickY;
			}
			float deltaTime = Time.deltaTime;
			float rawBaseSensitivity = globalConfig.RawBaseSensitivity;
			float num = globalConfig.ConvertToGamepadAxisBaseValue(stickX) * rawBaseSensitivity;
			float num2 = globalConfig.ConvertToGamepadAxisBaseValue(stickY) * rawBaseSensitivity;
			m_virCameraPOV.m_HorizontalAxis.Value += num * m_virCameraPOV.m_HorizontalAxis.m_MaxSpeed * deltaTime;
			m_virCameraPOV.m_VerticalAxis.Value -= num2 * m_virCameraPOV.m_VerticalAxis.m_MaxSpeed * deltaTime;
		}
	}

	public void PlayZoomInAnim(float fov, float time, Vector3 offset, float targetHorValue, float targetVecValue, float dis)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(m_virCamera);
		tactics.StopAllBehavior();
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, fov, MyCurve.liner, faceAnimTime, unscaleTime: false, OnZoomEnd);
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, offset, MyCurve.liner, faceAnimTime, unscaleTime: false);
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, dis, MyCurve.liner, faceAnimTime, unscaleTime: false);
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, targetHorValue, MyCurve.liner, faceAnimTime, unscaleTime: false);
		tactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, targetVecValue, MyCurve.liner, faceAnimTime, unscaleTime: false);
	}

	public void PlayZoomOutAnim()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(m_virCamera);
		if (tactics != null)
		{
			tactics.StopAllBehavior();
			tactics.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, MyCurve.liner, 0.1f, unscaleTime: false, OnZoomEnd);
			tactics.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, MyCurve.liner, 0.1f, unscaleTime: false);
			tactics.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, MyCurve.liner, 0.1f, unscaleTime: false);
		}
	}

	private void OnZoomEnd(bool isSuccess)
	{
		isFaceAnimTime = false;
		canPinch = true;
	}

	public Vector3 GetNormalCamOffsetConfig()
	{
		return entityHipOffset + normalOffset + entityOffset;
	}

	public Vector3 GetFaceOffsetConfig()
	{
		return entityHipOffset + m_faceOffset + entityOffset;
	}

	public void RefreshEntityHipOffset(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		StateBakeAnimationConfig bakeAnimationConfig = entity.data.characterControlProperty.bakeAnimationConfig;
		if (bakeAnimationConfig != null)
		{
			StateBakeAnimationInfo stateBakeAnimationInfo = bakeAnimationConfig.GetStateBakeAnimationInfo(entity.state.currentFsmStateType);
			if (stateBakeAnimationInfo != null)
			{
				entityHipOffset = stateBakeAnimationInfo.averageHipsOffset * entity.data.GetModelScale().x;
				if (entity is MountEntity mountEntity && mountEntity.data.mountType == EMountType.Vehicle)
				{
					entityHipOffset *= fixScale;
				}
			}
		}
		else
		{
			entityHipOffset = Vector3.zero;
		}
	}

	public void SetEntityOffset(Vector3 offset)
	{
		entityOffset = offset;
	}

	private void ZoomOutCameraDisSet()
	{
		if (CameraManager.GetTactics() is RiderCameraTacticsManager riderCameraTacticsManager)
		{
			if (BattleManager.IsInBattle(EntityManager.MainPlayer))
			{
				distanceMax = riderCameraTacticsManager.battleCameraMaxiDistance;
				distanceMin = riderCameraTacticsManager.battleCameraMiniDistance;
			}
			else
			{
				distanceMax = riderCameraTacticsManager.rideStateCameraConfig.m_MaxDistance;
				distanceMin = riderCameraTacticsManager.rideStateCameraConfig.m_MinDistance;
			}
		}
		else if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			if (CameraManager.GetTactics(m_virCamera) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
			{
				distanceMax = newBigWorldCameraTacticsManager.battleCameraMaxDistance;
				distanceMin = newBigWorldCameraTacticsManager.battleCameraMiniDistance;
			}
			else
			{
				distanceMax = CameraManager.GetTactics(m_virCamera)?.DefaultDis ?? BattleConfigManager.Data.worldCameraMaxDistance;
				distanceMin = BattleConfigManager.Data.worldCameraMinDistance;
			}
		}
		else
		{
			distanceMax = BattleConfigManager.Data.worldCameraMaxDistance;
			distanceMin = BattleConfigManager.Data.worldCameraMinDistance;
		}
	}
}
