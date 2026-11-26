using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterTargetListSystem : ISystem, IClass, IUpdate
{
	private EntityHandle m_monsterEntity;

	private AIProperty m_aiProperty;

	private Dictionary<ulong, float> m_additionThreat = new Dictionary<ulong, float>();

	private List<ulong> tempThreatKeyList = new List<ulong>();

	private HashSet<ulong> m_existingKeys = new HashSet<ulong>(10);

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "MonsterTargetListSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	void IClass.OnReset()
	{
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_monsterEntity = entity;
		m_aiProperty = m_monsterEntity.GetEntity<MonsterEntity>().data.aiProperty;
		if (m_monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup != null)
		{
			RefreshAIPropertyTargetList();
		}
		m_monsterEntity.GetEntity<MonsterEntity>().handler.onCommonDamageRecordHandler.Add(OnCommonAttack);
	}

	private void OnCommonAttack(DamageRecord rec)
	{
		if (!m_monsterEntity.GetEntity<MonsterEntity>().data.isMainControl)
		{
			return;
		}
		AliveEntity aliveEntity = rec.attacker.entity as AliveEntity;
		if (!aliveEntity.IsValid() || aliveEntity == null)
		{
			return;
		}
		if (aliveEntity.data.owner?.GetEntity<AliveEntity>() != null)
		{
			aliveEntity = aliveEntity.data.owner.GetEntity<AliveEntity>();
		}
		if (aliveEntity is HeroEntity heroEntity)
		{
			if (heroEntity.data.IsAIControl)
			{
				return;
			}
			EntityHandle player = heroEntity.GetPlayer();
			if (player == null)
			{
				return;
			}
			aliveEntity = EntityManager.GetPlayerByUUID(player.GetEntity<PlayerEntity>().data.UUID).GetEntity<AliveEntity>();
		}
		else if (aliveEntity is MountEntity { data: var data } && data?.rider?.entity is HeroEntity heroEntity2 && heroEntity2.IsValid() && !heroEntity2.data.IsAIControl)
		{
			EntityHandle player2 = heroEntity2.GetPlayer();
			if (player2 == null)
			{
				return;
			}
			aliveEntity = EntityManager.GetPlayerByUUID(player2.GetEntity<PlayerEntity>().data.UUID).GetEntity<AliveEntity>();
		}
		if (aliveEntity != null && m_aiProperty.threatTargetsDic.ContainsKey(aliveEntity.data.UUID))
		{
			int level = aliveEntity.data.level;
			m_aiProperty.threatTargetsDic.get_Item(aliveEntity.data.UUID) += rec.damage / ((float)(level * level) * BattleConfigManager.Data.entityAttackThreatA + BattleConfigManager.Data.entityAttackThreatB * (float)level + BattleConfigManager.Data.entityAttackThreatC);
			if (m_aiProperty.threatAttackTimeDic.ContainsKey(aliveEntity.data.UUID))
			{
				m_aiProperty.threatAttackTimeDic.set_Item(aliveEntity.data.UUID, GetNowAttackTime());
			}
			else
			{
				m_aiProperty.threatAttackTimeDic.Add(aliveEntity.data.UUID, GetNowAttackTime());
			}
			DirtyAttackTime();
			DirtyThreat();
		}
	}

	private double GetNowAttackTime()
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return TimeUtility.NowServer;
		}
		return TimeManager.globalTime;
	}

	private double GetLessAttackTime(double time)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return TimeUtility.NowServer - time;
		}
		return (double)TimeManager.globalTime - time;
	}

	private void DirtyThreat()
	{
		ServiceProxy.Instance.Get<ThreatService>().AddThreatInfo(m_monsterEntity.GetEntity<MonsterEntity>().data.UUID, m_aiProperty.threatTargetsDic);
	}

	private void DirtyAttackTime()
	{
		ServiceProxy.Instance.Get<ThreatService>().AddAttackTimeInfo(m_monsterEntity.GetEntity<MonsterEntity>().data.UUID, m_aiProperty.threatAttackTimeDic);
	}

	public void OnBeforeUpdate()
	{
	}

	private void RefreshAIPropertyTargetList()
	{
		if (m_monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup == null || !m_monsterEntity.GetEntity<MonsterEntity>().data.isMainControl)
		{
			return;
		}
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(m_monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup.FightSetInfo);
		Dictionary<ulong, EntityHandle> dictionary = AzurCollectionPool<Dictionary<ulong, EntityHandle>, KeyValuePair<ulong, EntityHandle>>.Get();
		m_existingKeys.Clear();
		foreach (ulong key in m_aiProperty.threatTargetsDic.Keys)
		{
			m_existingKeys.Add(key);
		}
		if (enemyList != null)
		{
			foreach (FightSetInfo item in enemyList)
			{
				if (item.BattleRelationSetType == EBattleRelationSetType.Player)
				{
					foreach (EntityHandle player in EntityManager.GetPlayerList())
					{
						PlayerEntity entity = player.GetEntity<PlayerEntity>();
						if (entity.data.UUID == item.UUID)
						{
							dictionary.set_Item(entity.data.UUID, player);
							m_existingKeys.Remove(entity.data.UUID);
						}
					}
				}
				else
				{
					if (item.BattleRelationSetType != EBattleRelationSetType.EnemyGroup)
					{
						continue;
					}
					EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(item.UUID);
					if (enemyGroupUnit == null)
					{
						continue;
					}
					foreach (EnemyUnit enemyUnit in enemyGroupUnit.GetEnemyUnitList())
					{
						if (enemyUnit.Entity != null)
						{
							AliveEntity entity2 = enemyUnit.Entity.GetEntity<AliveEntity>();
							if (entity2.data.entityType != EEntityType.Hero)
							{
								ulong uUID = entity2.data.UUID;
								dictionary.set_Item(uUID, enemyUnit.Entity);
								m_existingKeys.Remove(uUID);
							}
						}
					}
				}
			}
		}
		bool flag = false;
		foreach (ulong existingKey in m_existingKeys)
		{
			m_aiProperty.threatTargetsDic.Remove(existingKey);
			flag = true;
		}
		foreach (KeyValuePair<ulong, EntityHandle> item2 in dictionary)
		{
			if (!m_aiProperty.threatTargetsDic.ContainsKey(item2.Key))
			{
				float lowTreatByEntity = GetLowTreatByEntity(item2.Value);
				m_aiProperty.threatTargetsDic.Add(item2.Key, lowTreatByEntity);
				flag = true;
			}
		}
		if (flag)
		{
			DirtyThreat();
		}
		AzurCollectionPool<Dictionary<ulong, EntityHandle>, KeyValuePair<ulong, EntityHandle>>.Release(dictionary);
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		UpdateFunction(deltaTime * TimeManager.localTimeScale);
	}

	void IUpdate.OnLateUpdate()
	{
	}

	private void UpdateFunction(float deltaTime)
	{
		if (!m_monsterEntity.GetEntity<MonsterEntity>().data.isMainControl)
		{
			return;
		}
		RefreshAIPropertyTargetList();
		if (m_aiProperty.threatTargetsDic.Count <= 0)
		{
			return;
		}
		tempThreatKeyList.Clear();
		foreach (ulong key in m_aiProperty.threatTargetsDic.Keys)
		{
			tempThreatKeyList.Add(key);
		}
		foreach (ulong tempThreatKey in tempThreatKeyList)
		{
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(tempThreatKey);
			if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
			{
				continue;
			}
			float lowTreatByEntity = GetLowTreatByEntity(aliveEntityByUUID);
			if (m_aiProperty.threatTargetsDic.get_Item(tempThreatKey) == lowTreatByEntity)
			{
				continue;
			}
			bool flag = true;
			if (m_aiProperty.threatAttackTimeDic.TryGetValue(tempThreatKey, out var value))
			{
				double num = GetNowAttackTime() - value - (double)BattleConfigManager.Data.aiEnemyThreatRecycleTime;
				if (num < 0.0)
				{
					flag = false;
				}
				if (flag)
				{
					m_aiProperty.threatTargetsDic.get_Item(tempThreatKey) -= Mathf.Pow(2f, (int)num) * deltaTime * BattleConfigManager.Data.entityRecycleThreatZ;
					DirtyThreat();
				}
			}
			if (m_aiProperty.threatTargetsDic.get_Item(tempThreatKey) <= lowTreatByEntity)
			{
				m_aiProperty.threatTargetsDic.set_Item(tempThreatKey, lowTreatByEntity);
				DirtyThreat();
			}
		}
	}

	private float GetLowTreatByEntity(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		float num = 0f;
		if (entity is PlayerEntity)
		{
			num = BattleConfigManager.Data.playerEntityThreat;
		}
		else if (entity is MonsterEntity)
		{
			num = entity.data.aliveProperty.GetBattlePropertyCurrentValue(112);
		}
		return num + m_additionThreat.GetValueOrDefault(entity.data.UUID, 0f);
	}

	public void ChangeTargetThreat(ulong uuid, float threatValue)
	{
		if (!m_additionThreat.TryAdd(uuid, threatValue))
		{
			m_additionThreat.set_Item(uuid, threatValue);
		}
	}
}
