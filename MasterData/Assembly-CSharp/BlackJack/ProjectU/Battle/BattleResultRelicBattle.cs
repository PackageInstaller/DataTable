using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultRelicBattle : BattleResultLocal
{
	private int m_entryId;

	private int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		m_entryId = gamePlayer._0024HAD();
		m_levelId = gamePlayer._0024iAD();
	}

	protected override void OnStartResult()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle is Battle4Relic battle4Relic && battle4Relic._0024dGd(out var p, out var p2))
		{
			RelicBattleEntryInfo entryIInfo = RelicBattleMainUtil.GetEntryIInfo(m_entryId);
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(m_levelId);
			m_collection.SetIntParam("relicTotalNew", (entryIInfo == null || p > entryIInfo._0024Plb(configDataRelicBattleLevelInfo.Difficulty)) ? 1 : 0);
			m_collection.SetIntParam("relicMaxNew", (entryIInfo == null || p2 > entryIInfo._0024qlb(configDataRelicBattleLevelInfo.Difficulty)) ? 1 : 0);
			m_collection.SetIntParam("relicTotalDamage", p);
			m_collection.SetIntParam("relicMaxDamage", p2);
		}
		base.OnStartResult();
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new RelicBattleFinishNetTask(m_entryId, m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		RelicBattleStartNetTask relicBattleStartNetTask = new RelicBattleStartNetTask(m_entryId, m_levelId);
		relicBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		relicBattleStartNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		RelicBattleStartNetTask relicBattleStartNetTask = p1 as RelicBattleStartNetTask;
		HandleRestartBattleNetTask(relicBattleStartNetTask.IsNetworkError, relicBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
	}
}
