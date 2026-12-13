using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SixXuanXuDataContainer : SixXuanXuDataContainerBase, ISixXuanXuDataContainer, ISixXuanXuDataContainerBase
{
	private SixXuanXuDataSection _0024kgb;

	public override void _0024DfD(SixXuanXuDataSectionBase _1)
	{
		base._0024DfD(_1);
		_0024kgb = _1 as SixXuanXuDataSection;
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024dfD()
	{
		return _0024kgb.m_entryInfos.Values;
	}
}
