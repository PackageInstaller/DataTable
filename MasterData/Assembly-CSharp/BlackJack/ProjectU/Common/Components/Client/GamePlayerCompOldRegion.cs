using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompOldRegion : GamePlayerCompOldRegionBase, IGamePlayerCompOldRegion, IGamePlayerCompOldRegionBase, IGamePlayerComp, IGamePlayerOldRegionBase, IGamePlayerOldRegion, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBasicCtx _0024ZBb;

	private IOldRegionDataContainer _0024acb;

	public GamePlayerCompOldRegion(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ZBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024acb = _0024kPB()._0024OLd() as IOldRegionDataContainer;
		return true;
	}

	public IEnumerable<int> _0024eTd()
	{
		return _0024acb._0024TZd();
	}

	public int? _0024ETd()
	{
		DateTime dateTime = _0024ZBb._0024Jpd();
		foreach (KeyValuePair<int, ConfigDataOldRegionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionInfo())
		{
			if (item.Value.IsOpening(dateTime))
			{
				return item.Key;
			}
		}
		if (m_compChasmBase._0024vPd())
		{
			foreach (KeyValuePair<int, ConfigDataOldRegionInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataOldRegionInfo())
			{
				ConfigDataOldRegionInfo value = item2.Value;
				if (value.BeginDateTime >= dateTime || value.IsOpening(dateTime))
				{
					return value.ID;
				}
			}
		}
		return null;
	}

	public void _0024fTd(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 && _1 != null)
		{
			if (_1.m_completedAchievementIds != null && _1.m_completedAchievementIds.Count > 0)
			{
				foreach (int completedAchievementId in _1.m_completedAchievementIds)
				{
					m_compBattleBase._0024Ufd(completedAchievementId);
				}
			}
			if (_1.m_gainedTreasureBoxIds != null && _1.m_gainedTreasureBoxIds.Count > 0)
			{
				foreach (int gainedTreasureBoxId in _1.m_gainedTreasureBoxIds)
				{
					m_compBattleBase._0024xfd(gainedTreasureBoxId);
				}
			}
		}
		_0024yUD(_1, _1, _1, _1, _1, _1);
	}

	public void _0024FTd(int _1, bool _1, List<int> _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo != null)
		{
			bool flag = !_0024wUD(_1);
			_0024eAc(configDataOldRegionLevelInfo, OldRegionCopyType.OldRegionCopyType_Team, GameFunctionType.GameFunctionType_OldRegionTeamBattle, _1, flag, _1);
			if (_1 & flag)
			{
				_0024acb._0024Pwe(_1, 0);
			}
		}
	}

	public void _0024gTd(int _1)
	{
		bool flag = !_0024wUD(_1);
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024fAc(_1);
		OldRegionHighestInfo oldRegionHighestInfo = _0024acb._0024Rwe(oldRegionCopyBattleType);
		foreach (int item in _0024GAc(_1, oldRegionHighestInfo.BattleAchievementIndexes))
		{
			if (!m_compBattleBase._0024ufd(item))
			{
				m_compBattleBase._0024Ufd(item);
			}
		}
		_0024EAc(_1, flag, oldRegionHighestInfo.Score);
	}

	public bool _0024GTd(int _1, out int _1, out string _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null)
		{
			_1 = 7900;
			_1 = $"{_1} OldRegionLevelIdNotExists, levelId {_1}";
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024fAc(_1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			_1 = 7907;
			_1 = $"{_1} OldRegionSweepCopyBattleTypeInvalid, levelId {_1}";
			return false;
		}
		OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024Rwe(oldRegionCopyBattleType);
		if (oldRegionHighestInfo == null)
		{
			_1 = 7908;
			_1 = $"{_1} OldRegionSweepHighestInfoNotExist, levelId {_1}";
			return false;
		}
		bool flag = _0024wUD(_1);
		bool flag2 = _0024hAc(_1, oldRegionHighestInfo.BattleAchievementIndexes);
		if ((flag && (configDataOldRegionLevelInfo.EnergySuccess == 0 || configDataOldRegionLevelInfo.DropId == 0)) & flag2)
		{
			_1 = 7909;
			_1 = $"{_1} OldRegionSweepHighestInfoSweepRewardNotExit, levelId {_1}, isPass {flag}, dropId {configDataOldRegionLevelInfo.DropId}, energy {configDataOldRegionLevelInfo.EnergySuccess}, isAchievementAllCompleted {flag2}";
			return false;
		}
		_1 = 0;
		_1 = $"{_1} OK, levelId {_1}, isPass {flag}, dropId {configDataOldRegionLevelInfo.DropId}, energy {configDataOldRegionLevelInfo.EnergySuccess}, isAchievementAllCompleted {flag2}";
		return true;
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return true;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
		if (_1 == BattleType.BattleType_OldRegionTeam)
		{
			_1 = true;
			int num = m_compBattleBase._0024Gfd(0);
			_0024FTd(num, _1, _1);
		}
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		return true;
	}
}
