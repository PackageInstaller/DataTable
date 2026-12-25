using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class WuDaoCupDataContainer : WuDaoCupDataContainerBase, IWuDaoCupDataContainer, IWuDaoCupDataContainerBase
{
	private WuDaoCupDataSection _0024oGb;

	public override void _0024TgD(WuDaoCupDataSectionBase p1)
	{
		base._0024TgD(p1);
		_0024oGb = p1 as WuDaoCupDataSection;
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024tgD()
	{
		return _0024oGb.m_entryInfos.Values;
	}
}
