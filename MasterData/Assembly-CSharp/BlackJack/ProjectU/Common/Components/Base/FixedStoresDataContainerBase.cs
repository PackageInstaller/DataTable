using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FixedStoresDataContainerBase : IFixedStoresDataContainerBase
{
	private FixedStoresDataSectionBase _0024Opb = new FixedStoresDataSectionBase();

	public void _0024ZOc(FixedStoresDataSectionBase _1)
	{
		_0024Opb = _1;
	}

	public IEnumerable<FixedStore> _0024xse()
	{
		return _0024Opb._0024pQc();
	}

	public FixedStore _0024Xse(int _1)
	{
		return _0024Opb._0024qQc(_1);
	}

	public void _0024yse(DateTime _1)
	{
		foreach (FixedStore item in _0024Opb._0024pQc())
		{
			item._0024kib(_1);
		}
	}
}
