using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class BattleAttackHitCountCond : WorldCondBase
{
	private int m_ReleaserId;

	private int m_RecipientId;

	private int m_SkillId;

	private int m_HitCount;

	private int m_CurrentCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.BattleAttackHitCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 5)
		{
			MJLog.LogError("获取战斗攻击命中次数的参数缺少，需要5个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_ReleaserId = cond.get_Item(1);
		m_RecipientId = cond.get_Item(2);
		m_SkillId = cond.get_Item(3);
		m_HitCount = cond.get_Item(4);
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnAttackHit);
	}

	private void OnAttackHit(EBattleEvents id, VarList args)
	{
		if (id != EBattleEvents.DungeonConditionBattle || args.GetInt(0) != 2)
		{
			return;
		}
		int unitId = WorldHelper.GetUnitId(args.GetInt(1));
		if (m_ReleaserId == 0 || unitId == m_ReleaserId)
		{
			int unitId2 = WorldHelper.GetUnitId(args.GetInt(2));
			if ((m_RecipientId == 0 || unitId2 == m_RecipientId) && (args.GetInt(3) == m_SkillId || m_SkillId == 0))
			{
				m_CurrentCount++;
				NotifyConditionChange();
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentCount >= m_HitCount;
	}

	protected override void OnClear()
	{
		m_ReleaserId = 0;
		m_RecipientId = 0;
		m_SkillId = 0;
		m_HitCount = 0;
		m_CurrentCount = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnAttackHit);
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
		return StringTool.Format(data.words.value, m_SkillId, m_CurrentCount, m_HitCount);
	}
}
