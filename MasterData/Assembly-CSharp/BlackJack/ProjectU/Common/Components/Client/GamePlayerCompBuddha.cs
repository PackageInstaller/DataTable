using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBuddha : GamePlayerCompBuddhaBase, IGamePlayerCompBuddha, IGamePlayerCompBuddhaBase, IGamePlayerComp, IGamePlayerBuddhaBase, IGamePlayerBuddha
{
	private IBuddhaDataContainer _0024Odb;

	private IGamePlayerCompBattle _0024pdb;

	public GamePlayerCompBuddha(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Odb = _0024NrB()._0024urd() as IBuddhaDataContainer;
		_0024pdb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public void _0024Fvd(int p1, bool p2, int p3)
	{
		if (p1 == 0)
		{
			BattleResultStatInfo battleResultStatInfo = _0024pdb._0024QUd();
			foreach (int completedAchievementId in battleResultStatInfo.m_completedAchievementIds)
			{
				_0024pdb._0024YKd(completedAchievementId);
			}
			foreach (int gainedTreasureBoxId in battleResultStatInfo.m_gainedTreasureBoxIds)
			{
				_0024pdb._0024bld(gainedTreasureBoxId);
			}
			List<int> p4 = _0024Odb._0024HVe(p3);
			List<int> p5 = _0024Odb._0024IVe(p3);
			int num = _0024NoB(p3, p4, p5);
			if (_0024Odb._0024gVe(p3) < num)
			{
				_0024Odb._0024FVe(p3, num);
			}
			_0024roB(p3, num);
			_0024NLD(p3, p2, battleResultStatInfo, num);
		}
		else
		{
			m_compBattleBase._0024rKd();
		}
	}

	public int _0024gvd(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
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
		DateTime p2 = m_compBasicBase._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024uLD(p1);
		if (iLBOperationalActivityBase == null)
		{
			return configDataBuddhaLevelGroupInfo.ID;
		}
		if (iLBOperationalActivityBase._0024ike(p2))
		{
			return _0024Odb._0024MVe(p1);
		}
		return -1;
	}

	public void _0024Gvd(int p1)
	{
		OldRegionCopyBattleType p2 = _0024JoB(p1);
		BuddhaHighestInfo buddhaHighestInfo = _0024Odb._0024PVe(p2);
		if (_0024Odb._0024gVe(p1) < buddhaHighestInfo.Difficulty)
		{
			_0024Odb._0024FVe(p1, buddhaHighestInfo.Difficulty);
		}
		foreach (int item in _0024LoB(p1, buddhaHighestInfo.BattleAchievementIndexes))
		{
			if (!_0024pdb._0024yKd(item))
			{
				_0024pdb._0024YKd(item);
			}
		}
		foreach (int item2 in _0024moB(p1, buddhaHighestInfo.MissionIndexes))
		{
			if (!m_compMissionBase._0024TyD(item2))
			{
				m_compMissionBase._0024ryD(item2, out var _);
			}
		}
	}
}
