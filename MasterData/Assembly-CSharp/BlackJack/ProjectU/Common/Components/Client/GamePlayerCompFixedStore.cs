using System;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFixedStore : GamePlayerCompFixedStoreBase, IGamePlayerCompFixedStore, IGamePlayerCompFixedStoreBase, IGamePlayerComp, IGamePlayerFixedStoreBase, IGamePlayerFixedStore
{
	private IGamePlayerCompBasicCtx _0024EBb;

	private IGamePlayerCompBag _0024fBb;

	private IFixedStoresDataContainer _0024FBb;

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
		_0024FBb = m_fixedStoresDcBase as IFixedStoresDataContainer;
		_0024EBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024fBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public bool _0024uRd(FixedStore _1, FixedStoreItem _1, int _1, out int _1)
	{
		return _0024NOD(_1, _1, _1, _0024EBb._0024Jpd(), out _1);
	}

	public bool _0024URd(int _1, int _1, int _1, DateTime _1, out int _1)
	{
		FixedStore fixedStore = _0024nOD(_1);
		if (fixedStore == null)
		{
			_1 = 5000;
			return false;
		}
		FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
		if (fixedStoreItem == null)
		{
			_1 = 5001;
			return false;
		}
		fixedStore._0024Kib(fixedStoreItem, _1);
		if (fixedStoreItem._0024PHb().Any())
		{
			_0024fBb._0024rcD(fixedStoreItem._0024qHb(_1), GameFunctionType.GameFunctionType_FixedStore, _1.ToString());
		}
		else
		{
			int num = fixedStoreItem._0024LHb(_1, _1);
			_0024fBb._0024ocD(ItemType.ItemType_Currency, (int)fixedStoreItem._0024KHb(), num, GameFunctionType.GameFunctionType_FixedStore);
		}
		fixedStore._0024jib(fixedStoreItem, _1);
		fixedStore._0024Kib(fixedStoreItem, _1);
		m_compEventPipe._0024AnD(new GameEventDefault(GameEventIdDefine.BuyItemFromFixedStore, _1, _1, _1));
		_1 = 0;
		return true;
	}
}
