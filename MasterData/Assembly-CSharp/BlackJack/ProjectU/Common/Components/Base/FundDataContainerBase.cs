namespace BlackJack.ProjectU.Common.Components.Base;

public class FundDataContainerBase : IFundDataContainerBase
{
	private FundDataSectionBase _0024msb;

	public virtual void _0024kED(FundDataSectionBase _1)
	{
		_0024msb = _1;
	}

	public FundInfo _0024Sze()
	{
		return _0024msb.FundInfo;
	}

	public void _0024tze()
	{
		_0024msb.FundInfo.SignDayCount++;
		_0024msb._0024uGd();
	}

	public void _0024Uze(int _1)
	{
		_0024msb.FundInfo.AlreadyGotRewardIds.Add(_1);
		_0024msb._0024uGd();
	}

	public void _0024uze()
	{
		_0024msb.FundInfo.IsActive = true;
		_0024msb._0024uGd();
	}

	public int _0024sze()
	{
		return _0024msb.FundInfo.Id;
	}

	public void _0024Tze(int _1)
	{
		_0024msb.FundInfo.Id = _1;
		_0024msb.FundInfo.IsActive = false;
		_0024msb.FundInfo.SignDayCount = 0;
		_0024msb.FundInfo.AlreadyGotRewardIds.Clear();
		_0024msb._0024uGd();
	}
}
