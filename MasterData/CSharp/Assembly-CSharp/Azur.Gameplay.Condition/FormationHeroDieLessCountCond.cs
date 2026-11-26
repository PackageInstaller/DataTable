using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Condition;

public class FormationHeroDieLessCountCond : WorldCondBase
{
	private int m_Count;

	private int m_CurrentCount;

	private List<int> m_DeanHeroList = new List<int>();

	protected override ECondType OnGetCondType()
	{
		return ECondType.FormationHeroLessDieCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 2)
		{
			MJLog.LogError("获取阵亡英雄数量小于的参数缺少，需要2个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_DeanHeroList.Clear();
		m_CurrentCount = 0;
		m_Count = cond.get_Item(1);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
	}

	private void OnEntityAliveStateChange(EWorldEvent ev, VarList data)
	{
		ulong uuid = data.GetUlong(0);
		AliveStateType aliveStateType = (AliveStateType)data.GetInt(1);
		Entity entity = EntityManager.GetHeroByUUID(uuid)?.entity;
		if (entity == null || entity.data == null || aliveStateType != AliveStateType.ASTDead || m_DeanHeroList.Contains(entity.data.entityId))
		{
			return;
		}
		foreach (FormationHero value in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(value.heroEntityId);
			if (aliveEntity?.entity != null && aliveEntity.entity is HeroEntity { data: not null } heroEntity && heroEntity.data.entityId == entity.data.entityId)
			{
				m_DeanHeroList.Add(entity.data.entityId);
				m_CurrentCount++;
				if (m_CurrentCount >= m_Count)
				{
					NotifyConditionChange();
				}
				break;
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentCount < m_Count;
	}

	protected override void OnClear()
	{
		m_Count = 0;
		m_CurrentCount = 0;
		m_DeanHeroList.Clear();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EntityAliveStateChange, OnEntityAliveStateChange);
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
		return StringTool.Format(data.words.value, m_Count);
	}
}
