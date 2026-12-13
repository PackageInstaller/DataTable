using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class WuDaoCupDataContainer : WuDaoCupDataContainerBase, IWuDaoCupDataContainer, IWuDaoCupDataContainerBase
{
	private WuDaoCupDataSection _0024seb;

	public override void _0024taD(WuDaoCupDataSectionBase _1)
	{
		base._0024taD(_1);
		_0024seb = _1 as WuDaoCupDataSection;
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024SaD()
	{
		return _0024seb.m_entryInfos.Values;
	}
}
