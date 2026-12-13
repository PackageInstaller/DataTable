using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FixedStoresDataContainerBase : IFixedStoresDataContainerBase
{
	private FixedStoresDataSectionBase _0024lsb = new FixedStoresDataSectionBase();

	public void _0024RSc(FixedStoresDataSectionBase _1)
	{
		_0024lsb = _1;
	}

	public IEnumerable<FixedStore> _0024rYe()
	{
		return _0024lsb._0024kvc();
	}

	public FixedStore _0024RYe(int _1)
	{
		return _0024lsb._0024lvc(_1);
	}

	public void _0024sYe(DateTime _1)
	{
		foreach (FixedStore item in _0024lsb._0024kvc())
		{
			item._0024Mib(_1);
		}
	}
}
