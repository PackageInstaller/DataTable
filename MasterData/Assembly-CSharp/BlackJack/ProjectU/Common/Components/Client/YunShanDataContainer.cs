using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class YunShanDataContainer : YunShanDataContainerBase, IYunShanDataContainer, IYunShanDataContainerBase
{
	private YunShanDataSection _0024teb;

	public override void _0024waD(YunShanDataSectionBase _1)
	{
		base._0024waD(_1);
		_0024teb = _1 as YunShanDataSection;
	}

	public IEnumerable<YunShanGuardInfo> _0024UaD(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null)
		{
			yield break;
		}
		foreach (YunShanGuardInfo value in yunShanEntryInfo.Guards.Values)
		{
			yield return value;
		}
	}

	public YunShanGuardInfo _0024vaD(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null)
		{
			return null;
		}
		yunShanEntryInfo.Guards.TryGetValue(_1, out var value);
		return value;
	}

	public YunShanClientData _0024VaD(int _1)
	{
		return _0024pPc(_1)?.ClientData;
	}
}
