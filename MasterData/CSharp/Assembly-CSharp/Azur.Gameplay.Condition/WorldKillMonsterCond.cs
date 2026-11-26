using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class WorldKillMonsterCond : WorldCondBase
{
	private int m_SceneType;

	private int m_MonsterType;

	private int m_GroupId;

	private int m_MonsterId;

	private int m_KillCount;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.WorldKillMonster;
	}

	protected override void OnInit(List<int> cond)
	{
		m_CurrentCount = 0;
		if (cond == null || cond.Count < 6)
		{
			MJLog.LogError("WorldKillMonsterCond 参数不足，需要6个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_SceneType = cond.get_Item(1);
		m_MonsterType = cond.get_Item(2);
		m_GroupId = cond.get_Item(3);
		m_MonsterId = cond.get_Item(4);
		m_KillCount = cond.get_Item(5);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}

	private void OnEntityAliveStateChange(EWorldEvent ev, VarList data)
	{
		if (ev != EWorldEvent.EntityAliveStateChange)
		{
			return;
		}
		ulong uUId = data.GetUlong(0);
		if (data.GetInt(1) != 1)
		{
			return;
		}
		EntityHandle monsterByUUID = EntityManager.GetMonsterByUUID(uUId);
		if (monsterByUUID == null || !monsterByUUID.IsValid())
		{
			return;
		}
		MonsterEntity entity = monsterByUUID.GetEntity<MonsterEntity>();
		if (entity == null || entity.data.campType == ECampType.Player || !CheckSceneType() || (m_MonsterType != 0 && entity.data.monsterType != (EMonsterType)m_MonsterType))
		{
			return;
		}
		if (m_GroupId != 0)
		{
			EnemyGroupUnit belongGroup = entity.data.BelongGroup;
			if (belongGroup == null || belongGroup.GroupID != m_GroupId)
			{
				return;
			}
		}
		if (m_MonsterId == 0 || entity.data.config.id == m_MonsterId)
		{
			m_CurrentCount++;
			NotifyConditionChange();
		}
	}

	private bool CheckSceneType()
	{
		if (m_SceneType == 0)
		{
			return true;
		}
		EWorldType curWorldType = AzurWorld.proxyCenter.curWorldType;
		return m_SceneType switch
		{
			1 => curWorldType == EWorldType.World, 
			2 => curWorldType == EWorldType.Dungeon, 
			_ => true, 
		};
	}

	protected override bool OnCheckCond()
	{
		if (m_KillCount > 0)
		{
			return m_CurrentCount >= m_KillCount;
		}
		return false;
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(GetLanguageKey()))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(GetLanguageKey());
		if (data == null)
		{
			return string.Empty;
		}
		return StringTool.Format(data.words.value, m_CurrentCount, m_KillCount);
	}

	protected override void OnClear()
	{
		m_SceneType = 0;
		m_MonsterType = 0;
		m_GroupId = 0;
		m_MonsterId = 0;
		m_KillCount = 0;
		m_CurrentCount = 0;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}
}
