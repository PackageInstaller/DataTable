using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DanmakuDataContainerBase : IDanmakuDataContainerBase
{
	protected DanmakuDataSectionBase m_dsBase;

	public virtual void _0024vXe(DanmakuDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public bool _0024uXe(DateTime p1)
	{
		return m_dsBase._0024OVc(p1);
	}

	public bool _0024UXe(DateTime p1)
	{
		return m_dsBase._0024pVc(p1);
	}
}
