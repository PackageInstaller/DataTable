using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRechargeStore : GamePlayerCompRechargeStoreBase, IGamePlayerCompRechargeStore, IGamePlayerCompRechargeStoreBase, IGamePlayerComp, IGamePlayerRechargeStoreBase, IGamePlayerRechargeStore
{
	private IRechargeStoreDataContainer _0024rcb;

	private IGamePlayerCompBasicCtx _0024Rcb;

	private IGamePlayerCompGiftStore _0024scb;

	private IGamePlayerCompBag _0024Scb;

	public GamePlayerCompRechargeStore(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024rcb = _0024kPB()._0024LLd() as IRechargeStoreDataContainer;
		_0024Rcb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024scb = _0024kPB()._0024ikD<IGamePlayerCompGiftStore>("GiftStore");
		_0024Scb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024cUd(int _1, int _1, string _1)
	{
		_0024Rcb._0024HDD(_1);
		_0024rcb._0024cye(_1);
		_0024scb._0024hSd(_1);
	}

	public void _0024CUd(string _1)
	{
		int value = 0;
		ConfigDataZiLongVoucher.ZiLongVoucherId2ItemId.TryGetValue(_1, out value);
	}

	public void _0024dUd(int _1)
	{
		_0024Rcb._0024kED(_1);
	}
}
