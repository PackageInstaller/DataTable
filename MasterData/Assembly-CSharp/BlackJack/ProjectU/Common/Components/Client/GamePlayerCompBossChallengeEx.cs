using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBossChallengeEx : GamePlayerCompBossChallengeExBase, IGamePlayerCompBossChallengeEx, IGamePlayerCompBossChallengeExBase, IGamePlayerComp, IGamePlayerBossChallengeExBase, IGamePlayerBossChallengeEx
{
	private IBossChallengeExDataContainer _0024tAb;

	private IGamePlayerCompBattle _0024TAb;

	private IGamePlayerCompBasicCtx _0024uAb;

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
		_0024uAb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024TAb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024tAb = _0024kPB()._0024VLd() as IBossChallengeExDataContainer;
		return true;
	}

	public int _0024spd()
	{
		int result = 0;
		DateTime dateTime = _0024uAb._0024Jpd();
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

	public void _0024Spd(int _1, bool _1, bool _1, List<int> _1)
	{
		_0024ImB(_1, _1, _1, _1);
	}

	public void _0024tpd(int _1)
	{
		_0024jmB(_1);
	}

	public override void _0024Tpd(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		base._0024Tpd(_1, _1, _1, _1);
		if (!_1 || _1 == null)
		{
			return;
		}
		foreach (int completedAchievementId in _1.m_completedAchievementIds)
		{
			_0024TAb._0024Ufd(completedAchievementId);
		}
		foreach (int gainedTreasureBoxId in _1.m_gainedTreasureBoxIds)
		{
			_0024TAb._0024xfd(gainedTreasureBoxId);
		}
	}
}
