using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBossChallengeEx : GamePlayerCompBossChallengeExBase, IGamePlayerCompBossChallengeEx, IGamePlayerCompBossChallengeExBase, IGamePlayerComp, IGamePlayerBossChallengeExBase, IGamePlayerBossChallengeEx
{
	private IBossChallengeExDataContainer _0024mdb;

	private IGamePlayerCompBattle _0024Mdb;

	private IGamePlayerCompBasicCtx _0024ndb;

	public GamePlayerCompBossChallengeEx(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ndb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024Mdb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024mdb = _0024NrB()._0024ARd() as IBossChallengeExDataContainer;
		return true;
	}

	public int _0024yUd()
	{
		int result = 0;
		DateTime dateTime = _0024ndb._0024PUd();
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

	public void _0024YUd(int p1, bool p2, bool p3, List<int> p4)
	{
		_0024qNB(p1, p2, p3, p4);
	}

	public void _0024zUd(int p1)
	{
		_0024QNB(p1);
	}

	public override void _0024ZUd(bool p1, int p2, bool p3, BattleResultStatInfo p4)
	{
		base._0024ZUd(p1, p2, p3, p4);
		if (!p1 || p4 == null)
		{
			return;
		}
		foreach (int completedAchievementId in p4.m_completedAchievementIds)
		{
			_0024Mdb._0024YKd(completedAchievementId);
		}
		foreach (int gainedTreasureBoxId in p4.m_gainedTreasureBoxIds)
		{
			_0024Mdb._0024bld(gainedTreasureBoxId);
		}
	}
}
