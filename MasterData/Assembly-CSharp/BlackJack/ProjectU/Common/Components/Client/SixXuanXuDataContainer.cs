using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SixXuanXuDataContainer : SixXuanXuDataContainerBase, ISixXuanXuDataContainer, ISixXuanXuDataContainerBase
{
	private SixXuanXuDataSection _0024meb;

	public override void _0024gaD(SixXuanXuDataSectionBase _1)
	{
		base._0024gaD(_1);
		_0024meb = _1 as SixXuanXuDataSection;
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024FaD()
	{
		return _0024meb.m_entryInfos.Values;
	}
}
