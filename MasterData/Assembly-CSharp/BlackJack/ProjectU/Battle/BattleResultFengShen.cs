using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultFengShen : BattleResultLocal
{
	private int m_battleSceneCnfId;

	protected override int sectionId => m_battleSceneCnfId;

	protected override void OnInit()
	{
	}

	protected override void OnStartResult()
	{
		m_collection.returnTarget = EReturnTarget.Camp;
		m_battleSceneCnfId = m_collection.battleConfigId;
		base.OnStartResult();
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new FengShenFinishBattleNetWork(m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		FengShenStartBattleNetWork fengShenStartBattleNetWork = new FengShenStartBattleNetWork();
		fengShenStartBattleNetWork.EventOnStop += OnNetTaskEnd;
		fengShenStartBattleNetWork.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		FengShenStartBattleNetWork fengShenStartBattleNetWork = p1 as FengShenStartBattleNetWork;
		HandleRestartBattleNetTask(fengShenStartBattleNetWork.IsNetworkError, fengShenStartBattleNetWork.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("BattleFinishNetResult", m_collection.result);
	}

	protected override void OnBattleFinishNetTaskStop(Task p1)
	{
		base.OnBattleFinishNetTaskStop(p1);
		if (p1 is FengShenFinishBattleNetWork fengShenFinishBattleNetWork)
		{
			m_battleEndStepParamMap.Add("info", fengShenFinishBattleNetWork.StaticInfo);
		}
	}
}
