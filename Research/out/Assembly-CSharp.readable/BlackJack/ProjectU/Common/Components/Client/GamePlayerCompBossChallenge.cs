using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBossChallenge : GamePlayerCompBossChallengeBase, IGamePlayerCompBossChallenge, IGamePlayerCompBossChallengeBase, IGamePlayerComp, IGamePlayerBossChallengeBase, IGamePlayerBossChallenge
{
	private IGamePlayerCompBasicCtx _0024Kdb;

	private IGamePlayerCompBattle _0024ldb;

	private IBossChallengeDataContainer _0024Ldb;

	public GamePlayerCompBossChallenge(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Kdb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024ldb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024Ldb = _0024NrB()._0024wrd() as IBossChallengeDataContainer;
		return true;
	}

	public BossChallengeEntryInfo _0024WUd(int p1)
	{
		return _0024Ldb._0024ZfD(p1);
	}

	public int _0024xUd()
	{
		int result = 0;
		DateTime dateTime = _0024Kdb._0024PUd();
		foreach (KeyValuePair<int, ConfigDataBossChallengeEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeEntryInfo())
		{
			ConfigDataBossChallengeEntryInfo value = item.Value;
			if (dateTime >= value.StartTime && dateTime < value.EndTime)
			{
				result = value.ID;
				break;
			}
		}
		return result;
	}

	public override void _0024XUd(bool p1, int p2, int p3, BattleResultStatInfo p4)
	{
		base._0024XUd(p1, p2, p3, p4);
		if (!p1 || p4 == null)
		{
			return;
		}
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(p2);
		int p5 = 0;
		int p6 = 0;
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId);
		HashSet<int> hashSet = null;
		_0024MNB(p4: (!configDataBossChallengeEntryInfo.IsChineseStyle()) ? new HashSet<int>(p4._0024Rfb(_0024Kdb._0024qkD())) : new HashSet<int>(), p1: configDataBossChallengeLevelInfo.EntryId, p2: configDataBossChallengeLevelInfo.NodeId, p3: p3, p5: out p5, p6: out p6);
		foreach (int completedAchievementId in p4.m_completedAchievementIds)
		{
			_0024ldb._0024YKd(completedAchievementId);
		}
		foreach (int gainedTreasureBoxId in p4.m_gainedTreasureBoxIds)
		{
			_0024ldb._0024bld(gainedTreasureBoxId);
		}
	}
}
