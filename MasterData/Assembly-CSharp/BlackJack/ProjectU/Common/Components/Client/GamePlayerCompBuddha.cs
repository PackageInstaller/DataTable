using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBuddha : GamePlayerCompBuddhaBase, IGamePlayerCompBuddha, IGamePlayerCompBuddhaBase, IGamePlayerComp, IGamePlayerBuddhaBase, IGamePlayerBuddha
{
	private IBuddhaDataContainer _0024rCb;

	private IGamePlayerCompBattle _0024RCb;

	public GamePlayerCompBuddha(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024rCb = _0024fQB()._0024sqd() as IBuddhaDataContainer;
		_0024RCb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public void _0024Dud(int _1, bool _1, int _1)
	{
		if (_1 == 0)
		{
			BattleResultStatInfo battleResultStatInfo = _0024RCb._0024OTd();
			foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
			{
				_0024RCb._0024WJd(completedAchievementId);
			}
			foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
			{
				_0024RCb._0024zJd(gainedTreasureBoxId);
			}
			List<int> list = _0024rCb._0024Sue(_1);
			List<int> list2 = _0024rCb._0024Tue(_1);
			int num = _0024fNB(_1, list, list2);
			if (_0024rCb._0024rue(_1) < num)
			{
				_0024rCb._0024Que(_1, num);
			}
			_0024INB(_1, num);
			_0024LKD(_1, _1, battleResultStatInfo, num);
		}
		else
		{
			m_compBattleBase._0024pJd();
		}
	}

	public int _0024eud(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = null;
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo2 = null;
		foreach (ConfigDataBuddhaLevelGroupInfo dailyGroup in configDataBuddhaCityInfo.DailyGroups)
		{
			if (configDataBuddhaLevelGroupInfo == null || configDataBuddhaLevelGroupInfo.DelayDaysFromStart > dailyGroup.DelayDaysFromStart)
			{
				configDataBuddhaLevelGroupInfo = dailyGroup;
			}
			if (configDataBuddhaLevelGroupInfo2 == null || configDataBuddhaLevelGroupInfo2.DelayDaysFromStart < dailyGroup.DelayDaysFromStart)
			{
				configDataBuddhaLevelGroupInfo2 = dailyGroup;
			}
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024sKD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return configDataBuddhaLevelGroupInfo.ID;
		}
		if (iLBOperationalActivityBase._0024tIe(dateTime))
		{
			return _0024rCb._0024Xue(_1);
		}
		return -1;
	}

	public void _0024Eud(int _1)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024bNB(_1);
		BuddhaHighestInfo buddhaHighestInfo = _0024rCb._0024AUe(oldRegionCopyBattleType);
		if (_0024rCb._0024rue(_1) < buddhaHighestInfo.Difficulty)
		{
			_0024rCb._0024Que(_1, buddhaHighestInfo.Difficulty);
		}
		foreach (int item in _0024dNB(_1, buddhaHighestInfo.BattleAchievementIndexes))
		{
			if (!_0024RCb._0024wJd(item))
			{
				_0024RCb._0024WJd(item);
			}
		}
		foreach (int item2 in _0024DNB(_1, buddhaHighestInfo.MissionIndexes))
		{
			if (!m_compMissionBase._0024RxD(item2))
			{
				m_compMissionBase._0024pxD(item2, out var _);
			}
		}
	}
}
