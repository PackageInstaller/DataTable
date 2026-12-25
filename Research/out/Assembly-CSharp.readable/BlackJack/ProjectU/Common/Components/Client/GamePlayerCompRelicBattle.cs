using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRelicBattle : GamePlayerCompRelicBattleBase, IGamePlayerCompRelicBattle, IGamePlayerCompRelicBattleBase, IGamePlayerComp, IGamePlayerRelicBattleBase, IGamePlayerRelicBattle, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IRelicBattleDataContainer _0024SEb;

	private IGamePlayerCompBag _0024tEb;

	public GamePlayerCompRelicBattle(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024SEb = _0024NrB()._0024sRd() as IRelicBattleDataContainer;
		_0024tEb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024fAD(int p1, int p2)
	{
		_0024Pfc(p1, p2);
	}

	public void _0024FAD(int p1, int p2, List<int> p3, List<BagItem> p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		if (p4 != null && p4.Count > 0)
		{
			_0024tEb._0024Rud(p4, GameFunctionType.GameFunctionType_RelicBattle);
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024SEb._0024GgE(p1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
		if (relicBattleEntryInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return;
		}
		if (!_0024SEb._0024IgE(p1, p2).FirstPass)
		{
			foreach (int lowDifficultyLevel in relicBattleEntryInfo.Config.GetLowDifficultyLevels(configDataRelicBattleLevelInfo))
			{
				if (!_0024SEb._0024IgE(p1, lowDifficultyLevel).FirstPass)
				{
					_0024SEb._0024JgE(p1, lowDifficultyLevel);
				}
			}
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024sfc(p1, p2, p5.m_battleSceneId, p3, p5, p6);
		if (relicBattleLevelRecordInfo != null)
		{
			int num = relicBattleEntryInfo._0024Olb(relicBattleEntryInfo.Config.GetLevelIdsOfDiff2(configDataRelicBattleLevelInfo.Difficulty));
			if (num > relicBattleEntryInfo._0024Plb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024SEb._0024KgE(p1, configDataRelicBattleLevelInfo.Difficulty, num);
			}
			if (relicBattleLevelRecordInfo.Damage > relicBattleEntryInfo._0024Plb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024SEb._0024lgE(p1, configDataRelicBattleLevelInfo.Difficulty, relicBattleLevelRecordInfo.Damage);
				if (configDataRelicBattleLevelInfo.Difficulty == relicBattleEntryInfo.Config.RankDifficulty)
				{
					_0024SEb._0024LgE(p1, relicBattleLevelRecordInfo.RelicCharId);
				}
			}
			if (relicBattleLevelRecordInfo.SkillDamage > relicBattleEntryInfo._0024qlb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024SEb._0024mgE(p1, configDataRelicBattleLevelInfo.Difficulty, relicBattleLevelRecordInfo.SkillDamage);
				if (configDataRelicBattleLevelInfo.Difficulty == relicBattleEntryInfo.Config.RankDifficulty)
				{
					_0024SEb._0024MgE(p1, relicBattleLevelRecordInfo.RelicCharId);
				}
			}
		}
		_0024Sfc(p1, p2, p5.m_battleSceneId, p5, p6);
	}

	public void _0024gAD(int p1, int p2)
	{
		_0024ufc(p1, p2);
	}

	public IEnumerable<RelicBattleEntryInfo> _0024GAD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (RelicBattleEntryInfo item in _0024SEb._0024ggE())
		{
			if (dateTime >= item.EndTime)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<int> _0024hAD()
	{
		DateTime p = m_compBasicCtxBase._0024PUd();
		foreach (RelicBattleEntryInfo item in _0024SEb._0024ggE())
		{
			if (item._0024olb(p))
			{
				yield return item.Id;
			}
		}
	}

	public int _0024HAD()
	{
		return _0024Qfc();
	}

	public int _0024iAD()
	{
		return _0024rfc();
	}

	public int _0024IAD()
	{
		return _0024Rfc();
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return true;
	}

	public bool _0024tTd(BattleType p1)
	{
		return false;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}
}
