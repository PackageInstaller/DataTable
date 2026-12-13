using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTianDiZhanJi : GamePlayerCompTianDiZhanJiBase, IGamePlayerCompTianDiZhanJi, IGamePlayerCompTianDiZhanJiBase, IGamePlayerComp, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiZhanJi
{
	private IGamePlayerCompBasicCtx _0024fDb;

	private IGamePlayerCompOperationalActivity _0024FDb;

	private ITianDiZhanJiDataContainer _0024gDb;

	public GamePlayerCompTianDiZhanJi(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024fDb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024FDb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024gDb = _0024kPB()._0024YLd() as ITianDiZhanJiDataContainer;
		return true;
	}

	public int _0024DYd()
	{
		_0024fDb._0024Jpd();
		foreach (KeyValuePair<int, ConfigDataTianDiZhanJiEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTianDiZhanJiEntryInfo())
		{
			if (_0024FDb._0024ETD(item.Value.ActivityID, ActivtyOpenLimitFlag.RewardEnd) != null)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void _0024eYd(int _1, int _1, IEnumerable<int> _1)
	{
		_0024Plc(_1, _1, _1);
	}

	public void _0024EYd(bool _1, TianDiZhanJiChallengeLevelInfo _1, BattleResultStatInfo _1)
	{
		bool flag = _0024Tlc(_1.Id);
		if (_1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1.Id).ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
			{
				_0024ulc(_1);
			}
			else
			{
				_0024gDb._0024jdE(_1);
			}
		}
		_0024Qlc(_1, _1.Id, flag, _1);
	}

	public void _0024fYd(int _1)
	{
		_0024qlc(_1);
	}

	public int _0024FYd(TianDiZhanJiChallengeLevelInfo _1)
	{
		int num = 0;
		ConfigDataTianDiZhanJiLevelScoreInfo configDataTianDiZhanJiLevelScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(_1.BattleSceneLevel);
		if (configDataTianDiZhanJiLevelScoreInfo != null)
		{
			num += configDataTianDiZhanJiLevelScoreInfo.ScoreMulti;
		}
		foreach (int affixId in _1.AffixIds)
		{
			ConfigDataTianDiZhanJiAffixScoreInfo configDataTianDiZhanJiAffixScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(affixId);
			if (configDataTianDiZhanJiAffixScoreInfo != null)
			{
				num += configDataTianDiZhanJiAffixScoreInfo.ScoreMulti;
			}
		}
		return num;
	}
}
