namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRechargeStoreBase : GamePlayerCompBase, IGamePlayerCompRechargeStoreBase, IGamePlayerComp, IGamePlayerRechargeStoreBase
{
	private IRechargeStoreDataContainerBase _0024Yob;

	protected GamePlayerCompRechargeStoreBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Yob = _0024NrB()._0024Qrd();
		return true;
	}

	public override string GetName()
	{
		return "RechargeStore";
	}

	public bool _0024mae(int p1)
	{
		return _0024Yob._0024BgE(p1);
	}

	public void _0024Mae()
	{
		_0024Yob._0024cgE();
	}
}
