using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompJiuruCompanion : GamePlayerCompJiuruCompanionBase, IGamePlayerCompJiuruCompanion, IGamePlayerCompJiuruCompanionBase, IGamePlayerComp, IGamePlayerJiuruCompanionBase, IGamePlayerJiuruCompanion
{
	private IJiuruCompanionDataContainer _0024pDb;

	private IGamePlayerCompBattle _0024PDb;

	private IGamePlayerCompBag _0024qDb;

	public GamePlayerCompJiuruCompanion(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024pDb = _0024fQB()._0024KQd() as IJiuruCompanionDataContainer;
		_0024PDb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024qDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024mXd(int _1, int _1)
	{
		_0024SYB(_1);
		_0024PDb._0024KJd(_1);
	}

	public void _0024MXd(int _1, bool _1, List<BagItem> _1, List<int> _1, BattleRecord _1)
	{
		_0024qDb._0024Ptd(_1);
		BattleResultStatInfo battleResultStatInfo = _0024PDb._0024OTd();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		if (configDataJiuruCompanionLevelInfo != null)
		{
			num = (int)configDataJiuruCompanionLevelInfo.EnterType;
			ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
			if (configDataJiuruCompanionDifficultyInfo != null)
			{
				num2 = configDataJiuruCompanionDifficultyInfo.Level;
				num3 = configDataJiuruCompanionDifficultyInfo.GradeId;
			}
		}
		_0024tYB(_1, num, num2, num3, _1, _1, _1, battleResultStatInfo._0024MEb());
	}

	public void _0024nXd(int _1, List<BagItem> _1, List<int> _1)
	{
		_0024qDb._0024Ptd(_1);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		if (configDataJiuruCompanionLevelInfo != null)
		{
			num = (int)configDataJiuruCompanionLevelInfo.EnterType;
			ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
			if (configDataJiuruCompanionDifficultyInfo != null)
			{
				num2 = configDataJiuruCompanionDifficultyInfo.Level;
				num3 = configDataJiuruCompanionDifficultyInfo.GradeId;
			}
		}
		_0024TYB(_1, num, num2, num3, _1);
	}

	public void _0024NXd()
	{
		_0024uYB();
	}

	public int _0024oXd()
	{
		return _0024pDb._0024VbE();
	}

	public HashSet<int> _0024OXd()
	{
		return _0024pDb._0024pED();
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024pXd()
	{
		return _0024pDb._0024PED();
	}

	public HashSet<int> _0024PXd()
	{
		return _0024pDb._0024qED();
	}

	public JiuruCompanionEnterInfo _0024qXd(int _1)
	{
		return _0024pDb._0024XbE(_1);
	}
}
