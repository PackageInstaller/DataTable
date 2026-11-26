using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetSearchSystem : ISystem, IClass, IUpdate, ITransmit
{
	private struct DamagedRecord
	{
		public MyFloat time;

		public EntityHandle attacker;

		public EntityHandle executor;
	}

	private delegate void TargetFilter(List<EntityHandle> input, List<EntityHandle> output);

	private List<DamagedRecord> m_heroDamagedEntities = new List<DamagedRecord>();

	private List<DamagedRecord> m_damagedSelfEntities = new List<DamagedRecord>();

	private List<TargetFilter> m_targetFilters = new List<TargetFilter>(8);

	private List<EntityHandle> _filterInput = new List<EntityHandle>(16);

	private List<EntityHandle> _filterResult = new List<EntityHandle>(16);

	private EntityHandle m_entity;

	private PetData m_data;

	private float m_searchTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticLateUpdateCondition { get; } = true;

	public string className { get; set; } = "PetSearchSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	void IClass.OnReset()
	{
		m_searchTime = 0f;
		m_heroDamagedEntities.Clear();
		m_targetFilters.Clear();
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<PetEntity>().data;
		m_searchTime = 0f;
		m_entity.GetEntity<PetEntity>().handler.onCommonDamageRecordHandler.Add(OnSelfTakenDamage);
		m_data.heroEntity?.GetEntity<HeroEntity>().handler.onDealDamageHandler.Add(OnHeroDealDamage);
		m_targetFilters.Add(FilterBasic);
		m_targetFilters.Add(FilterTag);
		m_targetFilters.Add(FilterDamagedEntity);
		m_targetFilters.Add(FilterPlayerDamagedEntity);
		m_targetFilters.Add(FilterPriority);
		m_targetFilters.Add(FilterAttackToken);
		m_targetFilters.Add(FilterDistance);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		UpdateTargetReset();
	}

	void IUpdate.OnLateUpdate()
	{
		m_searchTime += TimeManager.localDeltaTime;
		for (int num = m_heroDamagedEntities.Count - 1; num >= 0; num--)
		{
			if (m_searchTime - m_heroDamagedEntities.get_Item(num).time > BattleConfigManager.Data.petAIRecordHeroDamagedEntityDuration)
			{
				m_heroDamagedEntities.RemoveAt(num);
			}
		}
		for (int num2 = m_damagedSelfEntities.Count - 1; num2 >= 0; num2--)
		{
			if (m_searchTime - m_damagedSelfEntities.get_Item(num2).time > BattleConfigManager.Data.petAISelfTakenDamagedRecordDuration)
			{
				m_damagedSelfEntities.RemoveAt(num2);
			}
		}
	}

	private void ResetTargetLockResetTime()
	{
		m_entity.GetEntity<AliveEntity>().data.SetLockTargetResetTime(BattleConfigManager.GetBattleConfigData().lockTargetResetTime);
	}

	private void UpdateTargetReset()
	{
		if (m_data.entityType != EEntityType.Mount)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		int curSkillId = entity.data.skillSyncInfo.curSkillId;
		if (entity.state.GetCurrentStateType() == EFsmStateType.Skill || DataPropertyUtility.IsMountCastBiuBiuSkill(curSkillId))
		{
			ResetTargetLockResetTime();
		}
		else if (entity.data.lockTargetResetTime > 0)
		{
			entity.data.SetLockTargetResetTime(entity.data.lockTargetResetTime - TimeManager.localDeltaTime);
			if (entity.data.lockTargetResetTime <= 0)
			{
				entity.data.SetLockPosition(MyVector3.zero);
				entity.data.SetLockTarget(null);
			}
		}
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.AISearchAttackTarget:
			_filterInput.Clear();
			foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
			{
				if (allEntity?.entity is AliveEntity)
				{
					_filterInput.Add(allEntity);
				}
			}
			m_data.aiProperty.SetTargetEntity(null);
			{
				foreach (TargetFilter targetFilter in m_targetFilters)
				{
					_filterResult.Clear();
					targetFilter(_filterInput, _filterResult);
					if (_filterResult.Count != 0)
					{
						if (_filterResult.Count == 1)
						{
							m_data.aiProperty.SetTargetEntity(_filterResult.get_Item(0));
							break;
						}
						_filterInput.Clear();
						_filterInput.AddRange(_filterResult);
					}
				}
				break;
			}
		case ETransmitType.AISearchConfrontLocation:
			if (m_data.aiProperty.targetEntity?.entity is AliveEntity aliveEntity3)
			{
				Vector3 position = m_data.heroEntity.entity.data.transform.position;
				Vector3 position2 = aliveEntity3.data.transform.position;
				Vector3 position3 = m_data.transform.position;
				Vector3 vector = position2 - position;
				vector.y = 0f;
				MyVector3 myVector = MyVector3.Cross(vector, MyVector3.up).normalized;
				Vector3 vector2 = position2 - position3;
				if (MyVector3.Angle(myVector, vector2) < 90)
				{
					myVector = -myVector;
				}
				MyFloat confrontDistance = m_data.aiProperty.confrontDistance;
				confrontDistance = MyMath.Min(m_entity.HitDistanceWith(m_data.aiProperty.targetEntity), confrontDistance);
				MyFloat myFloat = 45.ToFloat() / 2;
				MyFloat angle = RandomUtility.Range(-myFloat, myFloat);
				Vector3 vector3 = aliveEntity3.Offset(MyQuaternion.AngleAxis(angle, MyVector3.up) * myVector * confrontDistance);
				m_data.aiProperty.SetTargetPosition(vector3);
			}
			break;
		case ETransmitType.SearchTarget:
		{
			RequestSearchArgs requestSearchArgs = (RequestSearchArgs)args;
			if (m_entity.GetEntity<PetEntity>().data.lockTarget?.entity is AliveEntity aliveEntity && aliveEntity.data.aliveState != EEntityAliveState.Alive)
			{
				m_entity.GetEntity<PetEntity>().data.SetLockTarget(null);
			}
			MyFloat direction = requestSearchArgs.direction;
			if (direction > 180)
			{
				direction -= (MyFloat)360;
			}
			MyVector2 dir = (MyQuaternion.Euler(new MyVector3(0, direction, 0)) * MyVector3.forward).ToVector2XZ();
			bool isAlertLockTarget = false;
			AliveEntity aliveEntity2 = null;
			if (!requestSearchArgs.onlyCacheTargetPosition)
			{
				foreach (ELockConditionType item in requestSearchArgs.lockConditionType)
				{
					switch (item)
					{
					case ELockConditionType.Default:
						aliveEntity2 = LockUtility.GetTargetInAttackRange(m_entity.GetEntity<PetEntity>().data, requestSearchArgs, dir)?.GetEntity<AliveEntity>();
						break;
					case ELockConditionType.AnglePriority:
						aliveEntity2 = LockUtility.GetTargetAnglePriority(m_entity.GetEntity<PetEntity>().data, requestSearchArgs, dir)?.GetEntity<AliveEntity>();
						break;
					case ELockConditionType.HasElement:
						aliveEntity2 = LockUtility.GetHasElementTarget(m_entity.GetEntity<PetEntity>().data, requestSearchArgs.targetType, requestSearchArgs.elementIDs, requestSearchArgs)?.GetEntity<AliveEntity>();
						break;
					case ELockConditionType.EntityInRange:
						aliveEntity2 = LockUtility.GetInRangeTarget(m_entity.GetEntity<PetEntity>().data, requestSearchArgs.targetType, requestSearchArgs.lockSelectTargetType, requestSearchArgs.range, requestSearchArgs.offset, requestSearchArgs)?.GetEntity<AliveEntity>();
						break;
					}
				}
			}
			else
			{
				aliveEntity2 = m_entity.GetEntity<PetEntity>().data.lockTarget.GetEntity<AliveEntity>();
			}
			if (aliveEntity2 != null)
			{
				m_entity.GetEntity<PetEntity>().data.SetLockPosition(aliveEntity2.data.transform.position);
			}
			else
			{
				m_entity.GetEntity<PetEntity>().data.SetLockPosition(m_entity.GetEntity<PetEntity>().data.transform.position);
			}
			if (requestSearchArgs.cacheTargetPosition)
			{
				AliveData data = m_entity.GetEntity<PetEntity>().data;
				if (data != null)
				{
					SkillProperty.Skill skill = data.skillProperty.GetSkill(requestSearchArgs.skillId);
					skill.hasLockTarget = true;
					if (requestSearchArgs.targetType == ETargetType.Self)
					{
						skill.lockTargetPosition = m_entity.GetEntity<PetEntity>().data.transform.position;
						skill.lockTargetForward = m_entity.GetEntity<PetEntity>().data.transform.forward;
						break;
					}
					if (aliveEntity2 != null)
					{
						Collider collider = (aliveEntity2.model as ICollider).GetCollider(null);
						if (collider != null && collider.enabled)
						{
							skill.lockTargetPosition = collider.bounds.center;
						}
						else
						{
							skill.lockTargetPosition = aliveEntity2.data.transform.position;
						}
						skill.lockTargetForward = m_entity.GetEntity<PetEntity>().data.transform.forward;
					}
					else
					{
						skill.hasLockTarget = false;
					}
				}
			}
			if (aliveEntity2 != null || requestSearchArgs.canNullResetTarget)
			{
				m_entity.GetEntity<PetEntity>().data.SetIsAlertLockTarget(isAlertLockTarget);
				m_entity.GetEntity<PetEntity>().data.SetLockTarget(aliveEntity2?.BindHandle);
				ResetTargetLockResetTime();
			}
			break;
		}
		}
	}

	private void OnSelfTakenDamage(DamageRecord record)
	{
		m_damagedSelfEntities.Add(new DamagedRecord
		{
			time = m_searchTime,
			attacker = record.attacker,
			executor = m_entity
		});
	}

	private void OnHeroDealDamage(EntityHandle hero, EntityHandle target)
	{
		m_heroDamagedEntities.Add(new DamagedRecord
		{
			time = m_searchTime,
			executor = target,
			attacker = hero
		});
		m_data.SetHeroLastTarget(target);
	}

	private void FilterBasic(List<EntityHandle> input, List<EntityHandle> output)
	{
		for (int num = input.Count - 1; num >= 0; num--)
		{
			AliveEntity entity = input.get_Item(num).GetEntity<AliveEntity>();
			if (entity.data.campType != m_data.campType && entity.data.aliveState == EEntityAliveState.Alive && entity.data.banishProperty.canBeSelected)
			{
				output.Add(input.get_Item(num));
			}
		}
	}

	private void FilterTag(List<EntityHandle> input, List<EntityHandle> output)
	{
	}

	private void FilterDamagedEntity(List<EntityHandle> input, List<EntityHandle> output)
	{
		for (int num = input.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = input.get_Item(num);
			bool flag = false;
			for (int num2 = m_damagedSelfEntities.Count - 1; num2 >= 0; num2--)
			{
				if (m_damagedSelfEntities.get_Item(num2).attacker == entityHandle)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				output.Add(entityHandle);
			}
		}
	}

	private void FilterPlayerDamagedEntity(List<EntityHandle> input, List<EntityHandle> output)
	{
		for (int num = input.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = input.get_Item(num);
			bool flag = false;
			for (int num2 = m_heroDamagedEntities.Count - 1; num2 >= 0; num2--)
			{
				if (m_heroDamagedEntities.get_Item(num2).executor == entityHandle)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				output.Add(entityHandle);
			}
		}
	}

	private void FilterPriority(List<EntityHandle> input, List<EntityHandle> output)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (EntityHandle item in input)
		{
			if (item.entity.data is MonsterData monsterData)
			{
				if (monsterData.monsterType == EMonsterType.BOSS)
				{
					flag = true;
				}
				else if (monsterData.monsterType == EMonsterType.Elite)
				{
					flag2 = true;
				}
				break;
			}
		}
		foreach (EntityHandle item2 in input)
		{
			if (flag)
			{
				if (item2.entity.data is MonsterData { monsterType: EMonsterType.BOSS })
				{
					output.Add(item2);
				}
			}
			else if (flag2)
			{
				if (item2.entity.data is MonsterData { monsterType: EMonsterType.Elite })
				{
					output.Add(item2);
				}
			}
			else
			{
				output.Add(item2);
			}
		}
	}

	private void FilterAttackToken(List<EntityHandle> input, List<EntityHandle> output)
	{
		for (int num = input.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = input.get_Item(num);
			if (entityHandle.GetEntity<AliveEntity>().data.aiProperty.hasAttackToken)
			{
				output.Add(entityHandle);
			}
		}
	}

	public void FilterDistance(List<EntityHandle> input, List<EntityHandle> output)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		EntityHandle item = null;
		foreach (EntityHandle item2 in input)
		{
			float sqrMagnitude = (item2.GetEntity<AliveEntity>().data.transform.position - m_entity.GetEntity<PetEntity>().data.transform.position).sqrMagnitude;
			if (sqrMagnitude < myFloat)
			{
				myFloat = sqrMagnitude;
				item = item2;
			}
		}
		output.Add(item);
	}
}
