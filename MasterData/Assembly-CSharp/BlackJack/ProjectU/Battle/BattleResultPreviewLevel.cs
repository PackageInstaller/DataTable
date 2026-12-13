using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPreviewLevel : BattleResultLocal
{
	protected int m_cardPoolId;

	protected int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_cardPoolId = GameStaticVar.gamePlayer._0024IJd(0);
		m_levelId = GameStaticVar.gamePlayer._0024IJd(1);
	}

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024Mce(m_levelId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new PreviewLevelBattleFinishNetTask(m_cardPoolId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		PreviewLevelStartBattleNetTask previewLevelStartBattleNetTask = new PreviewLevelStartBattleNetTask(m_cardPoolId, m_levelId);
		previewLevelStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		previewLevelStartBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		PreviewLevelStartBattleNetTask previewLevelStartBattleNetTask = _1 as PreviewLevelStartBattleNetTask;
		HandleRestartBattleNetTask(previewLevelStartBattleNetTask.IsNetworkError, previewLevelStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("cardPoolId", m_cardPoolId);
		m_battleEndStepParamMap.Add("levelId", m_levelId);
	}
}
