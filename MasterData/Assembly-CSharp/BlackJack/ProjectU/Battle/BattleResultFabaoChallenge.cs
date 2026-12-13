using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultFabaoChallenge : BattleResultLocal
{
	private int m_levelNumber;

	private int m_levelDifficulty;

	private int m_battleSceneCnfId;

	protected override int sectionId => m_battleSceneCnfId;

	protected override void OnInit()
	{
		m_levelDifficulty = GameStaticVar.gamePlayer._0024Gfd(0);
		m_levelNumber = GameStaticVar.gamePlayer._0024Gfd(1);
	}

	protected override void OnStartResult()
	{
		m_battleSceneCnfId = m_collection.battleConfigId;
		base.OnStartResult();
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new FaBaoChallengeBattleFinishNetwork(m_levelDifficulty, m_levelNumber, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		FaBaoChallengeBattleStartNetwork faBaoChallengeBattleStartNetwork = new FaBaoChallengeBattleStartNetwork(m_battleSceneCnfId, m_levelDifficulty, m_levelNumber);
		faBaoChallengeBattleStartNetwork.EventOnStop += OnNetTaskEnd;
		faBaoChallengeBattleStartNetwork.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		FaBaoChallengeBattleStartNetwork faBaoChallengeBattleStartNetwork = _1 as FaBaoChallengeBattleStartNetwork;
		HandleRestartBattleNetTask(faBaoChallengeBattleStartNetwork.IsNetworkError, faBaoChallengeBattleStartNetwork.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("difficulty", m_levelDifficulty);
		m_battleEndStepParamMap.Add("number", m_levelNumber);
		m_battleEndStepParamMap.Add("BattleFinishNetResult", m_collection.result);
	}
}
