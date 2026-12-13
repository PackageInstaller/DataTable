using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompOldRegion : GamePlayerCompOldRegionBase, IGamePlayerCompOldRegion, IGamePlayerCompOldRegionBase, IGamePlayerComp, IGamePlayerOldRegionBase, IGamePlayerOldRegion, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBasicCtx _0024wDb;

	private IOldRegionDataContainer _0024WDb;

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
		_0024wDb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024WDb = _0024fQB()._0024Rqd() as IOldRegionDataContainer;
		return true;
	}

	public IEnumerable<int> _0024oyd()
	{
		return _0024WDb._0024rED();
	}

	public int? _0024Oyd()
	{
		DateTime dateTime = _0024wDb._0024NTd();
		foreach (KeyValuePair<int, ConfigDataOldRegionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionInfo())
		{
			if (item.Value.IsOpening(dateTime))
			{
				return item.Key;
			}
		}
		if (m_compChasmBase._0024zud())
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

	public void _0024pyd(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 && _1 != null)
		{
			if (_1.m_completedAchievementIds != null && _1.m_completedAchievementIds.Count > 0)
			{
				foreach (int completedAchievementId in _1.m_completedAchievementIds)
				{
					m_compBattleBase._0024WJd(completedAchievementId);
				}
			}
			if (_1.m_gainedTreasureBoxIds != null && _1.m_gainedTreasureBoxIds.Count > 0)
			{
				foreach (int gainedTreasureBoxId in _1.m_gainedTreasureBoxIds)
				{
					m_compBattleBase._0024zJd(gainedTreasureBoxId);
				}
			}
		}
		_0024Pae(_1, _1, _1, _1, _1, _1);
	}

	public void _0024Pyd(int _1, bool _1, List<int> _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo != null)
		{
			bool flag = !_0024Nae(_1);
			_0024Ddc(configDataOldRegionLevelInfo, OldRegionCopyType.OldRegionCopyType_Team, GameFunctionType.GameFunctionType_OldRegionTeamBattle, _1, flag, _1);
			if (_1 & flag)
			{
				_0024WDb._0024yCE(_1, 0);
			}
		}
	}

	public void _0024qyd(int _1)
	{
		bool flag = !_0024Nae(_1);
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024Edc(_1);
		OldRegionHighestInfo oldRegionHighestInfo = _0024WDb._0024adE(oldRegionCopyBattleType);
		foreach (int item in _0024gdc(_1, oldRegionHighestInfo.BattleAchievementIndexes))
		{
			if (!m_compBattleBase._0024wJd(item))
			{
				m_compBattleBase._0024WJd(item);
			}
		}
		_0024edc(_1, flag, oldRegionHighestInfo.Score);
	}

	public bool _0024Qyd(int _1, out int _1, out string _1)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null)
		{
			_1 = 7900;
			_1 = $"{_1} OldRegionLevelIdNotExists, levelId {_1}";
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024Edc(_1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			_1 = 7907;
			_1 = $"{_1} OldRegionSweepCopyBattleTypeInvalid, levelId {_1}";
			return false;
		}
		OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024adE(oldRegionCopyBattleType);
		if (oldRegionHighestInfo == null)
		{
			_1 = 7908;
			_1 = $"{_1} OldRegionSweepHighestInfoNotExist, levelId {_1}";
			return false;
		}
		bool flag = _0024Nae(_1);
		bool flag2 = _0024Gdc(_1, oldRegionHighestInfo.BattleAchievementIndexes);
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

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024rSd(BattleType _1)
	{
		return true;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
		if (_1 == BattleType.BattleType_OldRegionTeam)
		{
			_1 = true;
			int num = m_compBattleBase._0024IJd(0);
			_0024Pyd(num, _1, _1);
		}
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		return true;
	}
}
