using System;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFixedStore : GamePlayerCompFixedStoreBase, IGamePlayerCompFixedStore, IGamePlayerCompFixedStoreBase, IGamePlayerComp, IGamePlayerFixedStoreBase, IGamePlayerFixedStore
{
	private IGamePlayerCompBasicCtx _0024aDb;

	private IGamePlayerCompBag _0024ADb;

	private IFixedStoresDataContainer _0024bDb;

	public GamePlayerCompFixedStore(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024bDb = m_fixedStoresDcBase as IFixedStoresDataContainer;
		_0024aDb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024ADb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public bool _0024ywd(FixedStore _1, FixedStoreItem _1, int _1, out int _1)
	{
		return _0024DuD(_1, _1, _1, _0024aDb._0024NTd(), out _1);
	}

	public bool _0024Ywd(int _1, int _1, int _1, DateTime _1, out int _1)
	{
		FixedStore fixedStore = _0024duD(_1);
		if (fixedStore == null)
		{
			_1 = 5000;
			return false;
		}
		FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1);
		if (fixedStoreItem == null)
		{
			_1 = 5001;
			return false;
		}
		fixedStore._0024nib(fixedStoreItem, _1);
		if (fixedStoreItem._0024sHb().Any())
		{
			_0024ADb._0024PhD(fixedStoreItem._0024SHb(_1), GameFunctionType.GameFunctionType_FixedStore, _1.ToString());
		}
		else
		{
			int num = fixedStoreItem._0024oHb(_1, _1);
			_0024ADb._0024MhD(ItemType.ItemType_Currency, (int)fixedStoreItem._0024nHb(), num, GameFunctionType.GameFunctionType_FixedStore);
		}
		fixedStore._0024Lib(fixedStoreItem, _1);
		fixedStore._0024nib(fixedStoreItem, _1);
		m_compEventPipe._0024QsD(new GameEventDefault(GameEventIdDefine.BuyItemFromFixedStore, _1, _1, _1));
		_1 = 0;
		return true;
	}
}
