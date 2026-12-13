using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DanmakuDataContainerBase : IDanmakuDataContainerBase
{
	protected DanmakuDataSectionBase m_dsBase;

	public virtual void _0024mqe(DanmakuDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public bool _0024lqe(DateTime _1)
	{
		return m_dsBase._0024Yqc(_1);
	}

	public bool _0024Lqe(DateTime _1)
	{
		return m_dsBase._0024zqc(_1);
	}
}
