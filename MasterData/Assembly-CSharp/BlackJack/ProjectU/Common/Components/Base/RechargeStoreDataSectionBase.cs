using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RechargeStoreDataSectionBase : DataSection
{
	protected HashSet<int> m_alreadyBoughtIds = new HashSet<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_RechargeStore;
	}

	public override void ClearInitedData()
	{
		m_alreadyBoughtIds.Clear();
	}

	public void _0024NVc(int _1)
	{
		if (m_alreadyBoughtIds.Add(_1))
		{
			_0024uGd();
		}
	}

	public bool _0024oVc(int _1)
	{
		return !m_alreadyBoughtIds.Contains(_1);
	}

	public void _0024OVc()
	{
		if (m_alreadyBoughtIds.Count != 0)
		{
			m_alreadyBoughtIds.Clear();
			_0024uGd();
		}
	}
}
