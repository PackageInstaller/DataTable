using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class WuDaoCupDataContainer : WuDaoCupDataContainerBase, IWuDaoCupDataContainer, IWuDaoCupDataContainerBase
{
	private WuDaoCupDataSection _0024Qgb;

	public override void _0024RfD(WuDaoCupDataSectionBase _1)
	{
		base._0024RfD(_1);
		_0024Qgb = _1 as WuDaoCupDataSection;
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024rfD()
	{
		return _0024Qgb.m_entryInfos.Values;
	}
}
