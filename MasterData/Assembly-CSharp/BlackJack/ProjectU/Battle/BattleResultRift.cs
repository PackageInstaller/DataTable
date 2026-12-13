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
		return GameStaticVar.gamePlayer._0024aRD(m_sectionId);
	}

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024Gfd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		bool flag = Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.UseWorldRiftTicket;
		return new RiftBattleSectionFinishedNetTask(m_sectionId, m_record, flag);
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

	protected virtual void OnNetTaskEnd(Task _1)
	{
		RiftSectionStartNetTask riftSectionStartNetTask = _1 as RiftSectionStartNetTask;
		HandleRestartBattleNetTask(riftSectionStartNetTask.IsNetworkError, riftSectionStartNetTask.Result);
	}
}
