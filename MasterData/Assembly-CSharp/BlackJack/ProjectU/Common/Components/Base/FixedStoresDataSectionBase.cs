using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FixedStoresDataSectionBase : DataSection
{
	private readonly List<FixedStore> _0024rqb = new List<FixedStore>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_FixedStore;
	}

	public override void ClearInitedData()
	{
		_0024rqb.Clear();
	}

	public IEnumerable<FixedStore> _0024pQc()
	{
		return _0024rqb;
	}

	public void _0024PQc(FixedStore _1)
	{
		if (!_0024rqb.Contains(_1))
		{
			_1._0024Lib(() =>
			{
				_0024scd();
			});
			_0024rqb.Add(_1);
		}
	}

	public FixedStore _0024qQc(int _1)
	{
		return _0024rqb.Find((FixedStore fixedStore) => fixedStore._0024hib() == _1);
	}

	private void _0024QQc()
	{
		_0024scd();
	}
}
