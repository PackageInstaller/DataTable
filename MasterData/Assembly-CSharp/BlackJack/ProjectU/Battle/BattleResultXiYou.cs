using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultXiYou : BattleResultLocal
{
	protected int m_sectionId;

	private bool m_bossChallengeBattle;

	private int m_gameRecordId;

	private int m_bossId;

	private int m_difficultId;

	private int m_wayPointId;

	protected override int sectionId => m_sectionId;

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024KKd(0);
		m_gameRecordId = GameStaticVar.gamePlayer._0024ifD();
		m_bossId = GameStaticVar.gamePlayer._0024HfD();
		m_wayPointId = GameStaticVar.gamePlayer._0024hfD();
		m_difficultId = GameStaticVar.gamePlayer._0024IfD()?.DifficultyConfId ?? 0;
	}

	protected override void OnStartResult()
	{
		m_bossChallengeBattle = m_collection.battleType == BattleType.BattleType_XiyouBoss;
		m_collection.abyssLevelId = (m_bossChallengeBattle ? m_bossId : 0);
		m_collection.SetIntParam("difficultId", m_bossChallengeBattle ? m_difficultId : 0);
		base.OnStartResult();
	}

	protected override bool SendStartBattleNetTask()
	{
		if (m_bossChallengeBattle)
		{
			XiYouBossChallengeStartBattleNetTask xiYouBossChallengeStartBattleNetTask = new XiYouBossChallengeStartBattleNetTask(m_gameRecordId, m_bossId);
			xiYouBossChallengeStartBattleNetTask.EventOnStop += OnNetTaskEnd;
			xiYouBossChallengeStartBattleNetTask.Start();
		}
		else
		{
			XiYouRogueStartBattleNetTask xiYouRogueStartBattleNetTask = new XiYouRogueStartBattleNetTask(m_wayPointId);
			xiYouRogueStartBattleNetTask.EventOnStop += OnNetTaskEnd;
			xiYouRogueStartBattleNetTask.Start();
		}
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		NetWorkTaskBase netWorkTaskBase = p1 as NetWorkTaskBase;
		HandleRestartBattleNetTask(netWorkTaskBase.IsNetworkError, netWorkTaskBase.Result);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		if (m_bossChallengeBattle)
		{
			return new XiYouBossChallengeFinishBattleNetTask(m_record);
		}
		return new XiYouRogueFinishBattleNetTask(m_record);
	}

	protected override void OnBattleFinishNetTaskStop(Task p1)
	{
		if (p1 is NetWorkTaskBase netWorkTaskBase)
		{
			m_battleEndStepParamMap.set_Item("BattleFinishNetResult", (object)netWorkTaskBase.Result);
		}
		base.OnBattleFinishNetTaskStop(p1);
	}

	protected override void OnHandleWin()
	{
		if (!m_bossChallengeBattle)
		{
			new XiYouWayPointEventCompleteNetTask().Send((XiYouWayPointEventCompleteNetTask p1) =>
			{
				base.OnHandleWin();
			});
		}
		else
		{
			base.OnHandleWin();
		}
	}
}
