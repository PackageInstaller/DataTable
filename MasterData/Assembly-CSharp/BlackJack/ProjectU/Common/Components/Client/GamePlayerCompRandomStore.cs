using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRandomStore : GamePlayerCompRandomStoreBase, IGamePlayerCompRandomStore, IGamePlayerComp, IGamePlayerRandomStore, IGamePlayerRandomStoreBase
{
	private IRandomStoresDataContainer _0024iEb;

	private IGamePlayerCompBasicCtx _0024IEb;

	private IGamePlayerCompBag _0024jEb;

	public GamePlayerCompRandomStore(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024iEb = m_dcBase as IRandomStoresDataContainer;
		_0024IEb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024jEb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override bool _0024maD(int p1, out RandomStore p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataRandomStoreInfo(p1) == null)
		{
			p2 = null;
			p3 = 5000;
			return false;
		}
		p2 = m_dcBase.GetRandomStore(p1);
		p3 = 0;
		return true;
	}

	public void _0024KaD(RandomStore p1)
	{
		_0024iEb.OnRandomStoreGet(p1);
	}

	public void _0024laD(RandomStore p1)
	{
		_0024iEb.OnRandomStoreRefresh(p1);
		_0024jEb._0024OiD(ItemType.ItemType_Currency, (int)p1._0024YKb(), p1._0024zKb(), GameFunctionType.GameFunctionType_RefreshStoreByCrystal);
	}

	public void _0024LaD(int p1, int p2, int p3)
	{
		_0024iEb.OnBuyItemFromRandomStore(p1, p2);
		RandomStore randomStore = _0024iEb.GetRandomStore(p1);
		if (randomStore == null)
		{
			_0024qrB("randomStore not exists storeId={0}", p1);
		}
		else if (randomStore._0024ZKb(p2) == null)
		{
			_0024qrB("randomStore not exists storeId={0} index={1}", p1, p2);
		}
		else
		{
			ConfigDataRandomStoreItemInfo configDataRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(p3);
			_0024jEb._0024OiD(ItemType.ItemType_Currency, (int)configDataRandomStoreItemInfo.CurrencyType, configDataRandomStoreItemInfo.Price, GameFunctionType.GameFunctionType_RandomStore);
		}
	}
}
