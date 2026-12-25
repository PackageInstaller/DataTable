using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultBotGame : BattleResultLocal
{
	private int m_levelId;

	protected override int sectionId => m_levelId;

	protected override bool needSendNetTaskOnLose
	{
		get
		{
			if (m_record != null && m_record.m_isGiveUp)
			{
				return false;
			}
			if (BattleStaticVar.battleType != BattleType.BattleType_BotGame)
			{
				return BattleStaticVar.battleType == BattleType.BattleType_BotGameOldWorld;
			}
			return true;
		}
	}

	protected override void OnStartResult()
	{
		m_levelId = 0;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo != null)
		{
			m_collection.preTotalBossDamage = botGameGSEntryInfo.HisBattleScore;
			if (BattleStaticVar.battleType == BattleType.BattleType_BotGame || BattleStaticVar.battleType == BattleType.BattleType_BotGameOldWorld)
			{
				m_collection.botGameBattleResultContext = BotGameBattleResultContext.CreateSnapshot(botGameGSEntryInfo.EntryId, GameStaticVar.gamePlayer._0024izD(), (botGameGSEntryInfo.DisplayInfo != null) ? botGameGSEntryInfo.DisplayInfo.FormationPosInfos : null, m_collection.isWin);
				if (m_collection.botGameBattleResultContext != null)
				{
					foreach (CharSimplestInfo formationInfo in m_collection.botGameBattleResultContext.FormationInfos)
					{
						if (GameStaticVar.gamePlayer._0024ItD(BotGameUtility.GetCurEquipSeparatorType(), formationInfo.CharId) is StaticActor staticActor)
						{
							formationInfo.SkinId = staticActor._0024JJC();
						}
					}
				}
			}
		}
		base.OnStartResult();
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_BotGameReward || BattleStaticVar.battleType == BattleType.BattleType_BotGameRewardOldWorld)
		{
			return new BotGameReBattleFinishNetTask(m_record);
		}
		return new BotGameBattleFinishNetTask(m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		NetWorkTaskBase netWorkTaskBase = null;
		netWorkTaskBase = ((BattleStaticVar.battleType != BattleType.BattleType_BotGameReward && BattleStaticVar.battleType != BattleType.BattleType_BotGameRewardOldWorld) ? ((NetWorkTaskBase)new BotGameBattleStartNetTask()) : ((NetWorkTaskBase)new BotGameReBattleStartNetTask()));
		netWorkTaskBase.EventOnStop += OnNetTaskEnd;
		netWorkTaskBase.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task p1)
	{
		NetWorkTaskBase netWorkTaskBase = null;
		netWorkTaskBase = ((BattleStaticVar.battleType != BattleType.BattleType_BotGameReward && BattleStaticVar.battleType != BattleType.BattleType_BotGameRewardOldWorld) ? ((NetWorkTaskBase)(p1 as BotGameBattleStartNetTask)) : ((NetWorkTaskBase)(p1 as BotGameReBattleStartNetTask)));
		if (netWorkTaskBase != null)
		{
			HandleRestartBattleNetTask(netWorkTaskBase.IsNetworkError, netWorkTaskBase.Result);
		}
	}

	protected override void CollectBattleEndStepParam()
	{
	}
}
