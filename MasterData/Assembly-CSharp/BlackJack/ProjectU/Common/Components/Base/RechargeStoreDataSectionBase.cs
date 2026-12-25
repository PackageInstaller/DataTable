using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RechargeStoreDataSectionBase : DataSection
{
	protected HashSet<int> m_alreadyBoughtIds = new HashSet<int>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_RechargeStore;
	}

	public override void ClearInitedData()
	{
		m_alreadyBoughtIds.Clear();
	}

	public void _0024IWc(int p1)
	{
		if (m_alreadyBoughtIds.Add(p1))
		{
			_0024wHd();
		}
	}

	public bool _0024jWc(int p1)
	{
		return !m_alreadyBoughtIds.Contains(p1);
	}

	public void _0024JWc()
	{
		if (m_alreadyBoughtIds.Count != 0)
		{
			m_alreadyBoughtIds.Clear();
			_0024wHd();
		}
	}
}
