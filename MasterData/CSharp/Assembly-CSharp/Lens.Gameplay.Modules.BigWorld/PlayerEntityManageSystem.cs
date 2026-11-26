using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerEntityManageSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_playerEntity;

	private Vector3 m_listenerPos;

	private GameObject m_controllingGameObject;

	private bool m_soundCheckTransform;

	private ColliderProbe m_colliderProbe;

	public override string className { get; set; } = "PlayerEntityManageSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_listenerPos = Vector3.zero;
		m_playerEntity = entity;
		m_controllingGameObject = ShellManager.Get(null);
		if (m_playerEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			AudioManager.ResetDefaultListenerTransformation();
			m_colliderProbe = m_controllingGameObject.AddComponent<ColliderProbe>();
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("PlayerEntityManageSystem::OnUpdate"))
		{
			Entity entity = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity?.entity;
			if (entity == null || entity.state == null)
			{
				return;
			}
			if (entity.state.GetCurrentStateType() == EFsmStateType.Skill && entity.data.lockTarget != null)
			{
				m_playerEntity.GetEntity<PlayerEntity>().data.SetLockTargetResetTime(BattleConfigManager.GetBattleConfigData().lockTargetResetTime);
			}
			else if (m_playerEntity.GetEntity<PlayerEntity>().data.lockTargetResetTime > 0)
			{
				m_playerEntity.GetEntity<PlayerEntity>().data.SetLockTargetResetTime(m_playerEntity.GetEntity<PlayerEntity>().data.lockTargetResetTime - TimeManager.localDeltaTime);
				if (m_playerEntity.GetEntity<PlayerEntity>().data.lockTargetResetTime <= 0)
				{
					m_playerEntity.GetEntity<PlayerEntity>().data.SetLockPosition(MyVector3.zero);
					m_playerEntity.GetEntity<PlayerEntity>().data.SetLockTarget(null);
				}
			}
			ListenerPosUpdate(entity.BindHandle);
			UpdateControllingGameObject(entity.BindHandle);
		}
	}

	private void UpdateControllingGameObject(EntityHandle entity)
	{
		m_controllingGameObject.transform.position = entity.entity.transform.position;
		m_controllingGameObject.transform.rotation = entity.entity.transform.rotation;
	}

	private void ListenerPosUpdate(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2.data.isMainControl && !m_playerEntity.GetEntity<PlayerEntity>().data.setDefaultListenerTransformation)
		{
			Transform transform = CameraManager.mainCamera.transform;
			Vector3 position = transform.position;
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			Transform transform2 = tactics?.cineMachineCamera.Follow;
			Vector3 vector;
			if (transform2 == null)
			{
				Transform rawTransform = entity.entity.transform.GetRawTransform();
				TDUnit unitConfig = entity2.data.unitConfig;
				vector = rawTransform.position + rawTransform.up * unitConfig.fallowCamShift;
			}
			else
			{
				vector = transform2.position + tactics.GetCameraTrackedObjectOffset();
			}
			Vector3 vector2 = position - vector;
			float num = 1f / 3f;
			Vector3 vector3 = vector + vector2 * num;
			if (!m_listenerPos.Equals(Vector3.zero))
			{
				m_listenerPos = vector3;
			}
			else
			{
				m_listenerPos = Vector3.Lerp(m_listenerPos, vector3, AudioManager.ListenerPosInterpolation() * TimeManager.globalDeltaTime);
			}
			AudioManager.SetDefaultListenerTransformation(m_listenerPos, transform.up, transform.forward);
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		SoundRemoveCheckTransform();
		if ((bool)m_colliderProbe)
		{
			Object.DestroyImmediate(m_colliderProbe);
		}
		ShellManager.Free(m_controllingGameObject);
		m_playerEntity = null;
		m_controllingGameObject = null;
		m_colliderProbe = null;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		return m_playerEntity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.CreateHero:
		{
			GenericIntTransmitArgs genericIntTransmitArgs2 = (GenericIntTransmitArgs)(object)args;
			if (EntityManager.GetEntity(genericIntTransmitArgs2.value)?.entity is AliveEntity aliveEntity)
			{
				aliveEntity.data.SetPlayerId(m_playerEntity.GetEntity<PlayerEntity>().data.entityId);
				m_playerEntity.GetEntity<PlayerEntity>().data.AddChildEntity(EntityManager.GetEntity(genericIntTransmitArgs2.value));
				if (m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity != null && m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.IsValid() && !m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity.IsWaitDelete() && m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity.entity != aliveEntity)
				{
					aliveEntity.SetPosition(Vector3.zero);
				}
			}
			break;
		}
		case ETransmitType.CreateMount:
		{
			EntityHandle mount = EntityManager.GetMount(((GenericIntTransmitArgs)(object)args).value);
			if (mount != null)
			{
				mount.GetEntity<MountEntity>().data.SetPlayerId(m_playerEntity.entity.data.entityId);
				m_playerEntity.GetEntity<PlayerEntity>().data.SetMountEntity(mount);
			}
			break;
		}
		case ETransmitType.FightExit:
		{
			m_playerEntity.GetEntity<PlayerEntity>().data.SetLockTarget(null);
			m_playerEntity.GetEntity<PlayerEntity>().data.SetLockPosition(MyVector3.zero);
			List<EntityHandle> childEntities = m_playerEntity.GetEntity<PlayerEntity>().data.childEntities;
			for (int i = 0; i < childEntities.Count; i++)
			{
				childEntities.get_Item(i)?.GetEntity<AliveEntity>().data.SetLockTarget(null);
				childEntities.get_Item(i)?.GetEntity<AliveEntity>().data.SetLockPosition(MyVector3.zero);
			}
			break;
		}
		case ETransmitType.RemoveHero:
		{
			EntityHandle hero = EntityManager.GetHero(((GenericIntTransmitArgs)(object)args).value);
			if (hero != null)
			{
				hero.entity.data.SetPlayerId(0);
				m_playerEntity.GetEntity<PlayerEntity>().data.RemoveChildEntity(hero);
			}
			break;
		}
		case ETransmitType.RemoveControllable:
		{
			GenericIntTransmitArgs genericIntTransmitArgs3 = (GenericIntTransmitArgs)(object)args;
			if (EntityManager.GetEntity(genericIntTransmitArgs3.value)?.entity is AliveEntity aliveEntity2)
			{
				aliveEntity2.data.SetPlayerId(0);
				m_playerEntity.GetEntity<PlayerEntity>().data.RemoveChildEntity(EntityManager.GetEntity(genericIntTransmitArgs3.value));
			}
			break;
		}
		case ETransmitType.CreateControllable:
		{
			GenericIntTransmitArgs genericIntTransmitArgs = (GenericIntTransmitArgs)(object)args;
			(EntityManager.GetEntity(genericIntTransmitArgs.value)?.entity as AliveEntity).data.SetPlayerId(m_playerEntity.GetEntity<PlayerEntity>().data.entityId);
			m_playerEntity.GetEntity<PlayerEntity>().data.AddChildEntity(EntityManager.GetEntity(genericIntTransmitArgs.value));
			break;
		}
		case ETransmitType.ReSetDefaultListenerTransformation:
			ResetDefaultListenerTransformation(reset: true);
			break;
		case ETransmitType.SetDefaultListenerTransformation:
			ResetDefaultListenerTransformation(reset: false);
			break;
		case ETransmitType.SetControlEntity:
		{
			EntityHandle controllingEntity = m_playerEntity.GetEntity<PlayerEntity>().data.controllingEntity;
			UpdateControllingGameObject(controllingEntity);
			SoundAddCheckTransform();
			break;
		}
		case ETransmitType.SubstituteFightStart:
			if ((bool)m_colliderProbe)
			{
				m_colliderProbe.SetColliderProbe(ray: false);
			}
			break;
		}
	}

	private void ResetDefaultListenerTransformation(bool reset)
	{
		if (m_playerEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			if (reset)
			{
				AudioManager.ResetDefaultListenerTransformation();
			}
			m_playerEntity.GetEntity<PlayerEntity>().data.setDefaultListenerTransformation = reset;
		}
	}

	private void SoundAddCheckTransform()
	{
		if (!m_soundCheckTransform)
		{
			WorldSceneSoundManager.AddCheckTransform(m_controllingGameObject.transform);
			m_soundCheckTransform = true;
		}
	}

	private void SoundRemoveCheckTransform()
	{
		if (m_soundCheckTransform)
		{
			WorldSceneSoundManager.RemoveCheckTransform(m_controllingGameObject.transform);
			m_soundCheckTransform = false;
		}
	}
}
