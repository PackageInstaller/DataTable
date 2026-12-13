using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DanmakuDataContainerBase : IDanmakuDataContainerBase
{
	protected DanmakuDataSectionBase m_dsBase;

	public virtual void _0024gWe(DanmakuDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024fWe(DateTime _1)
	{
		return m_dsBase._0024TUc(_1);
	}

	public bool _0024FWe(DateTime _1)
	{
		return m_dsBase._0024uUc(_1);
	}
}
