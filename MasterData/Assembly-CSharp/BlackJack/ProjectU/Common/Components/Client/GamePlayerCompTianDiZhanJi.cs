using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTianDiZhanJi : GamePlayerCompTianDiZhanJiBase, IGamePlayerCompTianDiZhanJi, IGamePlayerCompTianDiZhanJiBase, IGamePlayerComp, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiZhanJi
{
	private IGamePlayerCompBasicCtx _0024zFb;

	private IGamePlayerCompOperationalActivity _0024ZFb;

	private ITianDiZhanJiDataContainer _0024agb;

	public GamePlayerCompTianDiZhanJi(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024zFb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024ZFb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024agb = _0024NrB()._0024DRd() as ITianDiZhanJiDataContainer;
		return true;
	}

	public int _0024PeD()
	{
		_0024zFb._0024PUd();
		foreach (KeyValuePair<int, ConfigDataTianDiZhanJiEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTianDiZhanJiEntryInfo())
		{
			if (_0024ZFb._0024yZD(item.Value.ActivityID, ActivtyOpenLimitFlag.RewardEnd) != null)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void _0024qeD(int p1, int p2, IEnumerable<int> p3)
	{
		_0024dOc(p1, p2, p3);
	}

	public void _0024QeD(bool p1, TianDiZhanJiChallengeLevelInfo p2, BattleResultStatInfo p3)
	{
		bool p4 = _0024hOc(p2.Id);
		if (p1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p2.Id).ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
			{
				_0024HOc(p2);
			}
			else
			{
				_0024agb._0024ilE(p2);
			}
		}
		_0024eOc(p1, p2.Id, p4, p3);
	}

	public void _0024reD(int p1)
	{
		_0024DOc(p1);
	}

	public int _0024ReD(TianDiZhanJiChallengeLevelInfo p1)
	{
		int num = 0;
		ConfigDataTianDiZhanJiLevelScoreInfo configDataTianDiZhanJiLevelScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(p1.BattleSceneLevel);
		if (configDataTianDiZhanJiLevelScoreInfo != null)
		{
			num += configDataTianDiZhanJiLevelScoreInfo.ScoreMulti;
		}
		foreach (int affixId in p1.AffixIds)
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
