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

public class SquadAliveCountCond : WorldCondBase
{
	private int m_Count;

	private int m_CurrentCount;

	private bool m_HasSettled;

	protected override ECondType OnGetCondType()
	{
		return ECondType.SquadAliveCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 2)
		{
			MJLog.LogError("获取结算时编队无法战斗角色数量参数缺少，需要2个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_HasSettled = false;
		m_CurrentCount = 0;
		m_Count = cond.get_Item(1);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.DungeonSettle, DungeonSettle);
	}

	private void DungeonSettle(EWorldEvent ev, VarList data)
	{
		CampaignStatusType campaignStatusType = (CampaignStatusType)data.GetInt(0);
		if (campaignStatusType == CampaignStatusType.CstWin || campaignStatusType == CampaignStatusType.CstLose)
		{
			m_CurrentCount = CountDisableHeroes();
			m_HasSettled = true;
			NotifyConditionChange();
		}
	}

	private int CountDisableHeroes()
	{
		int num = 0;
		Dictionary<int, FormationHero> formationHeroes = AzurWorld.playerMgr.myPlayerData.formationHeroes;
		if (formationHeroes == null)
		{
			return num;
		}
		foreach (FormationHero value in formationHeroes.Values)
		{
			if (EntityManager.GetEntity(value.heroEntityId)?.entity is HeroEntity { data: not null } heroEntity && heroEntity.data.aliveState != EEntityAliveState.Alive)
			{
				num++;
			}
		}
		return num;
	}

	protected override bool OnCheckCond()
	{
		if (m_HasSettled)
		{
			return m_CurrentCount <= m_Count;
		}
		return false;
	}

	protected override void OnClear()
	{
		m_Count = 0;
		m_CurrentCount = 0;
		m_HasSettled = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.DungeonSettle, DungeonSettle);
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
