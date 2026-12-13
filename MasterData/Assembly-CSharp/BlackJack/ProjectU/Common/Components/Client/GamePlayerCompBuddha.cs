using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBuddha : GamePlayerCompBuddhaBase, IGamePlayerCompBuddha, IGamePlayerCompBuddhaBase, IGamePlayerComp, IGamePlayerBuddhaBase, IGamePlayerBuddha
{
	private IBuddhaDataContainer _0024VAb;

	private IGamePlayerCompBattle _0024wAb;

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
		_0024VAb = _0024kPB()._0024pLd() as IBuddhaDataContainer;
		_0024wAb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public void _0024Zpd(int _1, bool _1, int _1)
	{
		if (_1 == 0)
		{
			BattleResultStatInfo battleResultStatInfo = _0024wAb._0024Kpd();
			foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
			{
				_0024wAb._0024Ufd(completedAchievementId);
			}
			foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
			{
				_0024wAb._0024xfd(gainedTreasureBoxId);
			}
			List<int> list = _0024VAb._0024YNe(_1);
			List<int> list2 = _0024VAb._0024ZNe(_1);
			int num = _0024gMB(_1, list, list2);
			if (_0024VAb._0024xNe(_1) < num)
			{
				_0024VAb._0024WNe(_1, num);
			}
			_0024JMB(_1, num);
			_0024nFD(_1, _1, battleResultStatInfo, num);
		}
		else
		{
			m_compBattleBase._0024nfd();
		}
	}

	public int _0024aPd(int _1)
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
		DateTime dateTime = m_compBasicBase._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024TFD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return configDataBuddhaLevelGroupInfo.ID;
		}
		if (iLBOperationalActivityBase._0024hCe(dateTime))
		{
			return _0024VAb._0024Doe(_1);
		}
		return -1;
	}

	public void _0024APd(int _1)
	{
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024cMB(_1);
		BuddhaHighestInfo buddhaHighestInfo = _0024VAb._0024Goe(oldRegionCopyBattleType);
		if (_0024VAb._0024xNe(_1) < buddhaHighestInfo.Difficulty)
		{
			_0024VAb._0024WNe(_1, buddhaHighestInfo.Difficulty);
		}
		foreach (int item in _0024eMB(_1, buddhaHighestInfo.BattleAchievementIndexes))
		{
			if (!_0024wAb._0024ufd(item))
			{
				_0024wAb._0024Ufd(item);
			}
		}
		foreach (int item2 in _0024EMB(_1, buddhaHighestInfo.MissionIndexes))
		{
			if (!m_compMissionBase._0024asD(item2))
			{
				m_compMissionBase._0024XRD(item2, out var _);
			}
		}
	}
}
