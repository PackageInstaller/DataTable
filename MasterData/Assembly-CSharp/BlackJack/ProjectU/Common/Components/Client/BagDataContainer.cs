using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class BagDataContainer : BagDataContainerBase, IBagDataContainer, IBagDataContainerBase
{
	public bool _0024XfD(long p1, List<CommonPropertyInfo> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			DebugUtility._0024VDb("soul instance id:{0} UpdateSoulProperties properties is null!");
			return false;
		}
		SoulItemInfo soulItemInfo = _0024Xue<SoulItemInfo>(p1);
		if (soulItemInfo == null)
		{
			DebugUtility._0024VDb("soul instance id:{0} find failed!");
			return false;
		}
		soulItemInfo.AdvanceProperties.Clear();
		soulItemInfo.AdvanceProperties.AddRange(p2);
		_0024EUe(soulItemInfo);
		return true;
	}

	public void _0024yfD(long p1)
	{
		BagItem bagItem = _0024Xue<BagItem>(p1);
		if (bagItem != null)
		{
			_0024Zue(p1, bagItem.m_count);
		}
	}

	public IEnumerable<int> _0024YfD()
	{
		return m_dsBase.m_handbook.Keys;
	}
}
