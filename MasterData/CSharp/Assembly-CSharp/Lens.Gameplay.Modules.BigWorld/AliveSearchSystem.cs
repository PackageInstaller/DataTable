using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveSearchSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_entity;

	private AliveData m_aliveData;

	private List<Entity> m_cacheEntities = new List<Entity>(1);

	public override string className { get; set; } = "AliveSearchSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_aliveData = m_entity.GetEntity<AliveEntity>().data;
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity != null && m_entity.GetEntity<AliveEntity>().isAlive)
		{
			UpdateHeroWitchTimeLeftTime();
		}
	}

	public override void OnLateUpdate()
	{
	}

	private void UpdateHeroWitchTimeLeftTime()
	{
		if (m_aliveData.entityType != EEntityType.Hero)
		{
			return;
		}
		if (m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Skill)
		{
			m_aliveData.SetLockTargetResetTime(BattleConfigManager.GetBattleConfigData().lockTargetResetTime);
		}
		else if (m_aliveData.lockTargetResetTime > 0)
		{
			m_aliveData.SetLockTargetResetTime(m_aliveData.lockTargetResetTime - TimeManager.localDeltaTime);
			if (m_aliveData.lockTargetResetTime <= 0)
			{
				m_aliveData.SetLockPosition(MyVector3.zero);
				m_aliveData.SetLockTarget(null);
			}
		}
		if (m_aliveData is HeroData { witchTimeLeftTime: >0f } heroData)
		{
			heroData.SetWitchTimeLeftTime(heroData.witchTimeLeftTime - TimeManager.fixedDeltaTime);
		}
	}

	public override void OnReset()
	{
		m_entity = null;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		if (m_entity != null && m_entity.GetEntity<AliveEntity>().isAlive)
		{
			AliveData aliveData = m_aliveData;
			if (aliveData != null && aliveData.entityType == EEntityType.Hero)
			{
				if (m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Skill)
				{
					return true;
				}
				if (m_aliveData.lockTargetResetTime > 0)
				{
					return true;
				}
				if (m_aliveData is HeroData heroData)
				{
					return heroData.witchTimeLeftTime > 0f;
				}
				return false;
			}
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.RequestIndicatorSearch:
		{
			SkillTransmitArgs skillTransmitArgs = (SkillTransmitArgs)args;
			if (skillTransmitArgs.lockType != ELockType.Sector && skillTransmitArgs.lockType != ELockType.Rect && skillTransmitArgs.lockType == ELockType.CircularArea)
			{
				MyVector3 lockPosition = new MyVector3(skillTransmitArgs.center.x, skillTransmitArgs.center.y, skillTransmitArgs.center.z);
				m_entity.GetEntity<AliveEntity>().data.SetLockPosition(lockPosition);
			}
			break;
		}
		case ETransmitType.SearchTarget:
		{
			RequestSearchArgs requestSearchArgs = (RequestSearchArgs)args;
			if (m_entity.entity is AliveEntity aliveEntity && aliveEntity.data.aliveState != EEntityAliveState.Alive)
			{
				m_entity.GetEntity<AliveEntity>().data.SetLockTarget(null);
			}
			MyFloat direction2 = requestSearchArgs.direction;
			if (direction2 > 180)
			{
				direction2 -= (MyFloat)360;
			}
			MyVector2 dir = (MyQuaternion.Euler(new MyVector3(0, direction2, 0)) * MyVector3.forward).ToVector2XZ();
			bool isAlertLockTarget = false;
			EntityHandle entityHandle = null;
			if (!requestSearchArgs.onlyCacheTargetPosition)
			{
				foreach (ELockConditionType item in requestSearchArgs.lockConditionType)
				{
					switch (item)
					{
					case ELockConditionType.Default:
						requestSearchArgs.targetSelectionManualPreference = LockUtility.TargetSelectionManualPreference;
						entityHandle = LockUtility.GetTargetInAttackRange(m_entity.GetEntity<AliveEntity>().data, requestSearchArgs, dir);
						break;
					case ELockConditionType.HasElement:
						entityHandle = LockUtility.GetHasElementTarget(m_entity.GetEntity<AliveEntity>().data, requestSearchArgs.targetType, requestSearchArgs.elementIDs, requestSearchArgs);
						break;
					case ELockConditionType.EntityInRange:
						entityHandle = LockUtility.GetInRangeTarget(m_entity.GetEntity<AliveEntity>().data, requestSearchArgs.targetType, requestSearchArgs.lockSelectTargetType, requestSearchArgs.range, requestSearchArgs.offset, requestSearchArgs);
						break;
					}
				}
			}
			else
			{
				entityHandle = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			}
			if (LockUtility.IsExcludedSearchTarget(entityHandle, requestSearchArgs))
			{
				entityHandle = null;
			}
			if (entityHandle != null && entityHandle.GetData<AliveData>().controlProperty.isStealth)
			{
				entityHandle = null;
			}
			if (entityHandle != null)
			{
				m_entity.GetEntity<AliveEntity>().data.SetLockPosition(entityHandle.GetEntity<AliveEntity>().data.transform.position);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().data.SetLockPosition(m_entity.GetEntity<AliveEntity>().data.transform.position);
			}
			if (requestSearchArgs.cacheTargetPosition)
			{
				AliveData data2 = m_entity.GetEntity<AliveEntity>().data;
				if (data2 != null)
				{
					SkillProperty.Skill skill = data2.skillProperty.GetSkill(requestSearchArgs.skillId);
					skill.hasLockTarget = true;
					if (requestSearchArgs.targetType == ETargetType.Self)
					{
						skill.lockTargetPosition = m_entity.GetEntity<AliveEntity>().data.transform.position;
						skill.lockTargetForward = m_entity.GetEntity<AliveEntity>().data.transform.forward;
						break;
					}
					EntityHandle player = EntityManager.GetPlayer(m_entity.GetEntity<AliveEntity>().data.playerId);
					if (player?.GetEntity<AliveEntity>().data.lookAtLockTarget != null && !LockUtility.IsExcludedSearchTarget(player.GetEntity<AliveEntity>().data.lookAtLockTarget, requestSearchArgs))
					{
						entityHandle = player.GetEntity<AliveEntity>().data.lookAtLockTarget;
						skill.lockTargetPosition = CameraManager.GetLookAtNode().transform.position;
						skill.lockTargetForward = m_entity.GetEntity<AliveEntity>().data.transform.forward;
						m_entity.GetEntity<AliveEntity>().data.SetIsAlertLockTarget(isAlertLockTarget);
						m_entity.GetEntity<AliveEntity>().data.SetLockTarget(entityHandle);
						break;
					}
					if (entityHandle != null)
					{
						Collider collider2 = (entityHandle.GetEntity<AliveEntity>().model as ICollider).GetCollider(null);
						if (collider2 != null && collider2.enabled)
						{
							skill.lockTargetPosition = collider2.bounds.center;
						}
						else
						{
							skill.lockTargetPosition = entityHandle.GetEntity<AliveEntity>().data.transform.position;
						}
						skill.lockTargetForward = m_entity.GetEntity<AliveEntity>().data.transform.forward;
					}
					else
					{
						skill.hasLockTarget = false;
					}
				}
			}
			if (entityHandle != null || requestSearchArgs.canNullResetTarget)
			{
				m_entity.GetEntity<AliveEntity>().data.SetIsAlertLockTarget(isAlertLockTarget);
				m_entity.GetEntity<AliveEntity>().data.SetLockTarget(entityHandle);
			}
			break;
		}
		case ETransmitType.SearchTarget2:
		{
			RequestSearch2Args requestSearch2Args = (RequestSearch2Args)args;
			GetSkillLockDirection2Args skillLockTargetArgs = requestSearch2Args.skillLockTargetArgs;
			MyFloat direction = requestSearch2Args.direction;
			if (direction > 180)
			{
				direction -= (MyFloat)360;
			}
			(MyQuaternion.Euler(new MyVector3(0, direction, 0)) * MyVector3.forward).ToVector2XZ();
			if (!requestSearch2Args.onlyCacheTargetPosition)
			{
				foreach (ELockConditionType item2 in requestSearch2Args.lockConditionType)
				{
					switch (item2)
					{
					case ELockConditionType.PreBreak:
						LockUtility.GetPreBreakTarget(m_entity.GetEntity<AliveEntity>().data, skillLockTargetArgs, requestSearch2Args.targetType);
						break;
					}
				}
			}
			else if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
			{
				skillLockTargetArgs.status = SkillLockStatus.LockTarget;
				skillLockTargetArgs.lockTarget = m_entity.GetEntity<AliveEntity>().data.lockTarget;
			}
			if (skillLockTargetArgs.status == SkillLockStatus.LockTarget)
			{
				skillLockTargetArgs.lockTargetPosition = skillLockTargetArgs.lockTarget.GetEntity<AliveEntity>().data.transform.position;
			}
			else
			{
				skillLockTargetArgs.lockTargetPosition = m_entity.GetEntity<AliveEntity>().data.transform.position;
			}
			if (!requestSearch2Args.cacheTargetPosition)
			{
				break;
			}
			AliveData data = m_entity.GetEntity<AliveEntity>().data;
			if (data == null)
			{
				break;
			}
			data.skillProperty.GetSkill(requestSearch2Args.skillId).hasLockTarget = true;
			if (skillLockTargetArgs.status == SkillLockStatus.LockTarget)
			{
				Collider collider = (skillLockTargetArgs.lockTarget.GetEntity<AliveEntity>().model as ICollider).GetCollider(null);
				if (collider != null && collider.enabled)
				{
					skillLockTargetArgs.lockTargetPosition = collider.bounds.center;
				}
				else
				{
					skillLockTargetArgs.lockTargetPosition = skillLockTargetArgs.lockTarget.GetEntity<AliveEntity>().data.transform.position;
				}
				skillLockTargetArgs.lockTargetForward = skillLockTargetArgs.lockTarget.GetEntity<AliveEntity>().data.transform.forward;
			}
			else
			{
				skillLockTargetArgs.lockTargetPosition = m_entity.GetEntity<AliveEntity>().data.transform.position;
				skillLockTargetArgs.lockTargetForward = m_entity.GetEntity<AliveEntity>().data.transform.forward;
			}
			break;
		}
		}
	}
}
