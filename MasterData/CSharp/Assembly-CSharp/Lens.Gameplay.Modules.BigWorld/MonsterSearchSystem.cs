using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterSearchSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	public string className { get; set; } = "MonsterSearchSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	void IUpdate.OnLateUpdate()
	{
	}

	void IClass.OnReset()
	{
		m_entity = null;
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
				MonsterEntity monsterEntity = m_entity?.GetEntity<MonsterEntity>();
				MyVector3 lockPosition = new MyVector3(skillTransmitArgs.center.x, skillTransmitArgs.center.y, skillTransmitArgs.center.z);
				monsterEntity?.data.SetLockPosition(lockPosition);
			}
			break;
		}
		case ETransmitType.SearchTarget:
		{
			RequestSearchArgs requestSearchArgs = (RequestSearchArgs)args;
			AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
			if (aliveEntity?.data.lockTarget?.entity is AliveEntity aliveEntity2 && aliveEntity2.data.aliveState != EEntityAliveState.Alive)
			{
				aliveEntity.data.SetLockTarget(null);
			}
			MyFloat direction = requestSearchArgs.direction;
			if (direction > 180)
			{
				direction -= (MyFloat)360;
			}
			MyVector2 dir = (MyQuaternion.Euler(new MyVector3(0, direction, 0)) * MyVector3.forward).ToVector2XZ();
			bool isAlertLockTarget = false;
			EntityHandle entityHandle = null;
			if (!requestSearchArgs.onlyCacheTargetPosition)
			{
				foreach (ELockConditionType item in requestSearchArgs.lockConditionType)
				{
					switch (item)
					{
					case ELockConditionType.Default:
						entityHandle = LockUtility.GetTargetInAttackRange(aliveEntity?.data, requestSearchArgs, dir);
						break;
					case ELockConditionType.HasElement:
						entityHandle = LockUtility.GetHasElementTarget(aliveEntity?.data, requestSearchArgs.targetType, requestSearchArgs.elementIDs, requestSearchArgs);
						break;
					case ELockConditionType.EntityInRange:
						entityHandle = LockUtility.GetInRangeTarget(aliveEntity?.data, requestSearchArgs.targetType, requestSearchArgs.lockSelectTargetType, requestSearchArgs.range, requestSearchArgs.offset, requestSearchArgs);
						break;
					}
				}
			}
			else
			{
				entityHandle = aliveEntity?.data.lockTarget;
			}
			if (entityHandle != null)
			{
				aliveEntity?.data.SetLockPosition(entityHandle.entity.data.transform.position);
			}
			else
			{
				aliveEntity?.data.SetLockPosition(aliveEntity.data.transform.position);
			}
			if (requestSearchArgs.cacheTargetPosition)
			{
				AliveData aliveData = aliveEntity?.data;
				if (aliveData != null)
				{
					SkillProperty.Skill skill = aliveData.skillProperty.GetSkill(requestSearchArgs.skillId);
					skill.hasLockTarget = true;
					if (requestSearchArgs.targetType == ETargetType.Self)
					{
						skill.lockTargetPosition = aliveEntity.data.transform.position;
						skill.lockTargetForward = aliveEntity.data.transform.forward;
						break;
					}
					if (entityHandle != null)
					{
						Collider collider = (entityHandle.GetEntity<AliveEntity>().model as ICollider)?.GetCollider(null);
						if (collider != null && collider.enabled)
						{
							skill.lockTargetPosition = collider.bounds.center;
						}
						else
						{
							skill.lockTargetPosition = entityHandle.entity.data.transform.position;
						}
						skill.lockTargetForward = aliveEntity.data.transform.forward;
					}
					else
					{
						skill.hasLockTarget = false;
					}
				}
			}
			if (entityHandle != null || requestSearchArgs.canNullResetTarget)
			{
				aliveEntity?.data.SetIsAlertLockTarget(isAlertLockTarget);
				aliveEntity?.data.SetLockTarget(entityHandle);
			}
			break;
		}
		}
	}
}
