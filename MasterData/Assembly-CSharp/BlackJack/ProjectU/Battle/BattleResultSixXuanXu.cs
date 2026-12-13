using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultSixXuanXu : BattleResultLocal
{
	private ConfigDataSixXuanXuLevelInfo m_levelInfo;

	private int m_entryId;

	private int m_levelId;

	private bool m_isChallengeLevel;

	private int m_unlockedSlotCount;

	private List<int> m_unlockedTalismanIds = new List<int>();

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			m_levelId = gamePlayer._0024Gfd(0);
			m_entryId = gamePlayer._0024Gfd(2);
			m_levelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(m_levelId);
			m_isChallengeLevel = SixXuanXuUtil.IsChallengeLevel(m_levelInfo);
		}
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new SixXuanXuBattleFinishNetTask(m_entryId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		SixXuanXuBattleStartNetTask sixXuanXuBattleStartNetTask = new SixXuanXuBattleStartNetTask(m_entryId, m_levelId);
		sixXuanXuBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		sixXuanXuBattleStartNetTask.Start();
		return true;
	}

	protected override void OnBattleFinishNetTaskStop(Task _1)
	{
		base.OnBattleFinishNetTaskStop(_1);
		if (_1 is SixXuanXuBattleFinishNetTask { Result: 0 } sixXuanXuBattleFinishNetTask && m_collection != null)
		{
			m_collection.SetIntParam("sixXuanXuEntryId", m_entryId);
			m_collection.SetIntParam("sixXuanXuLevelId", m_levelId);
			m_collection.SetIntParam("sixXuanXuIsChallengeLevel", m_isChallengeLevel ? 1 : 0);
			m_unlockedTalismanIds.Clear();
			m_unlockedTalismanIds.AddRange(sixXuanXuBattleFinishNetTask.UnlockedTalismanIds);
			m_unlockedSlotCount = sixXuanXuBattleFinishNetTask.UnlockedSlotCount;
			if (m_isChallengeLevel)
			{
				m_collection.finalScore = CalcChallengeDamage();
			}
		}
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("EntryId", m_entryId);
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
		if (m_unlockedTalismanIds.Count > 0)
		{
			m_battleEndStepParamMap.Add("unlockedTalismanIds", m_unlockedTalismanIds);
		}
		if (m_unlockedSlotCount > 0)
		{
			m_battleEndStepParamMap.Add("unlockedSlotCount", m_unlockedSlotCount);
		}
	}

	private void OnNetTaskEnd(Task _1)
	{
		if (_1 is SixXuanXuBattleStartNetTask sixXuanXuBattleStartNetTask)
		{
			HandleRestartBattleNetTask(sixXuanXuBattleStartNetTask.IsNetworkError, sixXuanXuBattleStartNetTask.Result);
		}
	}

	private int CalcChallengeDamage()
	{
		if (m_collection == null || m_collection.statInfo == null)
		{
			return 0;
		}
		string text = ((GameStaticVar.gamePlayer == null) ? string.Empty : GameStaticVar.gamePlayer._0024PeD());
		if (m_levelInfo != null && m_levelInfo.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE)
		{
			return m_collection.statInfo._0024LEb(text);
		}
		return m_collection.statInfo._0024mEb(text);
	}
}
