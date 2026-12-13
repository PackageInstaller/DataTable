namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRechargeStoreBase : GamePlayerCompBase, IGamePlayerCompRechargeStoreBase, IGamePlayerComp, IGamePlayerRechargeStoreBase
{
	private IRechargeStoreDataContainerBase _0024bob;

	protected GamePlayerCompRechargeStoreBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024bob = _0024fQB()._0024Oqd();
		return true;
	}

	public override string GetName()
	{
		return "RechargeStore";
	}

	public bool _0024kzD(int _1)
	{
		return _0024bob._0024lEE(_1);
	}

	public void _0024KzD()
	{
		_0024bob._0024LEE();
	}
}
