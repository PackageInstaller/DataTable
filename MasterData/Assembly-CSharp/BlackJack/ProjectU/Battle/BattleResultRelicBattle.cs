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
		m_entryId = gamePlayer._0024FZd();
		m_levelId = gamePlayer._0024gZd();
	}

	protected override void OnStartResult()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle is Battle4Relic battle4Relic && battle4Relic._0024bFd(out var , out var _2))
		{
			RelicBattleEntryInfo entryIInfo = RelicBattleMainUtil.GetEntryIInfo(m_entryId);
			ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(m_levelId);
			m_collection.SetIntParam("relicTotalNew", (entryIInfo == null ||  > entryIInfo._0024JKb(configDataRelicBattleLevelInfo.Difficulty)) ? 1 : 0);
			m_collection.SetIntParam("relicMaxNew", (entryIInfo == null || _2 > entryIInfo._0024kKb(configDataRelicBattleLevelInfo.Difficulty)) ? 1 : 0);
			m_collection.SetIntParam("relicTotalDamage", );
			m_collection.SetIntParam("relicMaxDamage", _2);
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

	protected void OnNetTaskEnd(Task _1)
	{
		RelicBattleStartNetTask relicBattleStartNetTask = _1 as RelicBattleStartNetTask;
		HandleRestartBattleNetTask(relicBattleStartNetTask.IsNetworkError, relicBattleStartNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("LevelId", m_levelId);
	}
}
