using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FixedStoresDataSectionBase : DataSection
{
	private readonly List<FixedStore> _0024Ntb = new List<FixedStore>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_FixedStore;
	}

	public override void ClearInitedData()
	{
		_0024Ntb.Clear();
	}

	public IEnumerable<FixedStore> _0024kvc()
	{
		return _0024Ntb;
	}

	public void _0024Kvc(FixedStore _1)
	{
		if (!_0024Ntb.Contains(_1))
		{
			_1._0024oib(() =>
			{
				_0024uGd();
			});
			_0024Ntb.Add(_1);
		}
	}

	public FixedStore _0024lvc(int _1)
	{
		return _0024Ntb.Find((FixedStore fixedStore) => fixedStore._0024Jib() == _1);
	}

	private void _0024Lvc()
	{
		_0024uGd();
	}
}
