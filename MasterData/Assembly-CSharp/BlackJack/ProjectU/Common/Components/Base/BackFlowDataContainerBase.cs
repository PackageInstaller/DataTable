using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BackFlowDataContainerBase : IBackFlowDataContainerBase
{
	private BackFlowDataSectionBase _0024ERb;

	public virtual void _0024veD(BackFlowDataSectionBase _1)
	{
		_0024ERb = _1;
	}

	public int _0024ete()
	{
		return _0024ERb.m_headlinesInfo.ActivityId;
	}

	public void _0024Ete(int _1)
	{
		_0024ERb.m_headlinesInfo.ActivityId = _1;
		_0024ERb._0024uGd();
	}

	public List<int> _0024fte()
	{
		return _0024ERb.m_headlinesInfo.ItemIds;
	}

	public void _0024Fte(List<int> _1)
	{
		_0024ERb.m_headlinesInfo.ItemIds.Clear();
		if (_1 != null && _1.Count > 0)
		{
			_0024ERb.m_headlinesInfo.ItemIds.AddRange(_1);
		}
		_0024ERb._0024uGd();
	}

	public List<int> _0024gte()
	{
		return _0024ERb.m_headlinesInfo.ReceivedRewardItemIds;
	}

	public void _0024Gte(int _1)
	{
		_0024ERb.m_headlinesInfo.ReceivedRewardItemIds.Add(_1);
		_0024ERb._0024uGd();
	}

	public void _0024hte()
	{
		_0024ERb.m_headlinesInfo.ReceivedRewardItemIds.Clear();
		_0024ERb._0024uGd();
	}
}
