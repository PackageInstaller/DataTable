namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RechargeStoreDataContainerBase : IRechargeStoreDataContainerBase
{
	private RechargeStoreDataSectionBase _0024ePb;

	public virtual void _0024Dye(RechargeStoreDataSectionBase _1)
	{
		_0024ePb = _1;
	}

	public void _0024cye(int _1)
	{
		_0024ePb._0024Src(_1);
	}

	public bool _0024Cye(int _1)
	{
		return _0024ePb._0024trc(_1);
	}

	public void _0024dye()
	{
		_0024ePb._0024Trc();
	}
}
