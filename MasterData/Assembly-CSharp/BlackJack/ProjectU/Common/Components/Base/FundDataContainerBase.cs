namespace BlackJack.ProjectU.Common.Components.Base;

public class FundDataContainerBase : IFundDataContainerBase
{
	private FundDataSectionBase _0024ISb;

	public virtual void _0024mFD(FundDataSectionBase p1)
	{
		_0024ISb = p1;
	}

	public FundInfo _0024HAE()
	{
		return _0024ISb.FundInfo;
	}

	public void _0024iAE()
	{
		_0024ISb.FundInfo.SignDayCount++;
		_0024ISb._0024wHd();
	}

	public void _0024JAE(int p1)
	{
		_0024ISb.FundInfo.AlreadyGotRewardIds.Add(p1);
		_0024ISb._0024wHd();
	}

	public void _0024jAE()
	{
		_0024ISb.FundInfo.IsActive = true;
		_0024ISb._0024wHd();
	}

	public int _0024hAE()
	{
		return _0024ISb.FundInfo.Id;
	}

	public void _0024IAE(int p1)
	{
		_0024ISb.FundInfo.Id = p1;
		_0024ISb.FundInfo.IsActive = false;
		_0024ISb.FundInfo.SignDayCount = 0;
		_0024ISb.FundInfo.AlreadyGotRewardIds.Clear();
		_0024ISb._0024wHd();
	}
}
