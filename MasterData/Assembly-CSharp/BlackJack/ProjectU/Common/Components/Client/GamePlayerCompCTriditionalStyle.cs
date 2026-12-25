using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCTriditionalStyle : GamePlayerCompCTriditionalStyleBase, IGamePlayerCompCTriditionalStyle, IGamePlayerCompCTriditionalStyleBase, IGamePlayerComp, IGamePlayerCTriditionalStyleBase, IGamePlayerCTriditionalStyle
{
	private ICTriditionalStyleDataContainer _0024Pdb;

	private IGamePlayerCompBag _0024qdb;

	public GamePlayerCompCTriditionalStyle(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Pdb = _0024NrB()._0024SRd() as ICTriditionalStyleDataContainer;
		_0024qdb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024hvd(int p1, int p2, int p3)
	{
		_0024ZoB(p1, p2, p3);
	}

	public void _0024Hvd(int p1, int p2, List<BagItem> p3, BattleRecord p4, BattleResultStatInfo p5)
	{
		if (p3 != null && p3.Count > 0)
		{
			_0024qdb._0024Rud(p3, GameFunctionType.GameFunctionType_CTriditionalStyle);
		}
		int p6 = 0;
		if (p5.m_cTriditionalStyleStatisticsInfo != null)
		{
			p6 = p5.m_cTriditionalStyleStatisticsInfo.TotalScore;
		}
		_0024AOB(p1, p2, p4.m_battleSceneId, p6, p4, p5);
	}
}
