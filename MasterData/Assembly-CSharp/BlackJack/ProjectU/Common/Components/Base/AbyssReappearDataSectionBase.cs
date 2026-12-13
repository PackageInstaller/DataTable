using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbyssReappearDataSectionBase : DataSection
{
	protected readonly Dictionary<int, AbyssReappearLevelInfo> m_recordLevelInfoDict = new Dictionary<int, AbyssReappearLevelInfo>();

	public AbyssReappearLevelInfo _0024luc(int _1)
	{
		if (m_recordLevelInfoDict.ContainsKey(_1))
		{
			return m_recordLevelInfoDict.get_Item(_1);
		}
		return null;
	}

	public void _0024Luc(int _1)
	{
		if (m_recordLevelInfoDict.ContainsKey(_1))
		{
			m_recordLevelInfoDict.Remove(_1);
		}
	}

	public void _0024muc(int _1, int _1)
	{
		_0024Nuc(_1).TopDamage = _1;
	}

	public void _0024Muc(int _1, int _1)
	{
		_0024Nuc(_1).RewardRelatedValue = _1;
	}

	public void _0024nuc(int _1, int _1)
	{
		_0024Nuc(_1).ClaimedTopRewardIndex = _1;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_recordLevelInfoDict.Clear();
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_AbyssReappear;
	}

	protected AbyssReappearLevelInfo _0024Nuc(int _1)
	{
		if (!m_recordLevelInfoDict.ContainsKey(_1))
		{
			m_recordLevelInfoDict.set_Item(_1, new AbyssReappearLevelInfo(_1));
		}
		return m_recordLevelInfoDict.get_Item(_1);
	}
}
