namespace BlackJack.ProjectU.Common.Components.Base;

public class FundDataContainerBase : IFundDataContainerBase
{
	private FundDataSectionBase _0024Ppb;

	public virtual void _0024MZd(FundDataSectionBase _1)
	{
		_0024Ppb = _1;
	}

	public FundInfo _0024YSe()
	{
		return _0024Ppb.FundInfo;
	}

	public void _0024zSe()
	{
		_0024Ppb.FundInfo.SignDayCount++;
		_0024Ppb._0024scd();
	}

	public void _0024Ate(int _1)
	{
		_0024Ppb.FundInfo.AlreadyGotRewardIds.Add(_1);
		_0024Ppb._0024scd();
	}

	public void _0024ate()
	{
		_0024Ppb.FundInfo.IsActive = true;
		_0024Ppb._0024scd();
	}

	public int _0024ySe()
	{
		return _0024Ppb.FundInfo.Id;
	}

	public void _0024ZSe(int _1)
	{
		_0024Ppb.FundInfo.Id = _1;
		_0024Ppb.FundInfo.IsActive = false;
		_0024Ppb.FundInfo.SignDayCount = 0;
		_0024Ppb.FundInfo.AlreadyGotRewardIds.Clear();
		_0024Ppb._0024scd();
	}
}
