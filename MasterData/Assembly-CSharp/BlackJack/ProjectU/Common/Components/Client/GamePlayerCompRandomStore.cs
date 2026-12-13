using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Client;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRandomStore : GamePlayerCompRandomStoreBase, IGamePlayerCompRandomStore, IGamePlayerComp, IGamePlayerRandomStore, IGamePlayerRandomStoreBase
{
	private IRandomStoresDataContainer _0024ocb;

	private IGamePlayerCompBasicCtx _0024Ocb;

	private IGamePlayerCompBag _0024pcb;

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
		_0024ocb = m_dcBase as IRandomStoresDataContainer;
		_0024Ocb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024pcb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override bool _0024aUd(int _1, out RandomStore _1, out int _1)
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

	public void _0024Yud(RandomStore _1)
	{
		_0024ocb.OnRandomStoreGet(_1);
	}

	public void _0024zud(RandomStore _1)
	{
		_0024ocb.OnRandomStoreRefresh(_1);
		_0024pcb._0024ocD(ItemType.ItemType_Currency, (int)_1._0024pkb(), _1._0024Pkb(), GameFunctionType.GameFunctionType_RefreshStoreByCrystal);
	}

	public void _0024Zud(int _1, int _1, int _1)
	{
		_0024ocb.OnBuyItemFromRandomStore(_1, _1);
		RandomStore randomStore = _0024ocb.GetRandomStore(_1);
		if (randomStore == null)
		{
			_0024MPB("randomStore not exists storeId={0}", _1);
		}
		else if (randomStore._0024qkb(_1) == null)
		{
			_0024MPB("randomStore not exists storeId={0} index={1}", _1, _1);
		}
		else
		{
			ConfigDataRandomStoreItemInfo configDataRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(_1);
			_0024pcb._0024ocD(ItemType.ItemType_Currency, (int)configDataRandomStoreItemInfo.CurrencyType, configDataRandomStoreItemInfo.Price, GameFunctionType.GameFunctionType_RandomStore);
		}
	}
}
