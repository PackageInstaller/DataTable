using System;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFixedStore : GamePlayerCompFixedStoreBase, IGamePlayerCompFixedStore, IGamePlayerCompFixedStoreBase, IGamePlayerComp, IGamePlayerFixedStoreBase, IGamePlayerFixedStore
{
	private IGamePlayerCompBasicCtx _0024XDb;

	private IGamePlayerCompBag _0024yDb;

	private IFixedStoresDataContainer _0024YDb;

	public GamePlayerCompFixedStore(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024YDb = m_fixedStoresDcBase as IFixedStoresDataContainer;
		_0024XDb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024yDb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public bool _0024aXd(FixedStore p1, FixedStoreItem p2, int p3, out int p4)
	{
		return _0024FvD(p1, p2, p3, _0024XDb._0024PUd(), out p4);
	}

	public bool _0024AXd(int p1, int p2, int p3, DateTime p4, out int p5)
	{
		FixedStore fixedStore = _0024fvD(p1);
		if (fixedStore == null)
		{
			p5 = 5000;
			return false;
		}
		FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
		if (fixedStoreItem == null)
		{
			p5 = 5001;
			return false;
		}
		fixedStore._0024tIb(fixedStoreItem, p4);
		if (fixedStoreItem._0024yib().Any())
		{
			_0024yDb._0024RiD(fixedStoreItem._0024Yib(p3), GameFunctionType.GameFunctionType_FixedStore, p1.ToString());
		}
		else
		{
			int p6 = fixedStoreItem._0024uib(p3, p4);
			_0024yDb._0024OiD(ItemType.ItemType_Currency, (int)fixedStoreItem._0024tib(), p6, GameFunctionType.GameFunctionType_FixedStore);
		}
		fixedStore._0024RIb(fixedStoreItem, p3);
		fixedStore._0024tIb(fixedStoreItem, p4);
		m_compEventPipe._0024StD(new GameEventDefault(GameEventIdDefine.BuyItemFromFixedStore, p1, p2, p3));
		p5 = 0;
		return true;
	}
}
