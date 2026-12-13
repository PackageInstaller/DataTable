using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRelicBattle : GamePlayerCompRelicBattleBase, IGamePlayerCompRelicBattle, IGamePlayerCompRelicBattleBase, IGamePlayerComp, IGamePlayerRelicBattleBase, IGamePlayerRelicBattle, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IRelicBattleDataContainer _0024veb;

	private IGamePlayerCompBag _0024Veb;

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
		_0024veb = _0024fQB()._0024qQd() as IRelicBattleDataContainer;
		_0024Veb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024dZd(int _1, int _1)
	{
		_0024BEc(_1, _1);
	}

	public void _0024DZd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024Veb._0024Ptd(_1, GameFunctionType.GameFunctionType_RelicBattle);
		}
		RelicBattleEntryInfo relicBattleEntryInfo = _0024veb._0024qEE(_1);
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		if (relicBattleEntryInfo == null || configDataRelicBattleLevelInfo == null)
		{
			return;
		}
		if (!_0024veb._0024sEE(_1, _1).FirstPass)
		{
			foreach (int lowDifficultyLevel in relicBattleEntryInfo.Config.GetLowDifficultyLevels(configDataRelicBattleLevelInfo))
			{
				if (!_0024veb._0024sEE(_1, lowDifficultyLevel).FirstPass)
				{
					_0024veb._0024tEE(_1, lowDifficultyLevel);
				}
			}
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024eEc(_1, _1, _1.m_battleSceneId, _1, _1, _1);
		if (relicBattleLevelRecordInfo != null)
		{
			int num = relicBattleEntryInfo._0024IKb(relicBattleEntryInfo.Config.GetLevelIdsOfDiff2(configDataRelicBattleLevelInfo.Difficulty));
			if (num > relicBattleEntryInfo._0024JKb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024veb._0024uEE(_1, configDataRelicBattleLevelInfo.Difficulty, num);
			}
			if (relicBattleLevelRecordInfo.Damage > relicBattleEntryInfo._0024JKb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024veb._0024UEE(_1, configDataRelicBattleLevelInfo.Difficulty, relicBattleLevelRecordInfo.Damage);
				if (configDataRelicBattleLevelInfo.Difficulty == relicBattleEntryInfo.Config.RankDifficulty)
				{
					_0024veb._0024vEE(_1, relicBattleLevelRecordInfo.RelicCharId);
				}
			}
			if (relicBattleLevelRecordInfo.SkillDamage > relicBattleEntryInfo._0024kKb(configDataRelicBattleLevelInfo.Difficulty))
			{
				_0024veb._0024VEE(_1, configDataRelicBattleLevelInfo.Difficulty, relicBattleLevelRecordInfo.SkillDamage);
				if (configDataRelicBattleLevelInfo.Difficulty == relicBattleEntryInfo.Config.RankDifficulty)
				{
					_0024veb._0024wEE(_1, relicBattleLevelRecordInfo.RelicCharId);
				}
			}
		}
		_0024EEc(_1, _1, _1.m_battleSceneId, _1, _1);
	}

	public void _0024eZd(int _1, int _1)
	{
		_0024gEc(_1, _1);
	}

	public IEnumerable<RelicBattleEntryInfo> _0024EZd()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (RelicBattleEntryInfo item in _0024veb._0024PEE())
		{
			if (dateTime >= item.EndTime)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<int> _0024fZd()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (RelicBattleEntryInfo item in _0024veb._0024PEE())
		{
			if (item._0024iKb(dateTime))
			{
				yield return item.Id;
			}
		}
	}

	public int _0024FZd()
	{
		return _0024CEc();
	}

	public int _0024gZd()
	{
		return _0024dEc();
	}

	public int _0024GZd()
	{
		return _0024DEc();
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return true;
	}

	public bool _0024rSd(BattleType _1)
	{
		return false;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		return true;
	}
}
