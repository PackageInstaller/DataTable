using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class BattleElementInjectionCountCond : WorldCondBase
{
	private int m_ElementId;

	private int m_ElementCount;

	private int m_EntityType;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.BattleElementInjectionCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 3)
		{
			MJLog.LogError("注入元素参数缺少需要三个参数，现在：{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_ElementId = cond.get_Item(1);
		m_ElementCount = cond.get_Item(2);
		m_EntityType = cond.get_Item(3);
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnElementInjection);
	}

	private void OnElementInjection(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.DungeonConditionBattle && args.GetInt(0) == 6)
		{
			EntityHandle entity = EntityManager.GetEntity(args.GetInt(1));
			if (entity != null && m_EntityType == (int)entity.entity.data.entityType && args.GetInt(2) == m_ElementId)
			{
				m_CurrentCount++;
				NotifyConditionChange();
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentCount > m_ElementCount;
	}

	protected override void OnClear()
	{
		m_CurrentCount = 0;
		m_ElementCount = 0;
		m_EntityType = 0;
		m_ElementId = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnElementInjection);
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
		return StringTool.Format(data.words.value, m_CurrentCount, m_ElementCount);
	}
}
