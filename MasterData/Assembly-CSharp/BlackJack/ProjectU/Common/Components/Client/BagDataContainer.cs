using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class BagDataContainer : BagDataContainerBase, IBagDataContainer, IBagDataContainerBase
{
	public bool _0024yzd(long _1, List<CommonPropertyInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			DebugUtility._0024Odb("soul instance id:{0} UpdateSoulProperties properties is null!");
			return false;
		}
		SoulItemInfo soulItemInfo = _0024OMe<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			DebugUtility._0024Odb("soul instance id:{0} find failed!");
			return false;
		}
		soulItemInfo.AdvanceProperties.Clear();
		soulItemInfo.AdvanceProperties.AddRange(_1);
		_0024VMe(soulItemInfo);
		return true;
	}

	public void _0024Yzd(long _1)
	{
		BagItem bagItem = _0024OMe<BagItem>(_1);
		if (bagItem != null)
		{
			_0024QMe(_1, bagItem.m_count);
		}
	}

	public IEnumerable<int> _0024zzd()
	{
		return m_dsBase.m_handbook.Keys;
	}
}
