using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCompose : GamePlayerCompComposeBase, IGamePlayerCompCompose, IGamePlayerCompComposeBase, IGamePlayerComp, IGamePlayerComposeBase, IGamePlayerCompose
{
	private IGamePlayerCompBag _0024ibb;

	public GamePlayerCompCompose(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ibb = m_compBagBase as IGamePlayerCompBag;
		return true;
	}

	public override bool ComposeItem(int _1, int _1, List<BagItem> _1, out int _1)
	{
		if (!base.ComposeItem(_1, _1, _1, out _1))
		{
			return false;
		}
		_0024ibb._0024LOd(_1);
		return true;
	}

	public bool _0024EQd(List<BagItem> _1, List<BagItem> _1, out int _1)
	{
		if (!DecomposeItemsCommon(_1, out _1))
		{
			return false;
		}
		long num = m_compBasicBase._0024BeD(CurrencyType.CurrencyType_HeavenDust);
		_0024ibb._0024LOd(_1);
		long num2 = m_compBasicBase._0024BeD(CurrencyType.CurrencyType_HeavenDust);
		if (num2 - num > 0)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.DecomposeItemCurrencyCount, 7, (int)(num2 - num)));
		}
		return true;
	}

	public void _0024fQd(int _1, bool _1)
	{
		int num = (_1 ? 1 : 10);
		for (int i = 0; i < num; i++)
		{
			OnTripodSingleSelect(_1);
		}
	}
}
