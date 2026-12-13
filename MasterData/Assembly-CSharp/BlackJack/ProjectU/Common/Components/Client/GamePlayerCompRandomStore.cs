using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRandomStore : GamePlayerCompRandomStoreBase, IGamePlayerCompRandomStore, IGamePlayerComp, IGamePlayerRandomStore, IGamePlayerRandomStoreBase
{
	private IRandomStoresDataContainer _0024Keb;

	private IGamePlayerCompBasicCtx _0024leb;

	private IGamePlayerCompBag _0024Leb;

	public GamePlayerCompRandomStore(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Keb = m_dcBase as IRandomStoresDataContainer;
		_0024leb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024Leb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override bool _0024kzd(int _1, out RandomStore _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataRandomStoreInfo(_1) == null)
		{
			_1 = null;
			_1 = 5000;
			return false;
		}
		_1 = m_dcBase.GetRandomStore(_1);
		_1 = 0;
		return true;
	}

	public void _0024Izd(RandomStore _1)
	{
		_0024Keb.OnRandomStoreGet(_1);
	}

	public void _0024jzd(RandomStore _1)
	{
		_0024Keb.OnRandomStoreRefresh(_1);
		_0024Leb._0024MhD(ItemType.ItemType_Currency, (int)_1._0024Skb(), _1._0024tkb(), GameFunctionType.GameFunctionType_RefreshStoreByCrystal);
	}

	public void _0024Jzd(int _1, int _1, int _1)
	{
		_0024Keb.OnBuyItemFromRandomStore(_1, _1);
		RandomStore randomStore = _0024Keb.GetRandomStore(_1);
		if (randomStore == null)
		{
			_0024HQB("randomStore not exists storeId={0}", _1);
		}
		else if (randomStore._0024Tkb(_1) == null)
		{
			_0024HQB("randomStore not exists storeId={0} index={1}", _1, _1);
		}
		else
		{
			ConfigDataRandomStoreItemInfo configDataRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(_1);
			_0024Leb._0024MhD(ItemType.ItemType_Currency, (int)configDataRandomStoreItemInfo.CurrencyType, configDataRandomStoreItemInfo.Price, GameFunctionType.GameFunctionType_RandomStore);
		}
	}
}
