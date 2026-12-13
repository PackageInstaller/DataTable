namespace BlackJack.ProjectU.Common.Components.Base;

public class StorySummaryDataContainerBase : IStorySummaryDataContainerBase
{
	private StorySummaryDataSectionBase _0024QSb;

	public virtual void _0024IfD(StorySummaryDataSectionBase _1)
	{
		_0024QSb = _1;
	}

	public int _0024SiE(int _1)
	{
		int value = 0;
		if (!_0024QSb.m_cataLogRewards.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	public void _0024tiE(int _1, int _1)
	{
		int num = _0024SiE(_1);
		if (_1 > num)
		{
			_0024QSb.m_cataLogRewards.set_Item(_1, _1);
			_0024QSb._0024uGd();
		}
	}
}
