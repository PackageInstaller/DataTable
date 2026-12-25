using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompJiuruCompanion : GamePlayerCompJiuruCompanionBase, IGamePlayerCompJiuruCompanion, IGamePlayerCompJiuruCompanionBase, IGamePlayerComp, IGamePlayerJiuruCompanionBase, IGamePlayerJiuruCompanion
{
	private IJiuruCompanionDataContainer _0024Meb;

	private IGamePlayerCompBattle _0024neb;

	private IGamePlayerCompBag _0024Neb;

	public GamePlayerCompJiuruCompanion(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Meb = _0024NrB()._0024MRd() as IJiuruCompanionDataContainer;
		_0024neb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024Neb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024oYd(int p1, int p2)
	{
		_0024eZB(p1);
		_0024neb._0024MKd(p2);
	}

	public void _0024OYd(int p1, bool p2, List<BagItem> p3, List<int> p4, BattleRecord p5)
	{
		_0024Neb._0024Rud(p3);
		BattleResultStatInfo battleResultStatInfo = _0024neb._0024QUd();
		int p6 = 0;
		int p7 = 0;
		int p8 = 0;
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(p1);
		if (configDataJiuruCompanionLevelInfo != null)
		{
			p6 = (int)configDataJiuruCompanionLevelInfo.EnterType;
			ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
			if (configDataJiuruCompanionDifficultyInfo != null)
			{
				p7 = configDataJiuruCompanionDifficultyInfo.Level;
				p8 = configDataJiuruCompanionDifficultyInfo.GradeId;
			}
		}
		_0024EZB(p1, p6, p7, p8, p2, p4, p5, battleResultStatInfo._0024Sfb());
	}

	public void _0024pYd(int p1, List<BagItem> p2, List<int> p3)
	{
		_0024Neb._0024Rud(p2);
		int p4 = 0;
		int p5 = 0;
		int p6 = 0;
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(p1);
		if (configDataJiuruCompanionLevelInfo != null)
		{
			p4 = (int)configDataJiuruCompanionLevelInfo.EnterType;
			ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
			if (configDataJiuruCompanionDifficultyInfo != null)
			{
				p5 = configDataJiuruCompanionDifficultyInfo.Level;
				p6 = configDataJiuruCompanionDifficultyInfo.GradeId;
			}
		}
		_0024fZB(p1, p4, p5, p6, p3);
	}

	public void _0024PYd()
	{
		_0024FZB();
	}

	public int _0024qYd()
	{
		return _0024Meb._0024KCE();
	}

	public HashSet<int> _0024QYd()
	{
		return _0024Meb._0024rFD();
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024rYd()
	{
		return _0024Meb._0024RFD();
	}

	public HashSet<int> _0024RYd()
	{
		return _0024Meb._0024sFD();
	}

	public JiuruCompanionEnterInfo _0024sYd(int p1)
	{
		return _0024Meb._0024MCE(p1);
	}
}
