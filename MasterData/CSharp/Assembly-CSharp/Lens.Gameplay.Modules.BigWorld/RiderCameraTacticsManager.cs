using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RiderCameraTacticsManager : NewCameraTacticsBase
{
	private CameraFixedFollow m_fixFollow;

	private float BigWorldFOV;

	private Vector2 BigWorldRotateAngle;

	private float m_battleCameraMiniDistance;

	private float m_battleCameraMaxDistance;

	private CameraDoTweenParameters m_cameraDoTweenParameters;

	private CameraResetComponent m_resetComponent;

	private float switchPlayOffsetTime = 0.1f;

	private EFsmStateType m_curStateType;

	private int m_lastControllingEntityId = -1;

	private float m_FollowNodeSmoothTime = 0.2f;

	private float m_LookNodeSmoothTime = 0.2f;

	public float battleCameraMiniDistance => m_battleCameraMiniDistance;

	public float battleCameraMaxiDistance => m_battleCameraMaxDistance;

	public MountStateCamera rideStateCameraConfig { get; private set; }

	public CameraFixedFollow fixFollow => m_fixFollow;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		m_fixFollow = cameraPrefab.GetComponent<CameraFixedFollow>();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		m_battleCameraMiniDistance = BattleConfigManager.Data.battleCameraMiniDistance;
		m_battleCameraMaxDistance = BattleConfigManager.Data.battleCameraMaxDistance;
		DefaultCameraPriorityType = ECameraPriorityType.MainCamera;
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		m_cameraDoTweenParameters = cinemachineCameraPrefab.GetOrAddComponent<CameraDoTweenParameters>();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		m_resetComponent = AddOrGetCameraComponent<CameraResetComponent>(this);
		AddOrGetCameraComponent<CameraBehaviorComponent>(null);
	}

	public override void UpdateLookAtNode()
	{
		if (m_curStateType != EFsmStateType.FlyDismount && m_curStateType != EFsmStateType.GroundDismount && m_curStateType != EFsmStateType.HookFlyDismount && m_curStateType != EFsmStateType.WaterSurfaceDismount)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity == null || controllingEntity.entity.data.entityType != EEntityType.Hero)
			{
				base.UpdateLookAtNode();
			}
			return;
		}
		Transform transform = CameraManager.GetFollowTransform();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		if (transform == null)
		{
			EntityHandle controllingEntity2 = EntityManager.ControllingEntity;
			if (controllingEntity2 != null)
			{
				transform = controllingEntity2.entity.transform.GetRawTransform();
			}
		}
		if (!(transform == null) && !(lookAtNode == null))
		{
			m_LookNodeSmoothTime = Mathf.Lerp(m_LookNodeSmoothTime, Time.deltaTime, Time.deltaTime * 2f);
			lookAtNode.transform.position = Vector3.SmoothDamp(lookAtNode.transform.position, transform.position, ref m_FollowSmoothSpeed, m_LookNodeSmoothTime);
			lookAtNode.transform.rotation = transform.rotation;
		}
	}

	public override void UpdateFollowNode()
	{
		if (m_curStateType != EFsmStateType.FlyDismount && m_curStateType != EFsmStateType.HookFlyDismount && m_curStateType != EFsmStateType.GroundDismount && m_curStateType != EFsmStateType.WaterSurfaceDismount && m_curStateType != EFsmStateType.GlideDismount)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.entity.data.entityType == EEntityType.Hero)
			{
				m_lastControllingEntityId = controllingEntity.entity.data.entityId;
				return;
			}
			if (controllingEntity != null && CameraManager.GetFollowTransform() == null)
			{
				int entityId = controllingEntity.entity.data.entityId;
				if (entityId != m_lastControllingEntityId)
				{
					m_lastControllingEntityId = entityId;
					GameObject followNode = CameraManager.GetFollowNode();
					if (followNode != null)
					{
						m_FollowSmoothSpeed = Vector3.zero;
						followNode.transform.position = controllingEntity.entity.transform.position;
						followNode.transform.rotation = controllingEntity.entity.transform.rotation;
					}
					return;
				}
				m_lastControllingEntityId = entityId;
			}
			base.UpdateFollowNode();
			return;
		}
		Transform transform = CameraManager.GetFollowTransform();
		GameObject followNode2 = CameraManager.GetFollowNode();
		if (transform == null)
		{
			EntityHandle controllingEntity2 = EntityManager.ControllingEntity;
			if (controllingEntity2 != null)
			{
				transform = controllingEntity2.entity.transform.GetRawTransform();
			}
		}
		if (!(transform == null) && !(followNode2 == null))
		{
			m_FollowNodeSmoothTime = Mathf.Lerp(m_FollowNodeSmoothTime, Time.deltaTime, Time.deltaTime * 2f);
			followNode2.transform.position = Vector3.SmoothDamp(followNode2.transform.position, transform.position, ref m_FollowSmoothSpeed, m_FollowNodeSmoothTime);
			followNode2.transform.rotation = transform.rotation;
		}
	}

	protected override void InitializeDefaultParam()
	{
		base.InitializeDefaultParam();
		BigWorldFOV = DefaultFOV;
		BigWorldRotateAngle = new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue);
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		CameraManager.SetFollowTarget(null);
	}

	public void SetCameraLimitDistance(float minDistance, float maxDistance)
	{
		m_battleCameraMiniDistance = minDistance;
		m_battleCameraMaxDistance = maxDistance;
	}

	public override void OnEnterBattle()
	{
		base.OnEnterBattle();
		DefaultFOV = BattleConfigManager.Data.battleFOV;
		m_cameraDoTweenParameters.DoTween(cineMachineCamera.m_Lens.FieldOfView, DefaultFOV, new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue), BattleConfigManager.Data.battleRotateAngleY);
		m_fixFollow.distanceMin = BattleConfigManager.Data.battleCameraMiniDistance;
		pov.m_VerticalAxis.m_MinValue = BattleConfigManager.Data.battleRotateAngleY.x;
		pov.m_VerticalAxis.m_MaxValue = BattleConfigManager.Data.battleRotateAngleY.y;
		m_fixFollow?.ZoomOutWithTarget();
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		DefaultFOV = BigWorldFOV;
		m_fixFollow.distanceMin = BattleConfigManager.Data.worldCameraMinDistance;
		m_cameraDoTweenParameters.DoTween(cineMachineCamera.m_Lens.FieldOfView, DefaultFOV, new Vector2(pov.m_VerticalAxis.m_MinValue, pov.m_VerticalAxis.m_MaxValue), BigWorldRotateAngle, CameraTweenType.ExitBattle);
		pov.m_VerticalAxis.m_MinValue = BigWorldRotateAngle.x;
		pov.m_VerticalAxis.m_MaxValue = BigWorldRotateAngle.y;
	}

	public void OnChangeMountStatus(EFsmStateType stateType)
	{
		if (stateType != EFsmStateType.Idle && stateType != EFsmStateType.FlyIdle && stateType != EFsmStateType.IdleWater && stateType != EFsmStateType.GlideIdle && stateType != EFsmStateType.HookFlyIdle)
		{
			CameraManager.isNeedShowFace = false;
			fixFollow.ZoomOutWithTarget();
		}
		else if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			CameraManager.isNeedShowFace = true;
		}
	}

	public override void OnSetFixFollowCameraOffset(EntityHandle entity)
	{
		fixFollow.RefreshEntityHipOffset(entity);
		DefaultOffset = fixFollow.GetNormalCamOffsetConfig();
		fixFollow.PlayOffset();
	}

	private void OnCameraSet(MountControlConfig cameraConfig, EFsmStateType stateType)
	{
		if (cameraConfig == null || m_curStateType == stateType)
		{
			return;
		}
		MountStateCamera mountStateCamera = null;
		foreach (MountStateCamera mountStateCamera2 in cameraConfig.mountStateCameraList)
		{
			if (mountStateCamera2.stateType == stateType)
			{
				mountStateCamera = mountStateCamera2;
				break;
			}
		}
		if (mountStateCamera == null || mountStateCamera.disable)
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			float y = entity.data.transform.rotation.eulerAngles.y;
			float time = mountStateCamera.time;
			MyCurve myCurve = mountStateCamera.myCurve;
			SetCameraDamping(mountStateCamera.CameraDamping);
			if (!mountStateCamera.disableRotateX)
			{
				PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, mountStateCamera.RotateX + y, myCurve, mountStateCamera.time, unscaleTime: false);
			}
			if (!mountStateCamera.disableRotateY)
			{
				PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, mountStateCamera.RotateY, myCurve, time, unscaleTime: false);
			}
			PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, mountStateCamera.Dis, myCurve, time, unscaleTime: false);
			CameraSet(mountStateCamera);
			DefaultDis = mountStateCamera.Dis;
			DefaultDamping = mountStateCamera.CameraDamping;
			m_curStateType = stateType;
		}
	}

	private void CameraSet(MountStateCamera rideStateCamera)
	{
		SetCameraLimitDistance(rideStateCamera.m_MinDistance, rideStateCamera.m_MaxDistance);
		fixFollow.distanceMin = rideStateCamera.m_MinDistance;
		fixFollow.distanceMax = rideStateCamera.m_MaxDistance;
		fixFollow.faceMaxDistance = rideStateCamera.m_MinDistance;
		pov.m_VerticalAxis.m_MinValue = rideStateCamera.VerticalAxisMinValue;
		pov.m_VerticalAxis.m_MaxValue = rideStateCamera.VerticalAxisMaxValue;
		rideStateCameraConfig = rideStateCamera;
	}

	public void ApplyMountCameraConfig(MountStateCamera config)
	{
		CameraSet(config);
	}

	private void OnCameraReset(float rotateY, float rotateX, float dis)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		CinemachinePOV cinemachineComponent = tactics.cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		if (cinemachineComponent != null)
		{
			cinemachineComponent.m_VerticalAxis.Value = rotateY;
			cinemachineComponent.m_HorizontalAxis.Value = rotateX;
			tactics.transposer.m_CameraDistance = dis;
		}
	}

	public void MandatoryUpdateBehaviorComponent()
	{
		AddOrGetCameraComponent<CameraBehaviorComponent>(null).Update();
	}

	public override void SwitchPlayOffset(Vector3 offset)
	{
		PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, offset, MyCurve.liner, switchPlayOffsetTime, unscaleTime: false);
	}

	public static void SetSwitchPlayOffsetTime(EFsmStateType stateType = EFsmStateType.Idle, MountControlConfig cameraConfig = null, float time = 0.1f)
	{
		if (!(CameraManager.GetTactics(ECameraType.Rider) is RiderCameraTacticsManager riderCameraTacticsManager))
		{
			return;
		}
		riderCameraTacticsManager.switchPlayOffsetTime = time;
		if (cameraConfig == null)
		{
			return;
		}
		MountStateCamera mountStateCamera = null;
		foreach (MountStateCamera mountStateCamera2 in cameraConfig.mountStateCameraList)
		{
			if (mountStateCamera2.stateType == stateType)
			{
				mountStateCamera = mountStateCamera2;
				break;
			}
		}
		if (mountStateCamera != null && !mountStateCamera.disable)
		{
			float cameraDistance = riderCameraTacticsManager.transposer.m_CameraDistance;
			riderCameraTacticsManager.CameraSet(mountStateCamera);
			riderCameraTacticsManager.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, Mathf.Clamp(cameraDistance, mountStateCamera.m_MinDistance, mountStateCamera.m_MaxDistance), mountStateCamera.myCurve, time, unscaleTime: false);
		}
	}

	public static void CameraSet(MountControlConfig cameraConfig, EFsmStateType stateType)
	{
		(CameraManager.GetTactics(ECameraType.Rider) as RiderCameraTacticsManager)?.OnCameraSet(cameraConfig, stateType);
	}

	public static void ChangeMountStatus(EFsmStateType stateType)
	{
		(CameraManager.GetTactics(ECameraType.Rider) as RiderCameraTacticsManager)?.OnChangeMountStatus(stateType);
	}

	public static void SetFixFollowCameraOffset(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null && entity2.data.isMainControl)
		{
			(CameraManager.GetTactics(ECameraType.Rider) as RiderCameraTacticsManager)?.OnSetFixFollowCameraOffset(entity);
		}
	}

	public static void EnterRideCamera()
	{
		RiderCameraTacticsManager riderCameraTacticsManager = CameraManager.CreateRiderTactics();
		NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
		(newBigWorldCameraTacticsManager.fixFollow as CameraFixedFollow).ZoomOutWithTarget();
		CameraManager.CopyCameraParam(ECameraType.NewWorld, ECameraType.Rider, onlyPov: false);
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics != null)
		{
			riderCameraTacticsManager.postion = tactics.postion;
			riderCameraTacticsManager.rotation = tactics.rotation;
			riderCameraTacticsManager.SetCameraPOVHorizontal(tactics.rotation.eulerAngles.y);
		}
		riderCameraTacticsManager.switchPlayOffsetTime = 0.1f;
		riderCameraTacticsManager.SetCameraFov(newBigWorldCameraTacticsManager.GetCameraFov());
		riderCameraTacticsManager.m_lastControllingEntityId = -1;
		riderCameraTacticsManager.SetEnabled(isEnable: true);
		riderCameraTacticsManager.m_FollowNodeSmoothTime = 0.2f;
		riderCameraTacticsManager.m_LookNodeSmoothTime = 0.2f;
		riderCameraTacticsManager.LoadSpeedAndDampingSettings();
	}

	public static void RideCameraReset(bool force)
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.Rider);
		if (tactics != null)
		{
			if (force)
			{
				tactics.CompleteAllBehavior();
			}
			CameraManager.CopyCameraParam(ECameraType.Rider, ECameraType.NewWorld, onlyPov: true, copyDefaultParam: false);
			tactics.SetEnabled(isEnable: false);
			(tactics as RiderCameraTacticsManager).m_curStateType = EFsmStateType.Defeat;
		}
		if (!BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			CameraManager.isNeedShowFace = true;
		}
	}

	protected override void OnLimitDistance()
	{
		base.OnLimitDistance();
	}

	public override void OnReset()
	{
		base.OnReset();
		rideStateCameraConfig = null;
	}
}
