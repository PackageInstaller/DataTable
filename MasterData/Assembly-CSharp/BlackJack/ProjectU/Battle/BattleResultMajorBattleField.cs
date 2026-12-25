using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultMajorBattleField : BattleResultLocal
{
	private int m_entryId;

	private List<int> m_arrivalPath;

	protected override int sectionId => m_entryId;

	protected override bool canRetry => true;

	protected override void OnInit()
	{
		m_entryId = GameStaticVar.gamePlayer._0024KKd(0);
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = GameStaticVar.gamePlayer._0024PDe(m_entryId, GameStaticVar.gamePlayer._0024KKd(1));
		m_arrivalPath = ((majorBattleFieldTeamInfo == null || majorBattleFieldTeamInfo.BattleInfo == null) ? null : new List<int>(majorBattleFieldTeamInfo.BattleInfo.PathGridIds));
	}

	protected override void OnBattleFinishNetTaskStop(Task p1)
	{
		base.OnBattleFinishNetTaskStop(p1);
		MajorBattleFieldBattleFinishNetTask majorBattleFieldBattleFinishNetTask = p1 as MajorBattleFieldBattleFinishNetTask;
		UIIntentCustom uIIntentCustom = BattleStaticVar.PreIntent as UIIntentCustom;
		if (majorBattleFieldBattleFinishNetTask != null && majorBattleFieldBattleFinishNetTask.Result == 0 && uIIntentCustom != null && uIIntentCustom.GetStructParam<int>("EntryId") == m_entryId)
		{
			uIIntentCustom.SetParam("BattleChanges", majorBattleFieldBattleFinishNetTask.Changes);
			uIIntentCustom.SetParam("BattleMoveTeam", majorBattleFieldBattleFinishNetTask.TeamId);
			uIIntentCustom.SetParam("BattleMovePath", m_arrivalPath);
			uIIntentCustom.SetParam("BattleArrivedGridId", GameStaticVar.gamePlayer._0024PDe(m_entryId, majorBattleFieldBattleFinishNetTask.TeamId)?.GridId ?? 0);
		}
	}

	protected override void CollectBattleEndStepParam()
	{
		base.CollectBattleEndStepParam();
		m_battleEndStepParamMap.set_Item("EntryId", (object)m_entryId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		if (!isWin)
		{
			return null;
		}
		return new MajorBattleFieldBattleFinishNetTask(m_entryId, m_record);
	}
}
