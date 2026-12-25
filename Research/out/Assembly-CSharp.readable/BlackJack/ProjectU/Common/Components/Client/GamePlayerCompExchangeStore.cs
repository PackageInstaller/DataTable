using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompExchangeStore : GamePlayerCompExchangeStoreBase, IGamePlayerCompExchangeStore, IGamePlayerCompExchangeStoreBase, IGamePlayerComp, IGamePlayerExchangeStoreBase, IGamePlayerExchangeStore
{
	private IGamePlayerCompBag _0024ODb;

	private IExchangeStoreDataContainer _0024pDb;

	public GamePlayerCompExchangeStore(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ODb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024pDb = _0024NrB()._0024Srd() as IExchangeStoreDataContainer;
		return true;
	}

	public bool _0024ZWd(int p1, int p2, int p3, out int p4)
	{
		if (!_0024UtD(p1, p2, p3, out var p5, out p4))
		{
			return false;
		}
		foreach (ItemInfo item in p5._0024OHb())
		{
			_0024ODb._0024OiD(item.ItemType, item.ItemId, item.Count * p3, GameFunctionType.GameFunctionType_ExchangeStore, p1.ToString());
		}
		_0024pDb._0024Gze(p1, p2, p3);
		p4 = 0;
		return true;
	}

	public bool _0024axd(int p1, Dictionary<int, int> p2, out int p3)
	{
		if (!_0024vtD(p1, p2, out var p4, out var _, out p3))
		{
			return false;
		}
		foreach (KeyValuePair<int, ItemInfo> item in p4)
		{
			_0024ODb._0024OiD(item.Value.ItemType, item.Value.ItemId, item.Value.Count, GameFunctionType.GameFunctionType_ExchangeStore, p1.ToString());
		}
		foreach (KeyValuePair<int, int> item2 in p2)
		{
			_0024pDb._0024Gze(p1, item2.Key, item2.Value);
		}
		p3 = 0;
		return true;
	}

	public ExchangeStore _0024Axd(int p1)
	{
		return _0024pDb._0024fze(p1);
	}

	public void _0024bxd(int p1)
	{
		_0024FtB(p1);
	}
}
