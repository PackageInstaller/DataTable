using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TaiWuXiShuaiDataContainer : TaiWuXiShuaiDataContainerBase, ITaiWuXiShuaiDataContainer, ITaiWuXiShuaiDataContainerBase
{
	private TaiWuXiShuaiDataSection _0024KGb;

	public double _0024mgD()
	{
		return _0024KGb.m_serverUtcOffsetHours;
	}

	public override void _0024ngD(TaiWuXiShuaiDataSectionBase p1)
	{
		base._0024ngD(p1);
		_0024KGb = p1 as TaiWuXiShuaiDataSection;
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024MgD()
	{
		return _0024KGb.m_entryInfos.Values;
	}
}
