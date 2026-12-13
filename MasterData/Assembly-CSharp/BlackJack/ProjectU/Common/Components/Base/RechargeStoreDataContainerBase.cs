namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RechargeStoreDataContainerBase : IRechargeStoreDataContainerBase
{
	private RechargeStoreDataSectionBase _0024ASb;

	public virtual void _0024mEE(RechargeStoreDataSectionBase _1)
	{
		_0024ASb = _1;
	}

	public void _0024KEE(int _1)
	{
		_0024ASb._0024NVc(_1);
	}

	public bool _0024lEE(int _1)
	{
		return _0024ASb._0024oVc(_1);
	}

	public void _0024LEE()
	{
		_0024ASb._0024OVc();
	}
}
