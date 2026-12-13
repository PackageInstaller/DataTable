using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRechargeStore : GamePlayerCompRechargeStoreBase, IGamePlayerCompRechargeStore, IGamePlayerCompRechargeStoreBase, IGamePlayerComp, IGamePlayerRechargeStoreBase, IGamePlayerRechargeStore
{
	private IRechargeStoreDataContainer _0024Neb;

	private IGamePlayerCompBasicCtx _0024oeb;

	private IGamePlayerCompGiftStore _0024Oeb;

	private IGamePlayerCompBag _0024peb;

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
		_0024Neb = _0024fQB()._0024Oqd() as IRechargeStoreDataContainer;
		_0024oeb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024Oeb = _0024fQB()._0024ypD<IGamePlayerCompGiftStore>("GiftStore");
		_0024peb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024mzd(int _1, int _1, string _1)
	{
		_0024oeb._0024gID(_1);
		_0024Neb._0024KEE(_1);
		_0024Oeb._0024Lxd(_1);
	}

	public void _0024Mzd(string _1)
	{
		int value = 0;
		ConfigDataZiLongVoucher.ZiLongVoucherId2ItemId.TryGetValue(_1, out value);
	}

	public void _0024nzd(int _1)
	{
		_0024oeb._0024IJD(_1);
	}
}
