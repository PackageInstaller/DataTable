using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompExchangeStore : GamePlayerCompExchangeStoreBase, IGamePlayerCompExchangeStore, IGamePlayerCompExchangeStoreBase, IGamePlayerComp, IGamePlayerExchangeStoreBase, IGamePlayerExchangeStore
{
	private IGamePlayerCompBag _0024Vbb;

	private IExchangeStoreDataContainer _0024wbb;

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
		_0024Vbb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024wbb = _0024kPB()._0024NLd() as IExchangeStoreDataContainer;
		return true;
	}

	public bool _0024Trd(int _1, int _1, int _1, out int _1)
	{
		if (!_0024CnD(_1, _1, _1, out var _2, out _1))
		{
			return false;
		}
		foreach (ItemInfo item in _2._0024ghb())
		{
			_0024Vbb._0024ocD(item.ItemType, item.ItemId, item.Count * _1, GameFunctionType.GameFunctionType_ExchangeStore, _1.ToString());
		}
		_0024wbb._0024Xre(_1, _1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024urd(int _1, Dictionary<int, int> _1, out int _1)
	{
		if (!_0024dnD(_1, _1, out var _2, out var _, out _1))
		{
			return false;
		}
		foreach (KeyValuePair<int, ItemInfo> item in _2)
		{
			_0024Vbb._0024ocD(item.Value.ItemType, item.Value.ItemId, item.Value.Count, GameFunctionType.GameFunctionType_ExchangeStore, _1.ToString());
		}
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			_0024wbb._0024Xre(_1, item2.Key, item2.Value);
		}
		_1 = 0;
		return true;
	}

	public ExchangeStore _0024Urd(int _1)
	{
		return _0024wbb._0024wre(_1);
	}

	public void _0024vrd(int _1)
	{
		_0024cRB(_1);
	}
}
