using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class BattleDepleteDisorderCountCond : WorldCondBase
{
	private int m_UnitId;

	private int m_RecipientId;

	private int m_Count;

	private int m_SkillIndex;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.BattleDepleteDisorderCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("获取消耗失序的参数缺少，需要4个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_UnitId = cond.get_Item(1);
		m_RecipientId = cond.get_Item(2);
		m_SkillIndex = cond.get_Item(3);
		m_Count = cond.get_Item(4);
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnDepleteDisorder);
	}

	private void OnDepleteDisorder(EBattleEvents id, VarList args)
	{
		if (id != EBattleEvents.DungeonConditionBattle || args.GetInt(0) != 5)
		{
			return;
		}
		int unitId = WorldHelper.GetUnitId(args.GetInt(1));
		if (m_UnitId != 0 && unitId != m_UnitId)
		{
			return;
		}
		int unitId2 = WorldHelper.GetUnitId(args.GetInt(2));
		if (m_RecipientId == 0 || unitId2 == m_RecipientId)
		{
			int num = args.GetInt(3);
			if (m_SkillIndex == 0 || num == m_SkillIndex)
			{
				m_CurrentCount++;
				NotifyConditionChange();
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentCount >= m_Count;
	}

	protected override void OnClear()
	{
		m_UnitId = 0;
		m_RecipientId = 0;
		m_Count = 0;
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnDepleteDisorder);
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
		return StringTool.Format(data.words.value, m_UnitId, m_CurrentCount, m_Count);
	}
}
