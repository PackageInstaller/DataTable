using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultSouShen : BattleResultLocal
{
	protected SouShenBattleParam m_battleParam;

	protected int m_battleFrom => m_battleParam.m_battleFrom;

	protected int m_param1 => m_battleParam.m_param1;

	protected int m_param2 => m_battleParam.m_param2;

	protected int m_monsterRefinerId => m_battleParam.m_monsterRefinerId;

	protected bool m_isReviewBattle => m_battleParam.m_isReviewBattle;

	protected bool IsFromHall => m_battleParam.IsFromHall;

	protected override int sectionId
	{
		get
		{
			if (!IsFromHall)
			{
				return m_param1;
			}
			return m_param2;
		}
	}

	protected override void OnInit()
	{
		if (m_battleParam == null)
		{
			m_battleParam = new SouShenBattleParam();
		}
		m_battleParam.m_battleFrom = GameStaticVar.gamePlayer._0024IJd(1);
		m_battleParam.m_param1 = GameStaticVar.gamePlayer._0024IJd(2);
		m_battleParam.m_param2 = GameStaticVar.gamePlayer._0024IJd(3);
		m_battleParam.m_monsterRefinerId = GameStaticVar.gamePlayer._0024IJd(4);
		m_battleParam.m_isReviewBattle = BattleStaticVar.IsReviewBattle;
	}

	protected override void OnStartResult()
	{
		m_collection.abyssLevelId = 0;
		if (m_param1 == 1)
		{
			m_collection.abyssLevelId = m_battleParam.m_param2;
		}
		base.OnStartResult();
		if (m_collection.battleType == BattleType.BattleType_SouShenMonsterRefiner)
		{
			m_collection.needSkipExceptWinLose = true;
		}
	}

	protected override bool IsLevelCompleted()
	{
		if (IsFromHall)
		{
			return true;
		}
		return GameStaticVar.gamePlayer._0024MEe(m_param1);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		if (m_isReviewBattle)
		{
			return null;
		}
		return new SouShenBattleFinishNetTask(m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		if (m_isReviewBattle)
		{
			Random random = new Random();
			GameStaticVar.gamePlayer._0024KJd(random.Next());
			return false;
		}
		if (IsFromHall)
		{
			if (m_param1 == 1)
			{
				SouShenBossChallengeStartBattleNetTask souShenBossChallengeStartBattleNetTask = new SouShenBossChallengeStartBattleNetTask(m_param2);
				souShenBossChallengeStartBattleNetTask.EventOnStop += OnNetTaskEnd;
				souShenBossChallengeStartBattleNetTask.Start();
			}
			else if (m_param1 == 2)
			{
				MentorBattleStartNetTask mentorBattleStartNetTask = new MentorBattleStartNetTask(m_param2);
				mentorBattleStartNetTask.EventOnStop += OnNetTaskEnd;
				mentorBattleStartNetTask.Start();
			}
		}
		else
		{
			SouShenEventStartBattleNetTask souShenEventStartBattleNetTask = new SouShenEventStartBattleNetTask(m_param1);
			souShenEventStartBattleNetTask.EventOnStop += OnNetTaskEnd;
			souShenEventStartBattleNetTask.Start();
		}
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		NetWorkTaskBase netWorkTaskBase = _1 as NetWorkTaskBase;
		HandleRestartBattleNetTask(netWorkTaskBase.IsNetworkError, netWorkTaskBase.Result);
	}

	protected override void OnBattleFinishNetTaskStop(Task _1)
	{
		SouShenBattleFinishNetTask souShenBattleFinishNetTask = _1 as SouShenBattleFinishNetTask;
		if (souShenBattleFinishNetTask != null && souShenBattleFinishNetTask.Result == 0)
		{
			m_battleEndStepParamMap.set_Item("ResultInfo", (object)souShenBattleFinishNetTask.ResultInfo);
		}
		base.OnBattleFinishNetTaskStop(souShenBattleFinishNetTask);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("BattleParam", m_battleParam);
		m_battleEndStepParamMap.Add("collection", m_collection);
	}
}
