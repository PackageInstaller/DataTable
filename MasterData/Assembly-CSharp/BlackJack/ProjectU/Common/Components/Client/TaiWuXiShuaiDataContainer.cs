using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TaiWuXiShuaiDataContainer : TaiWuXiShuaiDataContainerBase, ITaiWuXiShuaiDataContainer, ITaiWuXiShuaiDataContainerBase
{
	private TaiWuXiShuaiDataSection _0024peb;

	public double _0024MaD()
	{
		return _0024peb.m_serverUtcOffsetHours;
	}

	public override void _0024NaD(TaiWuXiShuaiDataSectionBase _1)
	{
		base._0024NaD(_1);
		_0024peb = _1 as TaiWuXiShuaiDataSection;
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024naD()
	{
		return _0024peb.m_entryInfos.Values;
	}
}
