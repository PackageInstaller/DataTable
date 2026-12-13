using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBossChallenge : GamePlayerCompBossChallengeBase, IGamePlayerCompBossChallenge, IGamePlayerCompBossChallengeBase, IGamePlayerComp, IGamePlayerBossChallengeBase, IGamePlayerBossChallenge
{
	private IGamePlayerCompBasicCtx _0024RAb;

	private IGamePlayerCompBattle _0024sAb;

	private IBossChallengeDataContainer _0024SAb;

	public GamePlayerCompBossChallenge(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024RAb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024sAb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024SAb = _0024kPB()._0024rLd() as IBossChallengeDataContainer;
		return true;
	}

	public BossChallengeEntryInfo _0024Qpd(int _1)
	{
		return _0024SAb._0024aZd(_1);
	}

	public int _0024rpd()
	{
		int result = 0;
		DateTime dateTime = _0024RAb._0024Jpd();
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

	public override void _0024Rpd(bool _1, int _1, int _1, BattleResultStatInfo _1)
	{
		base._0024Rpd(_1, _1, _1, _1);
		if (!_1 || _1 == null)
		{
			return;
		}
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(_1);
		int _2 = 0;
		int _3 = 0;
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId);
		HashSet<int> hashSet = null;
		hashSet = ((!configDataBossChallengeEntryInfo.IsChineseStyle()) ? new HashSet<int>(_1._0024kEb(_0024RAb._0024PeD())) : new HashSet<int>());
		_0024fmB(configDataBossChallengeLevelInfo.EntryId, configDataBossChallengeLevelInfo.NodeId, _1, hashSet, out _2, out _3);
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			_0024sAb._0024Ufd(completedAchievementId);
		}
		foreach (int gainedTreasureBoxId in _1.m_gainedTreasureBoxIds)
		{
			_0024sAb._0024xfd(gainedTreasureBoxId);
		}
	}
}
