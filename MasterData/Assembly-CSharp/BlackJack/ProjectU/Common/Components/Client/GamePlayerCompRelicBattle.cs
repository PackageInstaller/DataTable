using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRelicBattle : GamePlayerCompRelicBattleBase, IGamePlayerCompRelicBattle, IGamePlayerCompRelicBattleBase, IGamePlayerComp, IGamePlayerRelicBattleBase, IGamePlayerRelicBattle, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IRelicBattleDataContainer _0024Ycb;

	private IGamePlayerCompBag _0024zcb;

	public GamePlayerCompRelicBattle(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ycb = _0024kPB()._0024nmd() as IRelicBattleDataContainer;
		_0024zcb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024tUd(int _1, int _1)
	{
		_0024ccc(_1, _1);
	}

	public void _0024TUd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024zcb._0024LOd(_1, GameFunctionType.GameFunctionType_RelicBattle);
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Ycb._0024Hye(_1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		if (relicBattleEntryInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return;
		}
		if (!_0024Ycb._0024Jye(_1, _1).FirstPass)
		{
			foreach (int lowDifficultyLevel in relicBattleEntryInfo.Config.GetLowDifficultyLevels(configDataRelicBattleLevelInfo))
			{
				if (!_0024Ycb._0024Jye(_1, lowDifficultyLevel).FirstPass)
				{
					_0024Ycb._0024Kye(_1, lowDifficultyLevel);
				}
			}
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024Ecc(_1, _1, _1.m_battleSceneId, _1, _1, _1);
		if (relicBattleLevelRecordInfo != null)
		{
			int num = relicBattleEntryInfo._0024fKb(relicBattleEntryInfo.Config.GetLevelIdsOfDiff2(configDataRelicBattleLevelInfo.Difficulty));
			if (num > relicBattleEntryInfo._0024gKb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024Ycb._0024Lye(_1, configDataRelicBattleLevelInfo.Difficulty, num);
			}
			if (relicBattleLevelRecordInfo.Damage > relicBattleEntryInfo._0024gKb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024Ycb._0024mye(_1, configDataRelicBattleLevelInfo.Difficulty, relicBattleLevelRecordInfo.Damage);
				if (configDataRelicBattleLevelInfo.Difficulty == relicBattleEntryInfo.Config.RankDifficulty)
				{
					_0024Ycb._0024Mye(_1, relicBattleLevelRecordInfo.RelicCharId);
				}
			}
			if (relicBattleLevelRecordInfo.SkillDamage > relicBattleEntryInfo._0024GKb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024Ycb._0024nye(_1, configDataRelicBattleLevelInfo.Difficulty, relicBattleLevelRecordInfo.SkillDamage);
				if (configDataRelicBattleLevelInfo.Difficulty == relicBattleEntryInfo.Config.RankDifficulty)
				{
					_0024Ycb._0024Nye(_1, relicBattleLevelRecordInfo.RelicCharId);
				}
			}
		}
		_0024fcc(_1, _1, _1.m_battleSceneId, _1, _1);
	}

	public void _0024uUd(int _1, int _1)
	{
		_0024Gcc(_1, _1);
	}

	public IEnumerable<RelicBattleEntryInfo> _0024UUd()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (RelicBattleEntryInfo item in _0024Ycb._0024hye())
		{
			if (dateTime >= item.EndTime)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<int> _0024vUd()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (RelicBattleEntryInfo item in _0024Ycb._0024hye())
		{
			if (item._0024EKb(dateTime))
			{
				yield return item.Id;
			}
		}
	}

	public int _0024VUd()
	{
		return _0024dcc();
	}

	public int _0024wUd()
	{
		return _0024Dcc();
	}

	public int _0024WUd()
	{
		return _0024ecc();
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return true;
	}

	public bool _0024nod(BattleType _1)
	{
		return false;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		return true;
	}
}
