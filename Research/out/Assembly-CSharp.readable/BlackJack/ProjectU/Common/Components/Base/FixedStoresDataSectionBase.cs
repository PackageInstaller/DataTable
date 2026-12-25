using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FixedStoresDataSectionBase : DataSection
{
	private readonly List<FixedStore> _0024kTb = new List<FixedStore>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_FixedStore;
	}

	public override void ClearInitedData()
	{
		_0024kTb.Clear();
	}

	public IEnumerable<FixedStore> _0024fwc()
	{
		return _0024kTb;
	}

	public void _0024Fwc(FixedStore p1)
	{
		if (!_0024kTb.Contains(p1))
		{
			p1._0024uIb(() =>
			{
				_0024wHd();
			});
			_0024kTb.Add(p1);
		}
	}

	public FixedStore _0024gwc(int p1)
	{
		return _0024kTb.Find((FixedStore fixedStore) => fixedStore._0024PIb() == p1);
	}

	private void _0024Gwc()
	{
		_0024wHd();
	}
}
