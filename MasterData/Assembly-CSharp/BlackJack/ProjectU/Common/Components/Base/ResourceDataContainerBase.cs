using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ResourceDataContainerBase : IResourceDataContainerBase
{
	private ResourceDataSectionBase _0024ESb;

	public virtual void _0024VED(ResourceDataSectionBase _1)
	{
		_0024ESb = _1;
	}

	public void _0024afE(int _1, DateTime _1)
	{
		_0024ESb._0024pVc(_1, _1);
	}

	public void _0024AfE(int _1)
	{
		_0024ESb._0024PVc(_1);
	}

	public MonthCard _0024bfE(int _1)
	{
		return _0024ESb._0024qVc(_1);
	}

	public List<MonthCard> _0024BfE()
	{
		return _0024ESb._0024QVc();
	}

	public IEnumerable<MonthCard> _0024cfE(DateTime _1)
	{
		return _0024ESb._0024rVc(_1);
	}
}
