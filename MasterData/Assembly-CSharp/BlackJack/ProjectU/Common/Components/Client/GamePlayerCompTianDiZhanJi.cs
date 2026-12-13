using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTianDiZhanJi : GamePlayerCompTianDiZhanJiBase, IGamePlayerCompTianDiZhanJi, IGamePlayerCompTianDiZhanJiBase, IGamePlayerComp, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiZhanJi
{
	private IGamePlayerCompBasicCtx _0024BFb;

	private IGamePlayerCompOperationalActivity _0024cFb;

	private ITianDiZhanJiDataContainer _0024CFb;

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
		_0024BFb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024cFb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024CFb = _0024fQB()._0024BQd() as ITianDiZhanJiDataContainer;
		return true;
	}

	public int _0024NdD()
	{
		_0024BFb._0024NTd();
		foreach (KeyValuePair<int, ConfigDataTianDiZhanJiEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTianDiZhanJiEntryInfo())
		{
			if (_0024cFb._0024wYD(item.Value.ActivityID, ActivtyOpenLimitFlag.RewardEnd) != null)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void _0024odD(int _1, int _1, IEnumerable<int> _1)
	{
		_0024pNc(_1, _1, _1);
	}

	public void _0024OdD(bool _1, TianDiZhanJiChallengeLevelInfo _1, BattleResultStatInfo _1)
	{
		bool flag = _0024tNc(_1.Id);
		if (_1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1.Id).ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
			{
				_0024TNc(_1);
			}
			else
			{
				_0024CFb._0024RJE(_1);
			}
		}
		_0024qNc(_1, _1.Id, flag, _1);
	}

	public void _0024pdD(int _1)
	{
		_0024PNc(_1);
	}

	public int _0024PdD(TianDiZhanJiChallengeLevelInfo _1)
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
