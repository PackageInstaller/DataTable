using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Condition;

public class LimitTimeGuardCollectCond : WorldCondBase
{
	private int m_CurHpPercent = 100;

	private int m_TarEnemyId;

	private int m_TarEnemyGroupId;

	private int m_FailHpPercent = -1;

	private EntityHandle m_Monster;

	private bool m_LastMonsterDead;

	protected override ECondType OnGetCondType()
	{
		return ECondType.LimitTimeGuardCollectCond;
	}

	protected override void OnInit(List<int> cond)
	{
		ResetData();
		if (cond == null || cond.Count < 2)
		{
			return;
		}
		m_TarEnemyId = cond.get_Item(1);
		if (m_TarEnemyId <= 0)
		{
			return;
		}
		if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_TarEnemyId) == null)
		{
			m_TarEnemyId = 0;
			return;
		}
		if (cond.Count > 2)
		{
			m_FailHpPercent = cond.get_Item(2);
		}
		if (cond.Count > 3)
		{
			m_TarEnemyGroupId = cond.get_Item(3);
		}
		if (m_TarEnemyGroupId > 0 && TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(m_TarEnemyGroupId) != null)
		{
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(m_TarEnemyGroupId);
			if (enemyGroupUnit != null)
			{
				foreach (EnemyUnit enemyUnit in enemyGroupUnit.GetEnemyUnitList())
				{
					if (enemyUnit.GetConfigId() == m_TarEnemyId && enemyUnit.Entity != null && enemyUnit.Entity.GetEntity<MonsterEntity>() != null)
					{
						ChangeTargetMonsterEntity(enemyUnit.Entity);
					}
				}
			}
		}
		else
		{
			m_TarEnemyGroupId = 0;
		}
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.OnGroupMonsterCreated, OnMonsterEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.OnGroupMonsterCreated, OnMonsterEntityCreated);
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDead);
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
	}

	protected override void OnSetVariable<T>(T value)
	{
		base.OnSetVariable(value);
		if (value is int num)
		{
			OnHpPercentChanged(num);
		}
		else if (value is float newHpPercent)
		{
			OnHpPercentChanged(newHpPercent);
		}
	}

	protected override string OnShowMsg()
	{
		if (m_Monster == null && !m_LastMonsterDead)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(GetLanguageKey()))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(GetLanguageKey());
		if (data == null)
		{
			return string.Empty;
		}
		return StringTool.Format(data.words.value, m_FailHpPercent, m_CurHpPercent);
	}

	protected override bool OnCheckCond()
	{
		if (m_FailHpPercent >= 0)
		{
			return m_CurHpPercent <= m_FailHpPercent;
		}
		return m_CurHpPercent <= 0;
	}

	protected override void OnClear()
	{
		MonsterEntity monsterEntity = GetMonsterEntity()?.GetEntity<MonsterEntity>();
		if (monsterEntity != null && monsterEntity.IsValid())
		{
			monsterEntity.data.aliveProperty?.RemoveSpHpChangeEvent(OnEntityHpSpChanged);
		}
		ResetData();
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.OnGroupMonsterCreated, OnMonsterEntityCreated);
		EntityManager.RemoveOnEntityDeadHandler(OnEntityDead);
	}

	private void ResetData()
	{
		m_LastMonsterDead = false;
		m_CurHpPercent = 100;
		m_TarEnemyId = 0;
		m_FailHpPercent = -1;
		m_Monster = null;
	}

	private void OnMonsterEntityCreated(EWorldObjectEvent id, VarList args)
	{
		args.GetInt(0);
		EntityHandle entity = EntityManager.GetEntity(args.GetInt(1));
		if (entity != null)
		{
			MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
			if (entity2 != null && entity2.data.config.id == m_TarEnemyId)
			{
				ChangeTargetMonsterEntity(entity);
			}
		}
	}

	private void ChangeTargetMonsterEntity(EntityHandle entityHandle)
	{
		if (m_Monster == null || !m_Monster.IsValid())
		{
			MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				m_Monster = entityHandle;
				entity.data.aliveProperty.RemoveSpHpChangeEvent(OnEntityHpSpChanged);
				entity.data.aliveProperty.RegisterSpHpChangeEvent(OnEntityHpSpChanged);
				m_LastMonsterDead = false;
				OnHpPercentChanged(entity.data.aliveProperty.hpPercent * 100f, forceRefresh: true);
			}
		}
	}

	private void OnEntityHpSpChanged(EAliveSpHpChangeType changeType, int _)
	{
		if (changeType == EAliveSpHpChangeType.MaxHpChange || changeType == EAliveSpHpChangeType.HpChange)
		{
			MonsterEntity entity = GetMonsterEntity().GetEntity<MonsterEntity>();
			OnHpPercentChanged(entity.data.aliveProperty.hpPercent * 100f);
		}
	}

	private void OnHpPercentChanged(float newHpPercent, bool forceRefresh = false)
	{
		newHpPercent = Mathf.Max(newHpPercent, 0f);
		if (!Mathf.Approximately(m_CurHpPercent, newHpPercent) || forceRefresh)
		{
			m_CurHpPercent = (int)newHpPercent;
			NotifyConditionChange();
		}
	}

	private void OnEntityDead(EntityHandle entityHandle)
	{
		MonsterEntity entity = GetMonsterEntity().GetEntity<MonsterEntity>();
		if (entityHandle != null && entityHandle.entity == entity)
		{
			OnHpPercentChanged(0f);
			m_LastMonsterDead = true;
			entity.data?.aliveProperty?.RemoveSpHpChangeEvent(OnEntityHpSpChanged);
			m_Monster = null;
		}
	}

	private EntityHandle GetMonsterEntity()
	{
		if (m_Monster == null)
		{
			return null;
		}
		return m_Monster;
	}
}
