using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBossChallengeEx : GamePlayerCompBossChallengeExBase, IGamePlayerCompBossChallengeEx, IGamePlayerCompBossChallengeExBase, IGamePlayerComp, IGamePlayerBossChallengeExBase, IGamePlayerBossChallengeEx
{
	private IBossChallengeExDataContainer _0024OCb;

	private IGamePlayerCompBattle _0024pCb;

	private IGamePlayerCompBasicCtx _0024PCb;

	public GamePlayerCompBossChallengeEx(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024PCb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024pCb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024OCb = _0024fQB()._0024Yqd() as IBossChallengeExDataContainer;
		return true;
	}

	public int _0024wTd()
	{
		int result = 0;
		DateTime dateTime = _0024PCb._0024NTd();
		foreach (KeyValuePair<int, ConfigDataBossChallengeExEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeExEntryInfo())
		{
			ConfigDataBossChallengeExEntryInfo value = item.Value;
			if (dateTime >= value.StartTime && dateTime < value.AwardAcceptEndTime)
			{
				result = value.ID;
				break;
			}
		}
		return result;
	}

	public void _0024WTd(int _1, bool _1, bool _1, List<int> _1)
	{
		_0024HnB(_1, _1, _1, _1);
	}

	public void _0024xTd(int _1)
	{
		_0024inB(_1);
	}

	public override void _0024XTd(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		base._0024XTd(_1, _1, _1, _1);
		if (!_1 || _1 == null)
		{
			return;
		}
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			_0024pCb._0024WJd(completedAchievementId);
		}
		foreach (int gainedTreasureBoxId in _1.m_gainedTreasureBoxIds)
		{
			_0024pCb._0024zJd(gainedTreasureBoxId);
		}
	}
}
