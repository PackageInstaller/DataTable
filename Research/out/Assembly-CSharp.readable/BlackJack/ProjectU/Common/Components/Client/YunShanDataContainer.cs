using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class YunShanDataContainer : YunShanDataContainerBase, IYunShanDataContainer, IYunShanDataContainerBase
{
	private YunShanDataSection _0024pGb;

	public override void _0024WgD(YunShanDataSectionBase p1)
	{
		base._0024WgD(p1);
		_0024pGb = p1 as YunShanDataSection;
	}

	public IEnumerable<YunShanGuardInfo> _0024vgD(int p1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			yield break;
		}
		foreach (YunShanGuardInfo value in yunShanEntryInfo.Guards.Values)
		{
			yield return value;
		}
	}

	public YunShanGuardInfo _0024VgD(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return null;
		}
		yunShanEntryInfo.Guards.TryGetValue(p2, out var value);
		return value;
	}

	public YunShanClientData _0024wgD(int p1)
	{
		return _0024fvc(p1)?.ClientData;
	}
}
