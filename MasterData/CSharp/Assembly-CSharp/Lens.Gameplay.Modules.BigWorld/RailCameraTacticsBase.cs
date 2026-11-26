using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using Gameplay.Tools.RailEditor;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Tools;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RailCameraTacticsBase : NewCameraTacticsBase
{
	public class EnterRailCameraArgs : IClass
	{
		public RailCameraConfig config;

		public EntityHandle target;

		public Transform targetTransform;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			config = null;
			target = null;
			targetTransform = null;
		}
	}

	public CameraTweenType inTweenType;

	public CameraTweenType outTweenType;

	public CameraDoTweenParameters crossFadeParam;

	public ERailCameraType railType;

	private RailCameraParamTransition baseTransition;

	public int lookAtTarget = -1;

	public bool m_isInBattle;

	public List<Transform> m_lockTargetNodeList = new List<Transform>(8);

	public Transform m_lockTargetNode;

	public int lookAtInitIndex;

	public List<int> selectEntityId = new List<int>(10);

	public List<int> m_battleEntityIds;

	public bool isLookAt => lookAtTarget != -1;

	public List<int> m_selectableList
	{
		get
		{
			if (m_isInBattle)
			{
				return m_battleEntityIds;
			}
			List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
			List<int> list = new List<int>();
			foreach (EntityHandle item in allMonsters)
			{
				list.Add(item.entity.data.entityId);
			}
			return list;
		}
	}

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		DefaultCameraPriorityType = ECameraPriorityType.MainCamera;
		baseTransition = new RailCameraParamTransition();
		baseTransition.curves = MyCurve.easeInOutSine;
		baseTransition.over = true;
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
	}

	public static void EnterCamera(ERailCameraType camType, EnterRailCameraArgs args = null)
	{
		RailCameraTacticsBase railTactics = GetRailTactics(camType);
		if (args == null)
		{
			railTactics?.EnterCamera();
		}
		else
		{
			railTactics?.EnterCamera(args);
		}
	}

	public static void ChangeCamera(ERailCameraType camType, EnterRailCameraArgs args = null)
	{
		RailCameraTacticsBase railTactics = GetRailTactics(camType);
		if (args == null)
		{
			railTactics?.EnterCamera();
		}
		else
		{
			railTactics?.ChangeCamera(args);
		}
	}

	public static void EndCameraWithoutType()
	{
		(CameraManager.GetTactics() as RailCameraTacticsBase)?.EndCamera();
	}

	public static void EndCamera(ERailCameraType camType)
	{
		GetRailTactics(camType, ignoreGet: true)?.EndCamera();
	}

	public static RailCameraTacticsBase GetRailTactics(ERailCameraType camType, bool ignoreGet = false)
	{
		RailCameraTacticsBase railCameraTacticsBase = null;
		switch (camType)
		{
		case ERailCameraType.Normal:
			railCameraTacticsBase = CameraManager.GetTactics(ECameraType.FlightChaseNormal) as FlightChaseCameraTacticsManager;
			if (!((railCameraTacticsBase == null) & ignoreGet))
			{
				railCameraTacticsBase = CameraManager.CreateTactics<FlightChaseCameraTacticsManager>(ECameraType.FlightChaseNormal);
				railCameraTacticsBase.railType = ERailCameraType.Normal;
			}
			break;
		case ERailCameraType.LookAt:
			railCameraTacticsBase = CameraManager.GetTactics(ECameraType.FlightChaseLookAt) as FlightChaseLookAtCameraTacticsManager;
			if (!((railCameraTacticsBase == null) & ignoreGet))
			{
				railCameraTacticsBase = CameraManager.CreateTactics<FlightChaseLookAtCameraTacticsManager>(ECameraType.FlightChaseLookAt);
				railCameraTacticsBase.railType = ERailCameraType.LookAt;
			}
			break;
		case ERailCameraType.Track:
			railCameraTacticsBase = CameraManager.GetTactics(ECameraType.FlightChaseTrack) as FlightChaseTrackTacticsManager;
			if (!((railCameraTacticsBase == null) & ignoreGet))
			{
				railCameraTacticsBase = CameraManager.CreateTactics<FlightChaseTrackTacticsManager>(ECameraType.FlightChaseTrack);
				railCameraTacticsBase.railType = ERailCameraType.Track;
			}
			break;
		case ERailCameraType.MountParkour:
			railCameraTacticsBase = CameraManager.GetTactics(ECameraType.MountParkour) as MountParkourCameraTacticsManager;
			if (!((railCameraTacticsBase == null) & ignoreGet))
			{
				railCameraTacticsBase = CameraManager.CreateTactics<MountParkourCameraTacticsManager>(ECameraType.MountParkour);
				railCameraTacticsBase.railType = ERailCameraType.MountParkour;
			}
			break;
		case ERailCameraType.TeleportGate:
			railCameraTacticsBase = CameraManager.GetTactics(ECameraType.TeleportGate) as TeleportGateCameraTacticsManager;
			if (!((railCameraTacticsBase == null) & ignoreGet))
			{
				railCameraTacticsBase = CameraManager.CreateTactics<TeleportGateCameraTacticsManager>(ECameraType.TeleportGate);
				railCameraTacticsBase.railType = ERailCameraType.TeleportGate;
			}
			break;
		}
		return railCameraTacticsBase;
	}

	protected virtual void EnterCamera()
	{
		if (crossFadeParam == null)
		{
			crossFadeParam = cinemachineCameraPrefab.GetComponent<CameraDoTweenParameters>();
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		int num = -1;
		if (tactics is RailCameraTacticsBase railCameraTacticsBase)
		{
			num = railCameraTacticsBase.lookAtTarget;
			railCameraTacticsBase.SetEnabled(isEnable: false);
		}
		lookAtTarget = num;
		SetEnabled(isEnable: true);
	}

	protected virtual void EnterCamera(EnterRailCameraArgs args)
	{
		if (args.config.cameraType != ERailCameraType.None)
		{
			RailCameraBase camConfig = args.config.camConfig;
			inTweenType = camConfig.inTweenType;
			outTweenType = camConfig.outTweenType;
			if (camConfig.configObject != null)
			{
				crossFadeParam = camConfig.configObject.GetComponent<CameraDoTweenParameters>();
			}
			SetConfig(camConfig);
			EnterCamera();
		}
	}

	protected virtual void ChangeCamera(EnterRailCameraArgs args)
	{
		if (args.config.cameraType != ERailCameraType.None)
		{
			if (CameraManager.GetTactics() is RailCameraTacticsBase railCameraTacticsBase && args.config.cameraType == railCameraTacticsBase.railType)
			{
				ChangeConfig(args.config.camConfig);
			}
			else
			{
				EnterCamera(args);
			}
		}
	}

	protected virtual void EndCamera()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		Transform transform = cineMachineCamera.transform;
		tactics.cineMachineCamera.ForceCameraPosition(transform.position, transform.rotation);
		SetEnabled(isEnable: false);
	}

	public override void SetEnabled(bool isEnable)
	{
		CameraTweenType key = (isEnable ? inTweenType : outTweenType);
		if (crossFadeParam != null && crossFadeParam.curveDic.TryGetValue(key, out var value))
		{
			blendDefinitionCustom = new BlendDefinitionCustom
			{
				IsValid = true,
				m_Style = CinemachineBlendDefinition.Style.Custom,
				m_Time = value.Duration,
				m_CustomCurve = value.Curve
			};
			blendHintDefinitionCustom = new BlendHintDefinitionCustom
			{
				IsValid = true,
				blendType = (isEnable ? CinemachineVirtualCameraBase.BlendHint.CylindricalPosition : CinemachineVirtualCameraBase.BlendHint.ScreenSpaceAimWhenTargetsDiffer),
				inheritPosition = true
			};
		}
		if (!isEnable)
		{
			lookAtTarget = -1;
		}
		base.SetEnabled(isEnable);
	}

	public virtual void SetConfig(RailCameraBase camConfig)
	{
	}

	public virtual void ChangeConfig(RailCameraBase camConfig)
	{
		baseTransition.over = false;
		baseTransition.maxTime = camConfig.time;
		baseTransition.remainTime = 0f;
		if (camConfig.configObject != null)
		{
			CinemachineVirtualCamera component = camConfig.configObject.GetComponent<CinemachineVirtualCamera>();
			CinemachineFramingTransposer cinemachineComponent = component.GetCinemachineComponent<CinemachineFramingTransposer>();
			baseTransition.oCameraDistance = transposer?.m_CameraDistance ?? 0f;
			baseTransition.oFov = cineMachineCamera.m_Lens.FieldOfView;
			baseTransition.tCameraDistance = cinemachineComponent?.m_CameraDistance ?? 0f;
			baseTransition.tFov = component.m_Lens.FieldOfView;
		}
		else
		{
			baseTransition.oCameraDistance = transposer?.m_CameraDistance ?? 0f;
			baseTransition.oFov = cineMachineCamera.m_Lens.FieldOfView;
			baseTransition.tCameraDistance = camConfig.cameraDistance;
			baseTransition.tFov = camConfig.fov;
		}
	}

	public override void Update()
	{
		base.Update();
		ChangeParamUpdate();
		if (isLookAt)
		{
			EntityHandle entity = EntityManager.GetEntity(lookAtTarget);
			Vector3 forward = CameraManager.mainCamera.transform.forward;
			if (!LockUtility.CheckTargetIsInLookAtRange(dir: new Vector2(forward.x, forward.z), watcher: EntityManager.ControllingEntity, target: entity, range: BattleConfigManager.Data.lookAtCameraCircularRadius, alertRange: BattleConfigManager.Data.lookAtCameraSectorRadius, angle: BattleConfigManager.Data.lookAtCameraSectorAngel, isInBattle: m_isInBattle))
			{
				LookAtNotice(isNotice: false);
			}
		}
	}

	public virtual void ChangeParamUpdate()
	{
		if (!baseTransition.over)
		{
			baseTransition.remainTime += TimeManager.globalDeltaTime;
			if (baseTransition.remainTime >= baseTransition.maxTime)
			{
				SetCameraFov(baseTransition.tFov);
				SetCameraDis(baseTransition.tCameraDistance);
				baseTransition.callback?.Invoke(obj: true);
				baseTransition.callback = null;
				baseTransition.over = true;
			}
			else
			{
				float num = baseTransition.remainTime / baseTransition.maxTime;
				MyFloat myFloat = baseTransition.curves.Evaluate(num);
				MyFloat myFloat2 = baseTransition.oFov + (baseTransition.tFov - baseTransition.oFov) * myFloat;
				SetCameraFov(myFloat2);
				MyFloat myFloat3 = baseTransition.oCameraDistance + (baseTransition.tCameraDistance - baseTransition.oCameraDistance) * myFloat;
				SetCameraDis(myFloat3);
			}
		}
	}

	public override void OnEnterBattle()
	{
		base.OnEnterBattle();
		m_isInBattle = true;
	}

	public override void OnExitBattle()
	{
		base.OnExitBattle();
		m_isInBattle = false;
	}

	public void SetSkillTargetLock()
	{
		if (cameraState == ECameraState.Background)
		{
			return;
		}
		if (!isLookAt)
		{
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				EntityHandle entityHandle = LockUtility.GetLookAtTarget(EntityManager.ControllingEntity, m_isInBattle);
				AliveEntity aliveEntity2 = entityHandle?.GetEntity<AliveEntity>();
				if (aliveEntity2 != null)
				{
					aliveEntity.GetPlayer().GetEntity<AliveEntity>().data.lookAtLockTarget = entityHandle;
					LockEntityChange(aliveEntity2.data.entityId);
				}
			}
		}
		else
		{
			LookAtNotice(isNotice: false);
		}
	}

	public void LockEntityChange(int entityID, bool right = true)
	{
		LookAtNotice(isNotice: false);
		EntityHandle entity = EntityManager.GetEntity(entityID);
		lookAtTarget = entityID;
		if (entity.entity is ItemEntity)
		{
			SetItemLockTargetNode(entity);
		}
		else if (entity.entity is MonsterEntity)
		{
			SetMonsterLockTargetNode(right, entity);
		}
		if (m_lockTargetNode != null)
		{
			LookAtNotice(isNotice: true);
		}
	}

	private void SetItemLockTargetNode(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		AliveEntity aliveEntity = entity?.data.owner.GetEntity<AliveEntity>();
		if (aliveEntity == null || entity.data.aliveState != EEntityAliveState.Alive || aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		TDUnit unitConfig = aliveEntity.data.unitConfig;
		if (!(unitConfig == null) && unitConfig.looaAtCamera.Count != 0)
		{
			m_lockTargetNodeList.Clear();
			m_lockTargetNode = entity.model.GetTransform("HitPoint");
			if (m_lockTargetNode == null)
			{
				m_lockTargetNode = entity.model.transform;
			}
			if (m_lockTargetNode == null)
			{
				MJLog.LogError("{0}的item 找不到默认HitPoint，请找相关策划【达达】处理", handle.GetData<AliveData>().configId);
			}
		}
	}

	private void SetMonsterLockTargetNode(bool right, EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null || entity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		TDUnit unitConfig = entity.data.unitConfig;
		if (unitConfig == null || unitConfig.looaAtCamera.Count == 0 || entity.data.controlProperty.isStealth)
		{
			return;
		}
		m_lockTargetNodeList.Clear();
		if (unitConfig.GetBeHitPoint() != null && unitConfig.GetBeHitPoint().Count > 0)
		{
			lookAtInitIndex = ((!right) ? (unitConfig.GetBeHitPoint().Count - 1) : 0);
			for (int i = 0; i < unitConfig.GetBeHitPoint().Count; i++)
			{
				string name = unitConfig.GetBeHitPoint().get_Item(i);
				Transform transform = entity.model.GetTransform(name);
				if (transform != null)
				{
					m_lockTargetNodeList.Add(transform);
				}
			}
			m_lockTargetNode = m_lockTargetNodeList.get_Item(lookAtInitIndex);
		}
		else
		{
			m_lockTargetNode = entity.model.GetTransform("HitPoint");
		}
		if (m_lockTargetNode == null)
		{
			MJLog.LogError("单位模型 {0} 找不到默认HitPoint，请找相关策划【阿卞】处理", unitConfig.id);
		}
	}

	public void LookAtNotice(bool isNotice)
	{
		if (isNotice)
		{
			Entity entity = EntityManager.GetEntity(lookAtTarget)?.entity;
			if (entity != null)
			{
				if (entity is MonsterEntity monsterEntity)
				{
					PlayerEntity entity2 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
					CameraLookAtNoticeArgs cameraLookAtNoticeArgs = ClassManager.Get<CameraLookAtNoticeArgs>();
					cameraLookAtNoticeArgs.entityId = lookAtTarget;
					cameraLookAtNoticeArgs.monsterType = (int)monsterEntity.data.monsterType;
					cameraLookAtNoticeArgs.isLookAt = true;
					cameraLookAtNoticeArgs.lockBoneName = m_lockTargetNode.name;
					entity2?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs);
				}
				if (entity is ItemEntity)
				{
					PlayerEntity entity3 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
					CameraLookAtNoticeArgs cameraLookAtNoticeArgs2 = ClassManager.Get<CameraLookAtNoticeArgs>();
					cameraLookAtNoticeArgs2.entityId = lookAtTarget;
					cameraLookAtNoticeArgs2.monsterType = 3;
					cameraLookAtNoticeArgs2.isLookAt = true;
					cameraLookAtNoticeArgs2.lockBoneName = m_lockTargetNode.name;
					entity3?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs2);
				}
			}
		}
		else if (CameraManager.GetTacticsType() != ECameraType.LookAtBossBigCourage)
		{
			PlayerEntity entity4 = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			CameraLookAtNoticeArgs cameraLookAtNoticeArgs3 = ClassManager.Get<CameraLookAtNoticeArgs>();
			cameraLookAtNoticeArgs3.isLookAt = false;
			entity4?.DispatchUIEvent(EUIEventType.CameraLookAtNotice, cameraLookAtNoticeArgs3);
			lookAtTarget = -1;
		}
	}

	protected virtual void On_PinchHandle(Gesture gesture)
	{
	}
}
