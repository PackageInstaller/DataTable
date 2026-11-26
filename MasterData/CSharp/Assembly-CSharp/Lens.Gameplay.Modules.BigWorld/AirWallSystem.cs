using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AirWallSystem : BaseManualUpdateSystem, ITransmit
{
	private bool startCheck;

	private float protectTime;

	private float leaveWallTime;

	private float configProtectTime;

	private float configLeaveWallTime;

	private float fieldRadius;

	private Vector3 createPos;

	private bool setParentToEntity;

	private bool disableEffect;

	private string attachNode;

	private string airWallResPath;

	private ELeaveWallType leaveWallType;

	private EntityHandle m_entity;

	private GameObject boradWallGo;

	private AssetOperation wallHandel;

	private bool isOneSide;

	private ELeaveWallType m_leaveWallType;

	private Collider m_airWallCollider;

	private Collider[] m_colliders = new Collider[4];

	private bool m_hasRuntimeActiveState;

	public override string className { get; set; } = "AirWallSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		startCheck = false;
		ReleaseWall();
		m_entity = null;
		attachNode = null;
		disableEffect = false;
		setParentToEntity = false;
		airWallResPath = "";
		m_hasRuntimeActiveState = false;
		base.OnReset();
	}

	private void ReleaseWall()
	{
		if (boradWallGo != null)
		{
			if (!setParentToEntity && attachNode != null)
			{
				AzurWorld.Instance.SetGameobjectDeattach(boradWallGo, attachNode);
			}
			boradWallGo.SetActive(value: false);
			Object.DestroyImmediate(boradWallGo);
			wallHandel.Dispose();
			wallHandel = default;
			boradWallGo = null;
			m_airWallCollider = null;
		}
		RefreshRuntimeActiveState();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (!(boradWallGo == null))
		{
			if (isOneSide)
			{
				UpdateOneSideFunction();
			}
			if (startCheck)
			{
				UpdateLeaveWallTime(deltaTime);
				UpdateCheckCanLeave();
			}
		}
	}

	public override bool CheckDirty()
	{
		return m_hasRuntimeActiveState;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
		RefreshRuntimeActiveState();
		IsNeedUpdate = CheckDirty();
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
		m_entity.entity.MarkManualSystemDirty<AirWallSystem>();
	}

	private void UpdateOneSideFunction()
	{
		if (m_airWallCollider == null || m_airWallCollider.enabled || m_leaveWallType != ELeaveWallType.Circle)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.GetEntity<AliveEntity>() != null)
		{
			Vector3 position = controllingEntity.GetEntity<AliveEntity>().transform.position;
			if (Vector2.Distance(new Vector2(position.x, position.z), new Vector2(createPos.x, createPos.z)) <= fieldRadius)
			{
				m_airWallCollider.enabled = true;
				RefreshRuntimeActiveState();
			}
		}
	}

	private void UpdateCheckCanLeave()
	{
		if (leaveWallTime == configLeaveWallTime)
		{
			ExternalManager.DispatchEvent(EExternalEventType.LeaveWallBattle);
			BattleManager.ForceOutBattle();
			leaveWallTime = 0f;
			protectTime = 0f;
			startCheck = false;
			RefreshRuntimeActiveState();
		}
	}

	private void UpdateLeaveWallTime(float deltaTime)
	{
		float num = leaveWallTime;
		if (CheckMainInCollision())
		{
			leaveWallTime += deltaTime;
			leaveWallTime = Mathf.Clamp(leaveWallTime, 0f, configLeaveWallTime);
			protectTime = 0f;
		}
		else if (protectTime < configProtectTime)
		{
			protectTime += deltaTime;
		}
		else
		{
			leaveWallTime -= deltaTime;
			leaveWallTime = Mathf.Clamp(leaveWallTime, 0f, leaveWallTime);
		}
		if (num != leaveWallTime)
		{
			CommonFloatEventArgs e = ClassManager.Get<CommonFloatEventArgs>();
			e.floatArg = leaveWallTime / configLeaveWallTime;
			ExternalManager.DispatchEvent(EExternalEventType.LeaveWallTime, e);
			ClassManager.Free(e);
		}
	}

	private bool CheckMainNearNormalCircleAirWall()
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (Vector3.Distance(entity.transform.position, createPos) > fieldRadius - entity.characterMovement.radius - 1f)
		{
			return true;
		}
		return false;
	}

	private bool CheckMainInCollision()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid() || controllingEntity.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (leaveWallType == ELeaveWallType.Circle && !CheckMainNearNormalCircleAirWall())
		{
			return false;
		}
		if (controllingEntity.GetEntity<AliveEntity>().transform.rigidbody != null)
		{
			PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			EFsmStateType currentFsmStateType = controllingEntity.GetEntity<AliveEntity>().state.currentFsmStateType;
			if (entity.data.playerOriginMoveAxis != Vector2.zero && (currentFsmStateType == EFsmStateType.Run || currentFsmStateType == EFsmStateType.FastRun || currentFsmStateType == EFsmStateType.Fly || currentFsmStateType == EFsmStateType.Swim || currentFsmStateType == EFsmStateType.SprintSwim || currentFsmStateType == EFsmStateType.RunWater || currentFsmStateType == EFsmStateType.GlideMove || currentFsmStateType == EFsmStateType.HookFly))
			{
				Vector3 offset = controllingEntity.GetEntity<AliveEntity>().data.transform.forward * 0.5f;
				return controllingEntity.GetEntity<AliveEntity>().characterMovement.OverlapCapsuleNonAlloc(offset, m_colliders, 1024) > 0;
			}
		}
		return false;
	}

	public override void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.CreateLeaveWall:
		{
			LeaveWallTransmitArgs leaveWallTransmitArgs = args as LeaveWallTransmitArgs;
			createPos = leaveWallTransmitArgs.centerPos;
			leaveWallType = leaveWallTransmitArgs.leaveWallType;
			fieldRadius = leaveWallTransmitArgs.radius;
			attachNode = leaveWallTransmitArgs.attachNode;
			setParentToEntity = leaveWallTransmitArgs.setParentToEntity;
			disableEffect = leaveWallTransmitArgs.disableEffect;
			airWallResPath = leaveWallTransmitArgs.airWallResPath;
			isOneSide = leaveWallTransmitArgs.isOneSide;
			if (boradWallGo == null)
			{
				CreateWall();
				RefreshRuntimeActiveState();
				MarkDirty();
			}
			else
			{
				MJLog.LogError("不可重复通知生成空气墙");
			}
			break;
		}
		case ETransmitType.ChangeModelActiveState:
			if (boradWallGo != null)
			{
				if (m_entity.entity is AliveEntity aliveEntity)
				{
					boradWallGo.SetActive(aliveEntity.data.active);
				}
				else
				{
					MJLog.LogError(StringTool.Format("{0} is not AliveEntity!", m_entity));
				}
			}
			break;
		case ETransmitType.StartCheckLeaveWall:
			startCheck = true;
			configLeaveWallTime = (float)BattleConfigManager.Data.wallLeaveTime * 0.001f;
			configProtectTime = (float)BattleConfigManager.Data.wallLeaveProtectTime * 0.001f;
			leaveWallTime = 0f;
			protectTime = 0f;
			RefreshRuntimeActiveState();
			MarkDirty();
			break;
		case ETransmitType.ReCheckPlayerInAirWall:
			ReCheckPlayerInAirWall();
			break;
		case ETransmitType.ReleaseAirWall:
			startCheck = false;
			IsNeedUpdate = false;
			ReleaseWall();
			break;
		}
	}

	private void ReCheckPlayerInAirWall()
	{
		PetEntity petEntity = (EntityManager.ControllingHeroEntity?.entity as HeroEntity)?.data.petEntity?.GetEntity<PetEntity>();
		if (petEntity != null && petEntity.IsValid() && Vector3.Distance(petEntity.data.transform.position, createPos) > fieldRadius)
		{
			petEntity.ResetPosToControl();
		}
	}

	private void CreateWall()
	{
		ExternalManager.LoadAssetSyncNew<GameObject>(string.IsNullOrEmpty(airWallResPath) ? "Effect/Common/pre_common_parclose_01.prefab" : airWallResPath, OnLoadEnd);
	}

	private void OnLoadEnd(Object o, AssetOperation h)
	{
		wallHandel = h;
		GameObject gameObject = Object.Instantiate(o as GameObject);
		if (setParentToEntity)
		{
			gameObject.transform.SetParent(m_entity.GetEntity<AliveEntity>().transform.GetRawTransform());
		}
		else
		{
			if (string.IsNullOrEmpty(attachNode))
			{
				attachNode = "[Node-BattleMonster]";
			}
			AzurWorld.Instance.SetGameObjectAttachToNode(gameObject, attachNode);
		}
		boradWallGo = gameObject;
		m_airWallCollider = boradWallGo.GetComponentInChildren<Collider>();
		if (isOneSide)
		{
			m_airWallCollider.enabled = false;
		}
		RefreshWall();
		RefreshRuntimeActiveState();
		MarkDirty();
	}

	private bool HasRuntimeActiveState()
	{
		if (boradWallGo != null)
		{
			if (!startCheck)
			{
				if (isOneSide && m_airWallCollider != null)
				{
					return !m_airWallCollider.enabled;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void RefreshRuntimeActiveState()
	{
		m_hasRuntimeActiveState = HasRuntimeActiveState();
	}

	private void RefreshWall()
	{
		boradWallGo.transform.position = createPos;
		if (leaveWallType == ELeaveWallType.Circle)
		{
			float num = fieldRadius * 2f * 0.0413f;
			boradWallGo.transform.position -= new Vector3(0f, 100f, 0f);
			boradWallGo.transform.localScale = new Vector3(num, 20f, num);
		}
		Transform transform = boradWallGo.transform;
		DisableRenderer(transform, "wenli");
		Collider componentInChildren = transform.GetComponentInChildren<Collider>();
		if (componentInChildren != null)
		{
			componentInChildren.gameObject.layer = 10;
		}
		if (m_entity.entity is AliveEntity aliveEntity)
		{
			boradWallGo.SetActive(aliveEntity.data.active);
		}
	}

	private void DisableRenderer(Transform parent, string rendererName)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.name == rendererName)
			{
				if (child.TryGetComponent<Renderer>(out var component))
				{
					component.enabled = !disableEffect;
				}
				break;
			}
			DisableRenderer(child, rendererName);
		}
	}
}
