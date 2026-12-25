using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultMoziBoss : BattleResultLocal
{
	protected int m_bossBattleId;

	protected override int sectionId => m_bossBattleId;

	protected override void OnInit()
	{
		m_bossBattleId = GameStaticVar.gamePlayer._0024KKd(0);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new MoziRoadBossBattleFinishNetTask(m_bossBattleId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		new MoziRoadBossBattleStartNetTask(m_bossBattleId).Send(OnNetTaskEnd);
		return true;
	}

	protected void OnNetTaskEnd(MoziRoadBossBattleStartNetTask p1)
	{
		HandleRestartBattleNetTask(p1.IsNetworkError, p1.Result);
	}

	protected override void OnStartResult()
	{
		m_collection.moziBossInfoId = m_bossBattleId;
		base.OnStartResult();
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("bossBattleId", m_bossBattleId);
	}
}
