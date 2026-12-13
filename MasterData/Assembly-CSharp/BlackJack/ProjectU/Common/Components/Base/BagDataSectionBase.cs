using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BagDataSectionBase : DataSection
{
	public UpdateCacheList<BagItem> m_bagUpdateCache = new UpdateCacheList<BagItem>();

	public Dictionary<long, int> m_instanceId2CacheIndex = new Dictionary<long, int>();

	public List<SoulRemakeWaitSelectItemInfo> m_soulRemakeWaitSelectItems = new List<SoulRemakeWaitSelectItemInfo>();

	public int m_soulRefineLuckValue;

	public Dictionary<int, DateTime> m_handbook = new Dictionary<int, DateTime>();

	public int m_soulExtraCapacity;

	public HashSet<int> LockedFragmentIds = new HashSet<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Bag;
	}

	public override void ClearInitedData()
	{
		m_instanceId2CacheIndex.Clear();
		m_bagUpdateCache._0024Enb();
		m_soulRemakeWaitSelectItems.Clear();
		m_handbook.Clear();
		LockedFragmentIds.Clear();
	}

	public void _0024Xuc(BagItem _1)
	{
		int value = m_bagUpdateCache._0024Anb(_1);
		m_instanceId2CacheIndex.Add(_1.InstanceId, value);
	}
}
