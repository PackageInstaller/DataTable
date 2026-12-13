using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultGDTribulation : BattleResultLocal
{
	private int m_entryId;

	private int m_levelId;

	private int m_difficulty;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		m_entryId = gamePlayer._0024vsd();
		m_levelId = gamePlayer._0024Vsd();
		m_difficulty = gamePlayer._0024wsd();
	}

	protected override void OnBattleFinishNetTaskStop(Task _1)
	{
		base.OnBattleFinishNetTaskStop(_1);
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_levelId).LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			m_collection.needShowOldRegionResult = true;
			GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(m_levelId);
			if (!gDTribulationLevelInfo.BattleRecordInfos.IsNullOrEmpty())
			{
				m_collection.finalScore = gDTribulationLevelInfo.BattleRecordInfos.get_Item(gDTribulationLevelInfo.BattleRecordInfos.Count - 1).Score;
			}
		}
		m_collection.SetIntParam("entryId", m_entryId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new GDBattleFinishNetTask(m_entryId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, m_levelId, m_difficulty);
		gDBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		gDBattleStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		GDBattleStartNetTask gDBattleStartNetTask = _1 as GDBattleStartNetTask;
		HandleRestartBattleNetTask(gDBattleStartNetTask.IsNetworkError, gDBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
	}
}
