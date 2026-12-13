using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TaiWuXiShuaiDataContainer : TaiWuXiShuaiDataContainerBase, ITaiWuXiShuaiDataContainer, ITaiWuXiShuaiDataContainerBase
{
	private TaiWuXiShuaiDataSection _0024ngb;

	public double _0024kfD()
	{
		return _0024ngb.m_serverUtcOffsetHours;
	}

	public override void _0024lfD(TaiWuXiShuaiDataSectionBase _1)
	{
		base._0024lfD(_1);
		_0024ngb = _1 as TaiWuXiShuaiDataSection;
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024KfD()
	{
		return _0024ngb.m_entryInfos.Values;
	}
}
