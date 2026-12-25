using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRechargeStore : GamePlayerCompRechargeStoreBase, IGamePlayerCompRechargeStore, IGamePlayerCompRechargeStoreBase, IGamePlayerComp, IGamePlayerRechargeStoreBase, IGamePlayerRechargeStore
{
	private IRechargeStoreDataContainer _0024lEb;

	private IGamePlayerCompBasicCtx _0024LEb;

	private IGamePlayerCompGiftStore _0024mEb;

	private IGamePlayerCompBag _0024MEb;

	public GamePlayerCompRechargeStore(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024lEb = _0024NrB()._0024Qrd() as IRechargeStoreDataContainer;
		_0024LEb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024mEb = _0024NrB()._0024aQD<IGamePlayerCompGiftStore>("GiftStore");
		_0024MEb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024oaD(int p1, int p2, string p3)
	{
		_0024LEb._0024iJD(p2);
		_0024lEb._0024bgE(p1);
		_0024mEb._0024Nyd(p3);
	}

	public void _0024OaD(string p1)
	{
		int value = 0;
		ConfigDataZiLongVoucher.ZiLongVoucherId2ItemId.TryGetValue(p1, out value);
	}

	public void _0024paD(int p1)
	{
		_0024LEb._0024KKD(p1);
	}
}
