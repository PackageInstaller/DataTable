using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbyssReappearDataSectionBase : DataSection
{
	protected readonly Dictionary<int, AbyssReappearLevelInfo> m_recordLevelInfoDict = new Dictionary<int, AbyssReappearLevelInfo>();

	public AbyssReappearLevelInfo _0024gvc(int p1)
	{
		if (m_recordLevelInfoDict.ContainsKey(p1))
		{
			return m_recordLevelInfoDict.get_Item(p1);
		}
		return null;
	}

	public void _0024Gvc(int p1)
	{
		if (m_recordLevelInfoDict.ContainsKey(p1))
		{
			m_recordLevelInfoDict.Remove(p1);
		}
	}

	public void _0024hvc(int p1, int p2)
	{
		_0024Ivc(p1).TopDamage = p2;
	}

	public void _0024Hvc(int p1, int p2)
	{
		_0024Ivc(p1).RewardRelatedValue = p2;
	}

	public void _0024ivc(int p1, int p2)
	{
		_0024Ivc(p1).ClaimedTopRewardIndex = p2;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_recordLevelInfoDict.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_AbyssReappear;
	}

	protected AbyssReappearLevelInfo _0024Ivc(int p1)
	{
		if (!m_recordLevelInfoDict.ContainsKey(p1))
		{
			m_recordLevelInfoDict.set_Item(p1, new AbyssReappearLevelInfo(p1));
		}
		return m_recordLevelInfoDict.get_Item(p1);
	}
}
