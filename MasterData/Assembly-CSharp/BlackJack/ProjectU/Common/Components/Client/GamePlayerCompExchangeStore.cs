using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompExchangeStore : GamePlayerCompExchangeStoreBase, IGamePlayerCompExchangeStore, IGamePlayerCompExchangeStoreBase, IGamePlayerComp, IGamePlayerExchangeStoreBase, IGamePlayerExchangeStore
{
	private IGamePlayerCompBag _0024rdb;

	private IExchangeStoreDataContainer _0024Rdb;

	public GamePlayerCompExchangeStore(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024rdb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024Rdb = _0024fQB()._0024Qqd() as IExchangeStoreDataContainer;
		return true;
	}

	public bool _0024XVd(int _1, int _1, int _1, out int _1)
	{
		if (!_0024SsD(_1, _1, _1, out var _2, out _1))
		{
			return false;
		}
		foreach (ItemInfo item in _2._0024Ihb())
		{
			_0024rdb._0024MhD(item.ItemType, item.ItemId, item.Count * _1, GameFunctionType.GameFunctionType_ExchangeStore, _1.ToString());
		}
		_0024Rdb._0024RXe(_1, _1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024yVd(int _1, Dictionary<int, int> _1, out int _1)
	{
		if (!_0024tsD(_1, _1, out var _2, out var _, out _1))
		{
			return false;
		}
		foreach (KeyValuePair<int, ItemInfo> item in _2)
		{
			_0024rdb._0024MhD(item.Value.ItemType, item.Value.ItemId, item.Value.Count, GameFunctionType.GameFunctionType_ExchangeStore, _1.ToString());
		}
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			_0024Rdb._0024RXe(_1, item2.Key, item2.Value);
		}
		_1 = 0;
		return true;
	}

	public ExchangeStore _0024YVd(int _1)
	{
		return _0024Rdb._0024qXe(_1);
	}

	public void _0024zVd(int _1)
	{
		_0024xsB(_1);
	}
}
