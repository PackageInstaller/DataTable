using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultDivineWeaponAchievement : BattleResultLocal
{
	protected int m_charId;

	protected int m_achievementId;

	protected int m_battleSceneId;

	protected override int sectionId => m_battleSceneId;

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override void OnInit()
	{
		m_charId = GameStaticVar.gamePlayer._0024KKd(0);
		m_achievementId = GameStaticVar.gamePlayer._0024KKd(1);
		m_battleSceneId = GameStaticVar.gamePlayer._0024KKd(2);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new DivineWeaponAchievementBattleFinish(m_charId, m_achievementId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		DivineWeaponAchievementNetTask divineWeaponAchievementNetTask = new DivineWeaponAchievementNetTask(m_charId, m_achievementId);
		divineWeaponAchievementNetTask.EventOnStop += OnNetTaskEnd;
		divineWeaponAchievementNetTask.Start();
		return true;
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("charId", m_charId);
		m_battleEndStepParamMap.Add("achievementId", m_achievementId);
		m_battleEndStepParamMap.Add("battleSceneId", m_battleSceneId);
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		DivineWeaponAchievementNetTask divineWeaponAchievementNetTask = p1 as DivineWeaponAchievementNetTask;
		HandleRestartBattleNetTask(divineWeaponAchievementNetTask.IsNetworkError, divineWeaponAchievementNetTask.Result);
	}
}
