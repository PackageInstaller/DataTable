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
		LevelId = GameStaticVar.gamePlayer._0024IJd(0);
		BattleSceneId = GameStaticVar.gamePlayer._0024IJd(1);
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

	private void InternalOnStartBattleNetTaskStop(Task _1)
	{
		YiJianLuLevelStartNetTask yiJianLuLevelStartNetTask = _1 as YiJianLuLevelStartNetTask;
		HandleRestartBattleNetTask(yiJianLuLevelStartNetTask.IsNetworkError, yiJianLuLevelStartNetTask.Result);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new YiJianLuLevelFinishNetTask(LevelId, m_record);
	}

	protected override void OnBattleFinishNetTaskStop(Task _1)
	{
		base.OnBattleFinishNetTaskStop(_1);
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
