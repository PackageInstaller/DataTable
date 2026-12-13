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
		m_levelId = GameStaticVar.gamePlayer._0024IJd(0);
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

	protected override void OnBattleFinishNetTaskStop(Task _1)
	{
		base.OnBattleFinishNetTaskStop(_1);
	}

	protected void OnNetTaskEnd(Task _1)
	{
		NetWorkTaskBase netWorkTaskBase = _1 as NetWorkTaskBase;
		HandleRestartBattleNetTask(netWorkTaskBase.IsNetworkError, netWorkTaskBase.Result);
	}
}
