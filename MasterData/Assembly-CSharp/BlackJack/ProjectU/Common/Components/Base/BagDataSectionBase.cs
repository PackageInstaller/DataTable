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

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Bag;
	}

	public override void ClearInitedData()
	{
		m_instanceId2CacheIndex.Clear();
		m_bagUpdateCache._0024KNb();
		m_soulRemakeWaitSelectItems.Clear();
		m_handbook.Clear();
		LockedFragmentIds.Clear();
	}

	public void _0024Svc(BagItem p1)
	{
		int value = m_bagUpdateCache._0024GNb(p1);
		m_instanceId2CacheIndex.Add(p1.InstanceId, value);
	}
}
