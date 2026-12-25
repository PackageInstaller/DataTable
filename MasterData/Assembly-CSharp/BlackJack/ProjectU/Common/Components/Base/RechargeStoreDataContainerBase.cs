namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RechargeStoreDataContainerBase : IRechargeStoreDataContainerBase
{
	private RechargeStoreDataSectionBase _0024xSb;

	public virtual void _0024CgE(RechargeStoreDataSectionBase p1)
	{
		_0024xSb = p1;
	}

	public void _0024bgE(int p1)
	{
		_0024xSb._0024IWc(p1);
	}

	public bool _0024BgE(int p1)
	{
		return _0024xSb._0024jWc(p1);
	}

	public void _0024cgE()
	{
		_0024xSb._0024JWc();
	}
}
