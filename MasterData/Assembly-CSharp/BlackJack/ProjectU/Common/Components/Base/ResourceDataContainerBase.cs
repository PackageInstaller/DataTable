using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ResourceDataContainerBase : IResourceDataContainerBase
{
	private ResourceDataSectionBase _0024iPb;

	public virtual void _0024yZd(ResourceDataSectionBase _1)
	{
		_0024iPb = _1;
	}

	public void _0024Rye(int _1, DateTime _1)
	{
		_0024iPb._0024urc(_1, _1);
	}

	public void _0024sye(int _1)
	{
		_0024iPb._0024Urc(_1);
	}

	public MonthCard _0024Sye(int _1)
	{
		return _0024iPb._0024vrc(_1);
	}

	public List<MonthCard> _0024tye()
	{
		return _0024iPb._0024Vrc();
	}

	public IEnumerable<MonthCard> _0024Tye(DateTime _1)
	{
		return _0024iPb._0024wrc(_1);
	}
}
