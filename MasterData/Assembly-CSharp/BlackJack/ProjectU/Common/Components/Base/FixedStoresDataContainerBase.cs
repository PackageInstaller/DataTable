using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FixedStoresDataContainerBase : IFixedStoresDataContainerBase
{
	private FixedStoresDataSectionBase _0024HSb = new FixedStoresDataSectionBase();

	public void _0024LTc(FixedStoresDataSectionBase p1)
	{
		_0024HSb = p1;
	}

	public IEnumerable<FixedStore> _0024gaE()
	{
		return _0024HSb._0024fwc();
	}

	public FixedStore _0024GaE(int p1)
	{
		return _0024HSb._0024gwc(p1);
	}

	public void _0024haE(DateTime p1)
	{
		foreach (FixedStore item in _0024HSb._0024fwc())
		{
			item._0024SIb(p1);
		}
	}
}
