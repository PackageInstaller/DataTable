using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbyssReappearDataSectionBase : DataSection
{
	protected readonly Dictionary<int, AbyssReappearLevelInfo> m_recordLevelInfoDict = new Dictionary<int, AbyssReappearLevelInfo>();

	public AbyssReappearLevelInfo _0024qPc(int _1)
	{
		if (m_recordLevelInfoDict.ContainsKey(_1))
		{
			return m_recordLevelInfoDict.get_Item(_1);
		}
		return null;
	}

	public void _0024QPc(int _1)
	{
		if (m_recordLevelInfoDict.ContainsKey(_1))
		{
			m_recordLevelInfoDict.Remove(_1);
		}
	}

	public void _0024rPc(int _1, int _1)
	{
		_0024SPc(_1).TopDamage = _1;
	}

	public void _0024RPc(int _1, int _1)
	{
		_0024SPc(_1).RewardRelatedValue = _1;
	}

	public void _0024sPc(int _1, int _1)
	{
		_0024SPc(_1).ClaimedTopRewardIndex = _1;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_recordLevelInfoDict.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_AbyssReappear;
	}

	protected AbyssReappearLevelInfo _0024SPc(int _1)
	{
		if (!m_recordLevelInfoDict.ContainsKey(_1))
		{
			m_recordLevelInfoDict.set_Item(_1, new AbyssReappearLevelInfo(_1));
		}
		return m_recordLevelInfoDict.get_Item(_1);
	}
}
