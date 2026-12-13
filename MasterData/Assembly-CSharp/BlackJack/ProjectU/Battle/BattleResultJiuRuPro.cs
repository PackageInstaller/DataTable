using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultJiuRuPro : BattleResultLocal
{
	private int m_levelId;

	private int m_lastBattleHighLevel;

	private int m_activityId;

	private List<int> m_affixIds;

	protected override int sectionId => m_levelId;

	protected override bool canRetry => false;

	protected override void OnInit()
	{
		base.OnInit();
		m_activityId = 0;
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024AxD();
		if (jiuRuProEntryInfo != null)
		{
			m_lastBattleHighLevel = jiuRuProEntryInfo.BattleHeighLevel;
			m_affixIds = jiuRuProEntryInfo.SelectAffixIds;
			m_levelId = GameStaticVar.gamePlayer._0024bxD();
		}
	}

	protected override void OnStartResult()
	{
		base.OnStartResult();
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new JiuRuProBattleFinishNetTask(m_activityId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		JiuRuProBattleStartNetTask jiuRuProBattleStartNetTask = new JiuRuProBattleStartNetTask(m_activityId, m_levelId, m_affixIds);
		jiuRuProBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		jiuRuProBattleStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		JiuRuProBattleStartNetTask jiuRuProBattleStartNetTask = _1 as JiuRuProBattleStartNetTask;
		HandleRestartBattleNetTask(jiuRuProBattleStartNetTask.IsNetworkError, jiuRuProBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024AxD();
		m_battleEndStepParamMap.Add("Level", m_levelId);
		m_battleEndStepParamMap.Add("FromLastBattle", jiuRuProEntryInfo != null && m_lastBattleHighLevel != jiuRuProEntryInfo.BattleHeighLevel);
	}
}
