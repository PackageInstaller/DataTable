using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultMountain : BattleResultLocal
{
	protected int m_useItemId;

	protected override int sectionId
	{
		get
		{
			if (m_record == null)
			{
				return 0;
			}
			return m_record.m_battleSceneId;
		}
	}

	protected override void OnInit()
	{
		m_useItemId = GameStaticVar.gamePlayer._0024ATd().CurBattleUseArtifact;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new MountainBattleFinishNetTask(m_record);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("collection", m_collection);
	}

	protected override bool SendStartBattleNetTask()
	{
		MountainBattleStartNetTask mountainBattleStartNetTask = new MountainBattleStartNetTask(m_useItemId);
		mountainBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		mountainBattleStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task _1)
	{
		MountainBattleStartNetTask mountainBattleStartNetTask = _1 as MountainBattleStartNetTask;
		HandleRestartBattleNetTask(mountainBattleStartNetTask.IsNetworkError, mountainBattleStartNetTask.Result);
	}
}
