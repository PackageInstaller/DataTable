using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleResultSBSectDefenceTest : BattleResultLocal
{
	private int m_sectionId;

	public int m_cityId { get; private set; }

	protected override int sectionId => m_sectionId;

	protected override bool needSendNetTaskOnLose => true;

	protected override bool needSendNetTaskOnFormation => true;

	protected override bool needShowResult => true;

	protected override bool canRetry => false;

	protected override void OnInit()
	{
		base.OnInit();
		m_cityId = GameStaticVar.gamePlayer._0024Gfd(1);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new SBSectDefenceTestFinishNetTask(m_cityId);
	}

	protected override bool SendStartBattleNetTask()
	{
		SBSectDefenceTestStartNetTask sBSectDefenceTestStartNetTask = new SBSectDefenceTestStartNetTask(m_cityId);
		sBSectDefenceTestStartNetTask.EventOnStop += OnNetTaskEnd;
		sBSectDefenceTestStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		SBSectDefenceTestStartNetTask sBSectDefenceTestStartNetTask = _1 as SBSectDefenceTestStartNetTask;
		HandleRestartBattleNetTask(sBSectDefenceTestStartNetTask.IsNetworkError, sBSectDefenceTestStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.set_Item("IsDefendSetting", (object)true);
		m_battleEndStepParamMap.set_Item("SelectCityId", (object)m_cityId);
	}
}
