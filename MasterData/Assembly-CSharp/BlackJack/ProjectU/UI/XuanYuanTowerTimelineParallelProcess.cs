using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class XuanYuanTowerTimelineParallelProcess
{
	private List<XuanYuanTowerTimelineProcessInfoBase> m_tmpList = new List<XuanYuanTowerTimelineProcessInfoBase>();

	private List<XuanYuanTowerTimelineProcessInfoBase> m_childList;

	public Action m_onEnd;

	public void AddChild(XuanYuanTowerTimelineProcessInfoBase p1)
	{
		if (p1 != null)
		{
			if (m_childList == null)
			{
				m_childList = new List<XuanYuanTowerTimelineProcessInfoBase>();
			}
			m_childList.Add(p1);
		}
	}

	public List<XuanYuanTowerTimelineProcessInfoBase> GetProcessingList()
	{
		m_tmpList.Clear();
		int num = ((m_childList != null) ? m_childList.Count : 0);
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			XuanYuanTowerTimelineProcessInfoBase xuanYuanTowerTimelineProcessInfoBase = m_childList.get_Item(num2);
			if (xuanYuanTowerTimelineProcessInfoBase.m_time > 0f && xuanYuanTowerTimelineProcessInfoBase.m_time >= xuanYuanTowerTimelineProcessInfoBase.m_delay + xuanYuanTowerTimelineProcessInfoBase.m_duration)
			{
				m_childList.RemoveAt(num2);
			}
		}
		num = ((m_childList != null) ? m_childList.Count : 0);
		for (int i = 0; i < num; i++)
		{
			m_tmpList.Add(m_childList.get_Item(i));
		}
		return m_tmpList;
	}

	public void Clear()
	{
		if (m_childList != null)
		{
			m_childList.Clear();
		}
	}
}
