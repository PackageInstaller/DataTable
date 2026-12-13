using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBossChallenge : GamePlayerCompBossChallengeBase, IGamePlayerCompBossChallenge, IGamePlayerCompBossChallengeBase, IGamePlayerComp, IGamePlayerBossChallengeBase, IGamePlayerBossChallenge
{
	private IGamePlayerCompBasicCtx _0024nCb;

	private IGamePlayerCompBattle _0024NCb;

	private IBossChallengeDataContainer _0024oCb;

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
		_0024nCb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024NCb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024oCb = _0024fQB()._0024uqd() as IBossChallengeDataContainer;
		return true;
	}

	public BossChallengeEntryInfo _0024UTd(int _1)
	{
		return _0024oCb._0024XeD(_1);
	}

	public int _0024vTd()
	{
		int result = 0;
		DateTime dateTime = _0024nCb._0024NTd();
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

	public override void _0024VTd(bool _1, int _1, int _1, BattleResultStatInfo _1)
	{
		base._0024VTd(_1, _1, _1, _1);
		if (!_1 || _1 == null)
		{
			return;
		}
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(_1);
		int _2 = 0;
		int _3 = 0;
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId);
		HashSet<int> hashSet = null;
		hashSet = ((!configDataBossChallengeEntryInfo.IsChineseStyle()) ? new HashSet<int>(_1._0024LEb(_0024nCb._0024ojD())) : new HashSet<int>());
		_0024enB(configDataBossChallengeLevelInfo.EntryId, configDataBossChallengeLevelInfo.NodeId, _1, hashSet, out _2, out _3);
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			_0024NCb._0024WJd(completedAchievementId);
		}
		foreach (int gainedTreasureBoxId in _1.m_gainedTreasureBoxIds)
		{
			_0024NCb._0024zJd(gainedTreasureBoxId);
		}
	}
}
