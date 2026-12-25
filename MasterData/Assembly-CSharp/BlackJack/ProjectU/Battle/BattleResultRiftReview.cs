using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultRiftReview : BattleResultLocal
{
	protected int m_sectionId;

	protected override int sectionId => m_sectionId;

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024qde(m_sectionId);
	}

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024KKd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new RiftReviewBattleSectionFinishedNetTask(m_sectionId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		RifReviewSectionStartNetTask rifReviewSectionStartNetTask = new RifReviewSectionStartNetTask(m_sectionId);
		rifReviewSectionStartNetTask.EventOnStop += OnNetTaskEnd;
		rifReviewSectionStartNetTask.Start();
		return true;
	}

	protected override void CollectBattleEndStepParam()
	{
		ConfigDataRiftReviewSectionInfo configDataRiftReviewSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftReviewSectionInfo(m_sectionId);
		m_battleEndStepParamMap.Add("ConfigDataRiftReviewSectionInfo", configDataRiftReviewSectionInfo);
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		RifReviewSectionStartNetTask rifReviewSectionStartNetTask = p1 as RifReviewSectionStartNetTask;
		HandleRestartBattleNetTask(rifReviewSectionStartNetTask.IsNetworkError, rifReviewSectionStartNetTask.Result);
	}
}
