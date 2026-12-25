using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultRift : BattleResultLocal
{
	protected int m_sectionId;

	protected override int sectionId => m_sectionId;

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024TXD(m_sectionId);
	}

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024KKd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		bool p = Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.UseWorldRiftTicket;
		return new RiftBattleSectionFinishedNetTask(m_sectionId, m_record, p);
	}

	protected override bool SendStartBattleNetTask()
	{
		RiftSectionStartNetTask riftSectionStartNetTask = new RiftSectionStartNetTask(m_sectionId);
		riftSectionStartNetTask.EventOnStop += OnNetTaskEnd;
		riftSectionStartNetTask.Start();
		return true;
	}

	protected override void CollectBattleEndStepParam()
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_sectionId);
		m_battleEndStepParamMap.Add("ConfigDataRiftSectionInfo", configDataRiftSectionInfo);
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		RiftSectionStartNetTask riftSectionStartNetTask = p1 as RiftSectionStartNetTask;
		HandleRestartBattleNetTask(riftSectionStartNetTask.IsNetworkError, riftSectionStartNetTask.Result);
	}
}
