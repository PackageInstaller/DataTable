using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompJiuruCompanion : GamePlayerCompJiuruCompanionBase, IGamePlayerCompJiuruCompanion, IGamePlayerCompJiuruCompanionBase, IGamePlayerComp, IGamePlayerJiuruCompanionBase, IGamePlayerJiuruCompanion
{
	private IJiuruCompanionDataContainer _0024tBb;

	private IGamePlayerCompBattle _0024TBb;

	private IGamePlayerCompBag _0024uBb;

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
		_0024tBb = _0024kPB()._0024Hmd() as IJiuruCompanionDataContainer;
		_0024TBb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024uBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Htd(int _1, int _1)
	{
		_0024SXB(_1);
		_0024TBb._0024Ifd(_1);
	}

	public void _0024itd(int _1, bool _1, List<BagItem> _1, List<int> _1, BattleRecord _1)
	{
		_0024uBb._0024LOd(_1);
		BattleResultStatInfo battleResultStatInfo = _0024TBb._0024Kpd();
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
		_0024tXB(_1, num, num2, num3, _1, _1, _1, battleResultStatInfo._0024lEb());
	}

	public void _0024Itd(int _1, List<BagItem> _1, List<int> _1)
	{
		_0024uBb._0024LOd(_1);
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
		_0024TXB(_1, num, num2, num3, _1);
	}

	public void _0024jtd()
	{
		_0024uXB();
	}

	public int _0024Jtd()
	{
		return _0024tBb._0024Bve();
	}

	public HashSet<int> _0024ktd()
	{
		return _0024tBb._0024RZd();
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024Ktd()
	{
		return _0024tBb._0024sZd();
	}

	public HashSet<int> _0024ltd()
	{
		return _0024tBb._0024SZd();
	}

	public JiuruCompanionEnterInfo _0024Ltd(int _1)
	{
		return _0024tBb._0024Dve(_1);
	}
}
