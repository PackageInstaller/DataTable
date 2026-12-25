using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultWangZhiYuan : BattleResultLocal
{
	protected int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024KKd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new WangZhiYuanBattleFinishNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		WangZhiYuanBattleStartNetTask wangZhiYuanBattleStartNetTask = new WangZhiYuanBattleStartNetTask(m_levelId);
		wangZhiYuanBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		return wangZhiYuanBattleStartNetTask.Start();
	}

	protected override void OnBattleFinishNetTaskStop(Task p1)
	{
		base.OnBattleFinishNetTaskStop(p1);
	}

	protected void OnNetTaskEnd(Task p1)
	{
		NetWorkTaskBase netWorkTaskBase = p1 as NetWorkTaskBase;
		HandleRestartBattleNetTask(netWorkTaskBase.IsNetworkError, netWorkTaskBase.Result);
	}
}
