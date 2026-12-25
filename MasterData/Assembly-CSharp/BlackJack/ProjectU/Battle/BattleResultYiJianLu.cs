using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultYiJianLu : BattleResultLocal
{
	public int LevelId { get; private set; }

	public int BattleSceneId { get; private set; }

	public static UIIntent PrevIntent { get; set; }

	protected override int sectionId => LevelId;

	protected override void OnInit()
	{
		LevelId = GameStaticVar.gamePlayer._0024KKd(0);
		BattleSceneId = GameStaticVar.gamePlayer._0024KKd(1);
	}

	protected override bool IsLevelCompleted()
	{
		return YiJianLuHelper.IsLevelCompleted(ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(LevelId));
	}

	protected override bool SendStartBattleNetTask()
	{
		YiJianLuLevelStartNetTask yiJianLuLevelStartNetTask = new YiJianLuLevelStartNetTask(LevelId);
		yiJianLuLevelStartNetTask.EventOnStop += InternalOnStartBattleNetTaskStop;
		yiJianLuLevelStartNetTask.Start();
		return true;
	}

	private void InternalOnStartBattleNetTaskStop(Task p1)
	{
		YiJianLuLevelStartNetTask yiJianLuLevelStartNetTask = p1 as YiJianLuLevelStartNetTask;
		HandleRestartBattleNetTask(yiJianLuLevelStartNetTask.IsNetworkError, yiJianLuLevelStartNetTask.Result);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new YiJianLuLevelFinishNetTask(LevelId, m_record);
	}

	protected override void OnBattleFinishNetTaskStop(Task p1)
	{
		base.OnBattleFinishNetTaskStop(p1);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", LevelId);
		if (PrevIntent == null)
		{
			PrevIntent = new UIIntentReturnable(new UIIntentReturnable(null, typeof(WorldMapUITask).Name), typeof(CampBookUITask).Name);
		}
		m_battleEndStepParamMap.Add("PrevIntent", PrevIntent);
	}

	protected override void OnStartResult()
	{
		base.OnStartResult();
	}
}
