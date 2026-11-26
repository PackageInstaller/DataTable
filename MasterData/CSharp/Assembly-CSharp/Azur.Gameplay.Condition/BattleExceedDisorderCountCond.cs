using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class BattleExceedDisorderCountCond : WorldCondBase
{
	private int m_UnitId;

	private int m_Attribute;

	private int m_Count;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.BattleExceedDisorderCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("获取战斗技能释放次数的参数缺少，需要4个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_UnitId = cond.get_Item(1);
		m_Attribute = cond.get_Item(2);
		m_Count = cond.get_Item(3);
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnExceedDisorder);
	}

	private void OnExceedDisorder(EBattleEvents id, VarList args)
	{
		if (id != EBattleEvents.DungeonConditionBattle || args.GetInt(0) != 4)
		{
			return;
		}
		int unitId = WorldHelper.GetUnitId(args.GetInt(1));
		if (m_UnitId == 0 || unitId == m_UnitId)
		{
			args.GetInt(2);
			if (args.GetInt(3) == m_Attribute)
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
		m_Attribute = 0;
		m_Count = 0;
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnExceedDisorder);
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
		return StringTool.Format(data.words.value, m_UnitId, m_CurrentCount, m_Count, WorldHelper.ShowElementWorlds((EElementTag)m_Attribute));
	}
}
