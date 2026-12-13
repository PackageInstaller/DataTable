using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleResultTeamBattleEnd : BattleResultBase
{
	protected bool m_isReceiveEnergy;

	protected bool m_isStartResult;

	public bool isGiveUp;

	protected override bool needHandleErrorCode => false;

	protected override bool canRetry => false;

	protected override void OnStartResult()
	{
		m_isStartResult = true;
		GameStaticVar.playerContext.m_replay = null;
		GameStaticVar.playerContext.SetGameSessionOperateProxy(null);
		if (isGiveUp)
		{
			bool flag = GameStaticVar.playerContext.IsTeamVoteQuitSuccess();
			GameStaticVar.playerContext.GamePlayer._0024tfd(flag);
		}
		GameStaticVar.playerContext.GamePlayer._0024Npd();
		CommonUtility.SetReconnectBattleId(0);
		new GetEnergyNetTask().Start(OnGetEnergyReceive);
	}

	private void OnGetEnergyReceive()
	{
		m_isReceiveEnergy = true;
		HandleResult();
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("isTeam", true);
	}

	protected override void OnHandleReturn()
	{
		if (GameStaticVar.gamePlayer._0024WSD())
		{
			TeamInfoGetNetTask teamInfoGetNetTask = new TeamInfoGetNetTask();
			teamInfoGetNetTask.EventOnStop += delegate
			{
				Debug.Log("重新获取队伍" + GameStaticVar.gamePlayer._0024zXd());
				base.OnHandleReturn();
			};
			teamInfoGetNetTask.Start();
		}
		else
		{
			base.OnHandleReturn();
		}
	}
}
