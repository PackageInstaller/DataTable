using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultCloudGallery : BattleResultLocal
{
	protected int m_levelId;

	protected override int sectionId => m_levelId;

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024IJd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		Debug.Log("CreateFinishNetTask CloudGalleryBattleFinishReqNetTask");
		return new CloudGalleryBattleFinishReqNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		CloudGalleryBattleStartReqNetTask cloudGalleryBattleStartReqNetTask = new CloudGalleryBattleStartReqNetTask(m_levelId);
		cloudGalleryBattleStartReqNetTask.EventOnStop += OnNetTaskEnd;
		cloudGalleryBattleStartReqNetTask.Start();
		return true;
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
	}

	protected virtual void OnNetTaskEnd(Task _1)
	{
		CloudGalleryBattleStartReqNetTask cloudGalleryBattleStartReqNetTask = _1 as CloudGalleryBattleStartReqNetTask;
		HandleRestartBattleNetTask(cloudGalleryBattleStartReqNetTask.IsNetworkError, cloudGalleryBattleStartReqNetTask.Result);
	}
}
