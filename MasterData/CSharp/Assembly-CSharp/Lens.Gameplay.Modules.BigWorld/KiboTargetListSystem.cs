using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboTargetListSystem : ISystem, IClass, IUpdate
{
	private EntityHandle m_aliveEntity;

	private AIProperty m_aiProperty;

	private HashSet<ulong> m_needRemoveKeys = new HashSet<ulong>(10);

	private Dictionary<ulong, float> m_needUpdateKeys = new Dictionary<ulong, float>(10);

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "KiboTargetListSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	void IClass.OnReset()
	{
		m_aliveEntity = null;
		m_aiProperty = null;
		m_needRemoveKeys.Clear();
		m_needUpdateKeys.Clear();
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_aliveEntity = entity;
		AliveEntity entity2 = m_aliveEntity.GetEntity<AliveEntity>();
		m_aiProperty = entity2.data.aiProperty;
		entity2.handler.onCommonDamageRecordHandler.Add(OnCommonAttack);
	}

	private void OnCommonAttack(DamageRecord rec)
	{
		if (!m_aliveEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			return;
		}
		AliveEntity aliveEntity = rec.attacker.entity as AliveEntity;
		if (!aliveEntity.IsValid())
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
		if (aliveEntity == null)
		{
			return;
		}
		if (m_aiProperty.threatTargetsDic.ContainsKey(aliveEntity.data.UUID))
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
		else
		{
			m_aiProperty.threatTargetsDic.Add(aliveEntity.data.UUID, GetLowTreatByEntity(aliveEntity.BindHandle));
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

	private void DirtyThreat()
	{
		ServiceProxy.Instance.Get<ThreatService>().AddThreatInfo(m_aliveEntity.GetEntity<AliveEntity>().data.UUID, m_aiProperty.threatTargetsDic);
	}

	private void DirtyAttackTime()
	{
		ServiceProxy.Instance.Get<ThreatService>().AddAttackTimeInfo(m_aliveEntity.GetEntity<AliveEntity>().data.UUID, m_aiProperty.threatAttackTimeDic);
	}

	public void OnBeforeUpdate()
	{
	}

	[Obsolete]
	public void OnUpdate()
	{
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
		if (!m_aliveEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			return;
		}
		m_needRemoveKeys.Clear();
		m_needUpdateKeys.Clear();
		if (m_aiProperty.threatTargetsDic.Count <= 0)
		{
			return;
		}
		foreach (ulong key in m_aiProperty.threatTargetsDic.Keys)
		{
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(key);
			if (aliveEntityByUUID == null)
			{
				m_needRemoveKeys.Add(key);
			}
			else
			{
				if (!aliveEntityByUUID.IsValid())
				{
					continue;
				}
				float lowTreatByEntity = GetLowTreatByEntity(aliveEntityByUUID);
				if (Mathf.Approximately(m_aiProperty.threatTargetsDic.get_Item(key), lowTreatByEntity))
				{
					continue;
				}
				bool flag = true;
				if (!m_aiProperty.threatAttackTimeDic.TryGetValue(key, out var value))
				{
					continue;
				}
				double num = GetNowAttackTime() - value - (double)BattleConfigManager.Data.aiEnemyThreatRecycleTime;
				if (num < 0.0)
				{
					flag = false;
				}
				if (flag)
				{
					float a = m_aiProperty.threatTargetsDic.get_Item(key);
					float num2 = Math.Max(m_aiProperty.threatTargetsDic.get_Item(key) - Mathf.Pow(2f, (int)num) * deltaTime * BattleConfigManager.Data.entityRecycleThreatZ, lowTreatByEntity);
					if (!Mathf.Approximately(a, num2))
					{
						m_needUpdateKeys.set_Item(key, num2);
					}
				}
			}
		}
		foreach (KeyValuePair<ulong, float> needUpdateKey in m_needUpdateKeys)
		{
			m_aiProperty.threatTargetsDic.set_Item(needUpdateKey.Key, needUpdateKey.Value);
		}
		if (m_needUpdateKeys.Count > 0)
		{
			DirtyThreat();
		}
		m_needUpdateKeys.Clear();
		foreach (ulong needRemoveKey in m_needRemoveKeys)
		{
			m_aiProperty.threatTargetsDic.Remove(needRemoveKey);
		}
		m_needRemoveKeys.Clear();
	}

	private float GetLowTreatByEntity(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		float num = 0f;
		if (entity is PlayerEntity)
		{
			return BattleConfigManager.Data.playerEntityThreat;
		}
		return entity.data.aliveProperty.GetBattlePropertyCurrentValue(112);
	}
}
