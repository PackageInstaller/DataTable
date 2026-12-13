namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRechargeStoreBase : GamePlayerCompBase, IGamePlayerCompRechargeStoreBase, IGamePlayerComp, IGamePlayerRechargeStoreBase
{
	private IRechargeStoreDataContainerBase _0024ALb;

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
		_0024ALb = _0024kPB()._0024LLd();
		return true;
	}

	public override string GetName()
	{
		return "RechargeStore";
	}

	public bool _0024STD(int _1)
	{
		return _0024ALb._0024Cye(_1);
	}

	public void _0024tTD()
	{
		_0024ALb._0024dye();
	}
}
