using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaManager : MonoSingleton<DramaManager>
{
	private readonly List<DramaTimeline> m_timelineList = new List<DramaTimeline>();

	private readonly Dictionary<ulong, DramaTimeline> m_timelineMap = new Dictionary<ulong, DramaTimeline>();

	private readonly List<DramaTimeline> m_timelineList4TickLoop = new List<DramaTimeline>();

	private readonly List<int> m_removeList = new List<int>();

	private ulong m_dummyTimelineId = 1uL;

	protected override void Init()
	{
		m_timelineMap.Clear();
		m_timelineList.Clear();
	}

	public DramaTimeline CreateDramaTimeline()
	{
		return DramaTimeline.Create();
	}

	public DramaTimelineActor CreateDramaTimelineActor()
	{
		return DramaTimelineActor.Create();
	}

	public bool Register(DramaTimeline p1)
	{
		if (m_timelineMap.ContainsKey(p1.Id))
		{
			return false;
		}
		m_timelineMap.set_Item(p1.Id, p1);
		m_timelineList.Add(p1);
		return true;
	}

	public void UnRegister(DramaTimelineTaskBase p1)
	{
		if (m_timelineMap.ContainsKey(p1.Id))
		{
			m_timelineList.Remove(m_timelineMap.get_Item(p1.Id));
			m_timelineMap.Remove(p1.Id);
		}
	}

	public ulong GetValidID()
	{
		ulong dummyTimelineId = m_dummyTimelineId;
		m_dummyTimelineId++;
		return dummyTimelineId;
	}

	public void PlayTimeline(DramaTimeline p1, Action p2)
	{
		p1.Start(p2);
	}

	public DramaTimeline FindTimeline(ulong p1)
	{
		if (m_timelineMap.ContainsKey(p1))
		{
			return m_timelineMap.get_Item(p1);
		}
		Debug.LogError("[DramaSystem]Timeline is not existed: " + p1);
		return null;
	}

	public void StopTimeline(ulong p1)
	{
		if (m_timelineMap.ContainsKey(p1))
		{
			m_timelineMap.get_Item(p1).Stop();
		}
		else
		{
			Debug.LogError("[DramaSystem]Timeline is not existed: " + p1);
		}
	}

	public void StopAllTimeline()
	{
		for (int i = 0; i < m_timelineList.Count; i++)
		{
			if (m_timelineList.get_Item(i) != null && m_timelineList.get_Item(i).State != UnitState.Stopped)
			{
				m_timelineList.get_Item(i).Stop();
			}
		}
	}

	protected void LateUpdate()
	{
		m_removeList.Clear();
		for (int num = m_timelineList.Count - 1; num >= 0; num--)
		{
			if (m_timelineList.get_Item(num) != null && m_timelineList.get_Item(num).State == UnitState.Stopped)
			{
				m_removeList.Add(num);
			}
		}
		foreach (int remove in m_removeList)
		{
			m_timelineMap.Remove(m_timelineList.get_Item(remove).Id);
			m_timelineList.get_Item(remove).Release();
			m_timelineList.RemoveAt(remove);
		}
	}

	protected void Update()
	{
		foreach (DramaTimeline timeline in m_timelineList)
		{
			m_timelineList4TickLoop.Add(timeline);
		}
		foreach (DramaTimeline item in m_timelineList4TickLoop)
		{
			item.Tick(Time.deltaTime);
		}
		m_timelineList4TickLoop.Clear();
	}

	public DramaBase FindDramaBase(ulong p1, string p2)
	{
		return FindTimeline(p1)?.FindDramaBase(p2);
	}
}
