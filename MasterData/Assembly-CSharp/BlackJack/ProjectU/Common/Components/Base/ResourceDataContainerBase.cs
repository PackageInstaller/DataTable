using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ResourceDataContainerBase : IResourceDataContainerBase
{
	private ResourceDataSectionBase _0024btb;

	public virtual void _0024XFD(ResourceDataSectionBase p1)
	{
		_0024btb = p1;
	}

	public void _0024QgE(int p1, DateTime p2)
	{
		_0024btb._0024kWc(p1, p2);
	}

	public void _0024rgE(int p1)
	{
		_0024btb._0024KWc(p1);
	}

	public MonthCard _0024RgE(int p1)
	{
		return _0024btb._0024lWc(p1);
	}

	public List<MonthCard> _0024sgE()
	{
		return _0024btb._0024LWc();
	}

	public IEnumerable<MonthCard> _0024SgE(DateTime p1)
	{
		return _0024btb._0024mWc(p1);
	}
}
