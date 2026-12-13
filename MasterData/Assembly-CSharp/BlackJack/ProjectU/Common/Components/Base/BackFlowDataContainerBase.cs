using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BackFlowDataContainerBase : IBackFlowDataContainerBase
{
	private BackFlowDataSectionBase _0024iOb;

	public virtual void _0024Xzd(BackFlowDataSectionBase _1)
	{
		_0024iOb = _1;
	}

	public int _0024kMe()
	{
		return _0024iOb.m_headlinesInfo.ActivityId;
	}

	public void _0024KMe(int _1)
	{
		_0024iOb.m_headlinesInfo.ActivityId = _1;
		_0024iOb._0024scd();
	}

	public List<int> _0024lMe()
	{
		return _0024iOb.m_headlinesInfo.ItemIds;
	}

	public void _0024LMe(List<int> _1)
	{
		_0024iOb.m_headlinesInfo.ItemIds.Clear();
		if (_1 != null && _1.Count > 0)
		{
			_0024iOb.m_headlinesInfo.ItemIds.AddRange(_1);
		}
		_0024iOb._0024scd();
	}

	public List<int> _0024mMe()
	{
		return _0024iOb.m_headlinesInfo.ReceivedRewardItemIds;
	}

	public void _0024MMe(int _1)
	{
		_0024iOb.m_headlinesInfo.ReceivedRewardItemIds.Add(_1);
		_0024iOb._0024scd();
	}

	public void _0024nMe()
	{
		_0024iOb.m_headlinesInfo.ReceivedRewardItemIds.Clear();
		_0024iOb._0024scd();
	}
}
