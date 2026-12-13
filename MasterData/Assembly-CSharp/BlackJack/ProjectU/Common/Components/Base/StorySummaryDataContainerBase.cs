namespace BlackJack.ProjectU.Common.Components.Base;

public class StorySummaryDataContainerBase : IStorySummaryDataContainerBase
{
	private StorySummaryDataSectionBase _0024uPb;

	public virtual void _0024laD(StorySummaryDataSectionBase _1)
	{
		_0024uPb = _1;
	}

	public int _0024kBE(int _1)
	{
		int value = 0;
		if (!_0024uPb.m_cataLogRewards.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	public void _0024KBE(int _1, int _1)
	{
		int num = _0024kBE(_1);
		if (_1 > num)
		{
			_0024uPb.m_cataLogRewards.set_Item(_1, _1);
			_0024uPb._0024scd();
		}
	}
}
