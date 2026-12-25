using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompOldRegion : GamePlayerCompOldRegionBase, IGamePlayerCompOldRegion, IGamePlayerCompOldRegionBase, IGamePlayerComp, IGamePlayerOldRegionBase, IGamePlayerOldRegion, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBasicCtx _0024Teb;

	private IOldRegionDataContainer _0024ueb;

	public GamePlayerCompOldRegion(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Teb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024ueb = _0024NrB()._0024Trd() as IOldRegionDataContainer;
		return true;
	}

	public IEnumerable<int> _0024qzd()
	{
		return _0024ueb._0024tFD();
	}

	public int? _0024Qzd()
	{
		DateTime dateTime = _0024Teb._0024PUd();
		foreach (KeyValuePair<int, ConfigDataOldRegionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionInfo())
		{
			if (item.Value.IsOpening(dateTime))
			{
				return item.Key;
			}
		}
		if (m_compChasmBase._0024bVd())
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

	public void _0024rzd(bool p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		if (p1 && p6 != null)
		{
			if (p6.m_completedAchievementIds != null && p6.m_completedAchievementIds.Count > 0)
			{
				foreach (int completedAchievementId in p6.m_completedAchievementIds)
				{
					m_compBattleBase._0024YKd(completedAchievementId);
				}
			}
			if (p6.m_gainedTreasureBoxIds != null && p6.m_gainedTreasureBoxIds.Count > 0)
			{
				foreach (int gainedTreasureBoxId in p6.m_gainedTreasureBoxIds)
				{
					m_compBattleBase._0024bld(gainedTreasureBoxId);
				}
			}
		}
		_0024Rbe(p1, p2, p3, p4, p5, p6);
	}

	public void _0024Rzd(int p1, bool p2, List<int> p3)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		if (configDataOldRegionLevelInfo != null)
		{
			bool flag = !_0024Pbe(p1);
			_0024RDc(configDataOldRegionLevelInfo, OldRegionCopyType.OldRegionCopyType_Team, GameFunctionType.GameFunctionType_OldRegionTeamBattle, p2, flag, p3);
			if (p2 & flag)
			{
				_0024ueb._0024OeE(p1, 0);
			}
		}
	}

	public void _0024szd(int p1)
	{
		bool p2 = !_0024Pbe(p1);
		OldRegionCopyBattleType p3 = _0024SDc(p1);
		OldRegionHighestInfo oldRegionHighestInfo = _0024ueb._0024QeE(p3);
		foreach (int item in _0024uDc(p1, oldRegionHighestInfo.BattleAchievementIndexes))
		{
			if (!m_compBattleBase._0024yKd(item))
			{
				m_compBattleBase._0024YKd(item);
			}
		}
		_0024sDc(p1, p2, oldRegionHighestInfo.Score);
	}

	public bool _0024Szd(int p1, out int p2, out string p3)
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		if (configDataOldRegionLevelInfo == null)
		{
			p2 = 7900;
			p3 = $"{p2} OldRegionLevelIdNotExists, levelId {p1}";
			return false;
		}
		OldRegionCopyBattleType oldRegionCopyBattleType = _0024SDc(p1);
		if (oldRegionCopyBattleType == OldRegionCopyBattleType.OldRegionCopyBattleType_None)
		{
			p2 = 7907;
			p3 = $"{p2} OldRegionSweepCopyBattleTypeInvalid, levelId {p1}";
			return false;
		}
		OldRegionHighestInfo oldRegionHighestInfo = m_dcBase._0024QeE(oldRegionCopyBattleType);
		if (oldRegionHighestInfo == null)
		{
			p2 = 7908;
			p3 = $"{p2} OldRegionSweepHighestInfoNotExist, levelId {p1}";
			return false;
		}
		bool flag = _0024Pbe(p1);
		bool flag2 = _0024UDc(p1, oldRegionHighestInfo.BattleAchievementIndexes);
		if ((flag && (configDataOldRegionLevelInfo.EnergySuccess == 0 || configDataOldRegionLevelInfo.DropId == 0)) & flag2)
		{
			p2 = 7909;
			p3 = $"{p2} OldRegionSweepHighestInfoSweepRewardNotExit, levelId {p1}, isPass {flag}, dropId {configDataOldRegionLevelInfo.DropId}, energy {configDataOldRegionLevelInfo.EnergySuccess}, isAchievementAllCompleted {flag2}";
			return false;
		}
		p2 = 0;
		p3 = $"{p2} OK, levelId {p1}, isPass {flag}, dropId {configDataOldRegionLevelInfo.DropId}, energy {configDataOldRegionLevelInfo.EnergySuccess}, isAchievementAllCompleted {flag2}";
		return true;
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return true;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
		if (p1 == BattleType.BattleType_OldRegionTeam)
		{
			p3 = true;
			int p5 = m_compBattleBase._0024KKd(0);
			_0024Rzd(p5, p2, p4);
		}
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}
}
