using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BackFlowDataContainerBase : IBackFlowDataContainerBase
{
	private BackFlowDataSectionBase _0024bsb;

	public virtual void _0024xfD(BackFlowDataSectionBase p1)
	{
		_0024bsb = p1;
	}

	public int _0024tue()
	{
		return _0024bsb.m_headlinesInfo.ActivityId;
	}

	public void _0024Tue(int p1)
	{
		_0024bsb.m_headlinesInfo.ActivityId = p1;
		_0024bsb._0024wHd();
	}

	public List<int> _0024uue()
	{
		return _0024bsb.m_headlinesInfo.ItemIds;
	}

	public void _0024Uue(List<int> p1)
	{
		_0024bsb.m_headlinesInfo.ItemIds.Clear();
		if (p1 != null && p1.Count > 0)
		{
			_0024bsb.m_headlinesInfo.ItemIds.AddRange(p1);
		}
		_0024bsb._0024wHd();
	}

	public List<int> _0024vue()
	{
		return _0024bsb.m_headlinesInfo.ReceivedRewardItemIds;
	}

	public void _0024Vue(int p1)
	{
		_0024bsb.m_headlinesInfo.ReceivedRewardItemIds.Add(p1);
		_0024bsb._0024wHd();
	}

	public void _0024wue()
	{
		_0024bsb.m_headlinesInfo.ReceivedRewardItemIds.Clear();
		_0024bsb._0024wHd();
	}
}
