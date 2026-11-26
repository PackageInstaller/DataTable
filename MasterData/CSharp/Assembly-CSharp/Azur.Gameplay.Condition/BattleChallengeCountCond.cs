using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Condition;

public class BattleChallengeCountCond : WorldCondBase
{
	private int m_Stage;

	private int m_MaxCount;

	private int m_GuideId;

	private int m_CurCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.BattleChallengeCount;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("战斗挑战目标显示参数缺少，需要4个，传入了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_Stage = cond.get_Item(1);
		m_GuideId = cond.get_Item(2);
		m_MaxCount = cond.get_Item(3);
		m_CurCount = 0;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnChallenge);
	}

	private void OnChallenge(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.DungeonConditionBattle)
		{
			int num = args.GetInt(0);
			int num2 = args.GetInt(1);
			if (args.GetInt(2) == 0)
			{
				int num3 = 1;
			}
			int curCount = args.GetInt(3);
			if (num != m_Stage)
			{
				MJLog.LogError("战斗挑战目标的阶段不一致，传入的阶段：{0}，当前阶段：{1}", num, m_Stage);
			}
			else if (num2 == m_GuideId)
			{
				_ = m_MaxCount;
				m_CurCount = curCount;
				NotifyConditionChange();
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurCount >= m_MaxCount;
	}

	protected override void OnClear()
	{
		m_Stage = 0;
		m_MaxCount = 0;
		m_CurCount = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnChallenge);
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
		return StringTool.Format(data.words.value, m_CurCount, m_MaxCount);
	}
}
