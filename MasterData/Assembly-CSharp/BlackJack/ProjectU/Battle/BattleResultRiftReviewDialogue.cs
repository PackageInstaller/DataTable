using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultRiftReviewDialogue : BattleResultLocal
{
	protected int m_sectionId;

	protected override int sectionId => m_sectionId;

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override void OnInit()
	{
		m_sectionId = RiftReviewUtils.GetAchievementDialogueConfigByBattleSceneID(Singleton<BattleManager>.Instance.mainBattle._0024YYC()).ID;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new RiftReviewAchievementDialogueFinishNetTask(m_sectionId);
	}

	protected override void CollectBattleEndStepParam()
	{
	}

	protected override bool SendStartBattleNetTask()
	{
		return true;
	}
}
