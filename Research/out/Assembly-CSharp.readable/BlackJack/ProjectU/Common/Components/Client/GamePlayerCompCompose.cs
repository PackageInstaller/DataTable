using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCompose : GamePlayerCompComposeBase, IGamePlayerCompCompose, IGamePlayerCompComposeBase, IGamePlayerComp, IGamePlayerComposeBase, IGamePlayerCompose
{
	private IGamePlayerCompBag _0024bDb;

	public GamePlayerCompCompose(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024bDb = m_compBagBase as IGamePlayerCompBag;
		return true;
	}

	public override bool ComposeItem(int p1, int p2, List<BagItem> p3, out int p4)
	{
		if (!base.ComposeItem(p1, p2, p3, out p4))
		{
			return false;
		}
		_0024bDb._0024Rud(p3);
		return true;
	}

	public bool _0024Kwd(List<BagItem> p1, List<BagItem> p2, out int p3)
	{
		if (!DecomposeItemsCommon(p1, out p3))
		{
			return false;
		}
		long num = m_compBasicBase._0024ckD(CurrencyType.CurrencyType_HeavenDust);
		_0024bDb._0024Rud(p2);
		long num2 = m_compBasicBase._0024ckD(CurrencyType.CurrencyType_HeavenDust);
		if (num2 - num > 0)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.DecomposeItemCurrencyCount, 7, (int)(num2 - num)));
		}
		return true;
	}

	public void _0024lwd(int p1, bool p2)
	{
		int num = (p2 ? 1 : 10);
		for (int i = 0; i < num; i++)
		{
			OnTripodSingleSelect(p1);
		}
	}
}
