using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class BattleReleaseSkillCountCond : WorldCondBase
{
	private int m_UnitId;

	private int m_SkillId;

	private int m_Count;

	private int m_SubSkillId;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.BattleReleaseSkillCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("获取战斗释放技能的参数缺少，需要4个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_UnitId = cond.get_Item(1);
		m_SkillId = cond.get_Item(2);
		m_Count = cond.get_Item(3);
		if (cond.Count > 4)
		{
			m_SubSkillId = cond.get_Item(4);
		}
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnReleaseSkill);
	}

	private void OnReleaseSkill(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.DungeonConditionBattle && args.GetInt(0) == 1 && WorldHelper.GetUnitId(args.GetInt(1)) == m_UnitId && args.GetInt(2) == m_SkillId)
		{
			int num = args.GetInt(3);
			if (m_SubSkillId == 0 || num == m_SubSkillId)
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
		m_SkillId = 0;
		m_Count = 0;
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnReleaseSkill);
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
