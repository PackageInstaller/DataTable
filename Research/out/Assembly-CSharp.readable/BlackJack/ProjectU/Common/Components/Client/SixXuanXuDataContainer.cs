using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SixXuanXuDataContainer : SixXuanXuDataContainerBase, ISixXuanXuDataContainer, ISixXuanXuDataContainerBase
{
	private SixXuanXuDataSection _0024HGb;

	public override void _0024FgD(SixXuanXuDataSectionBase p1)
	{
		base._0024FgD(p1);
		_0024HGb = p1 as SixXuanXuDataSection;
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024fgD()
	{
		return _0024HGb.m_entryInfos.Values;
	}
}
