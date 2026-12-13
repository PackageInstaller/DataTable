using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultTianDiZhanJi : BattleResultLocal
{
	private int m_levelId;

	private int m_battleSceneId;

	private IEnumerable<int> m_affixIds;

	private int m_preFinalScore;

	private static UIIntent m_prevIntent;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		base.OnInit();
		m_levelId = GameStaticVar.gamePlayer._0024Gfd(0);
		m_battleSceneId = GameStaticVar.gamePlayer._0024Gfd(1);
		m_affixIds = GameStaticVar.gamePlayer._0024FWD().ToList();
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = GameStaticVar.gamePlayer._0024fWD(m_levelId);
		if (tianDiZhanJiChallengeLevelInfo != null)
		{
			m_preFinalScore = tianDiZhanJiChallengeLevelInfo.Score;
		}
	}

	protected override void OnStartResult()
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(m_levelId);
		if (configDataTianDiZhanJiChallengeLevelInfo != null)
		{
			m_collection.needShowTianDiZhanJiResult = configDataTianDiZhanJiChallengeLevelInfo.ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big;
		}
		m_collection.preFinalScore = m_preFinalScore;
		base.OnStartResult();
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new TianDiZhanJiChallengeBattleFinishNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		int key = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(m_levelId).Battle.Where((IntPair intPair) => intPair.Value == m_battleSceneId).First().Key;
		TianDiZhanJiChallengeBattleStartNetTask tianDiZhanJiChallengeBattleStartNetTask = new TianDiZhanJiChallengeBattleStartNetTask(m_levelId, key, m_affixIds);
		tianDiZhanJiChallengeBattleStartNetTask.EventOnStop += InternalOnStartBattleNetTaskStop;
		tianDiZhanJiChallengeBattleStartNetTask.Start();
		return true;
	}

	private void InternalOnStartBattleNetTaskStop(Task _1)
	{
		TianDiZhanJiChallengeBattleStartNetTask tianDiZhanJiChallengeBattleStartNetTask = _1 as TianDiZhanJiChallengeBattleStartNetTask;
		HandleRestartBattleNetTask(tianDiZhanJiChallengeBattleStartNetTask.IsNetworkError, tianDiZhanJiChallengeBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		m_battleEndStepParamMap.Add("BattleSceneId", m_battleSceneId);
		m_battleEndStepParamMap.Add("AffixIds", m_affixIds);
		m_battleEndStepParamMap.Add("PrevIntent", m_prevIntent);
	}

	public static void RegisterPrevIntentUIOnBattleFinish(UIIntent _1)
	{
		m_prevIntent = _1;
	}
}
