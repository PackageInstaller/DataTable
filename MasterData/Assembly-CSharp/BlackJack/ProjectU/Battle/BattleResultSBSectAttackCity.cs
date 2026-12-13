using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultSBSectAttackCity : BattleResultLocal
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
		Debug.Log("BattleResultSBSectAttackCity CreateFinishNetTask");
		return new SBSectAttackCityFinishNetTask(m_cityId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		new SBSectAttackCityStartNetTask(m_cityId).Send(OnNetTaskEnd);
		return true;
	}

	protected void OnNetTaskEnd(SBSectAttackCityStartNetTask _1)
	{
		HandleRestartBattleNetTask(_1.IsNetworkError, _1.Result);
	}

	protected override void OnStartResult()
	{
		base.OnStartResult();
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.set_Item("SelectCityId", (object)m_cityId);
	}

	protected override void OnHandleWin()
	{
		base.OnHandleWin();
	}

	protected override void OnHandleLose()
	{
		base.OnHandleLose();
	}
}
