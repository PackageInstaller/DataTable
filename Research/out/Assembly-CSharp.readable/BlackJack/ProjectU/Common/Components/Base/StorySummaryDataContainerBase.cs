namespace BlackJack.ProjectU.Common.Components.Base;

public class StorySummaryDataContainerBase : IStorySummaryDataContainerBase
{
	private StorySummaryDataSectionBase _0024ntb;

	public virtual void _0024KgD(StorySummaryDataSectionBase p1)
	{
		_0024ntb = p1;
	}

	public int _0024jJE(int p1)
	{
		int value = 0;
		if (!_0024ntb.m_cataLogRewards.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	public void _0024JJE(int p1, int p2)
	{
		int num = _0024jJE(p1);
		if (p2 > num)
		{
			_0024ntb.m_cataLogRewards.set_Item(p1, p2);
			_0024ntb._0024wHd();
		}
	}
}
