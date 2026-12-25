using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaChain : DramaBase
{
	protected int m_currentDramaIndex;

	private readonly List<DramaBase> m_dramaList = new List<DramaBase>();

	public void AddDramas(List<DramaBase> p1)
	{
		m_dramaList.AddRange(p1);
	}

	protected override void OnStart()
	{
		if (m_dramaList.Count > 0)
		{
			m_currentDramaIndex = 0;
			m_dramaList.get_Item(m_currentDramaIndex).Play();
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		DramaBase dramaBase = m_dramaList.get_Item(m_currentDramaIndex);
		if (dramaBase != null)
		{
			dramaBase.Tick(p1);
			if (dramaBase.IsDramaEnd())
			{
				m_currentDramaIndex++;
				if (m_currentDramaIndex == m_dramaList.Count)
				{
					Stop();
				}
				else
				{
					m_dramaList.get_Item(m_currentDramaIndex).Play();
				}
			}
		}
		if (m_dramaList.Count == m_currentDramaIndex)
		{
			mbCheckEnd = true;
		}
	}

	public override void Stop()
	{
		base.Stop();
		foreach (DramaBase drama in m_dramaList)
		{
			drama.Stop();
		}
	}

	public DramaBase FindDramaBase(string p1)
	{
		DramaBase dramaBase = null;
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				dramaBase = ((DramaParallel)drama).FindDramaBase(p1);
			}
			else if (drama is DramaChain)
			{
				dramaBase = ((DramaChain)drama).FindDramaBase(p1);
			}
			else if (drama.Tag != null && drama.Tag.Equals(p1))
			{
				dramaBase = drama;
			}
			if (dramaBase != null)
			{
				return dramaBase;
			}
		}
		return null;
	}

	public T FindDrama<T>() where T : DramaBase
	{
		T val = null;
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				val = ((DramaParallel)drama).FindDrama<T>();
			}
			else if (drama is DramaChain)
			{
				val = ((DramaChain)drama).FindDrama<T>();
			}
			else if (drama is T)
			{
				val = (T)drama;
			}
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	public List<T> FindDramas<T>() where T : DramaBase
	{
		List<T> list = new List<T>();
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				list.AddRange(((DramaParallel)drama).FindDramas<T>());
			}
			else if (drama is DramaChain)
			{
				list.AddRange(((DramaChain)drama).FindDramas<T>());
			}
			else if (drama is T)
			{
				list.Add((T)drama);
			}
		}
		return list;
	}

	public List<DramaBase> GetAllDramas()
	{
		List<DramaBase> list = new List<DramaBase>();
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				list.AddRange(((DramaParallel)drama).GetAllDramas());
			}
			else if (drama is DramaChain)
			{
				list.AddRange(((DramaChain)drama).GetAllDramas());
			}
			else if (!(drama is DramaDelayTime))
			{
				list.Add(drama);
			}
		}
		return list;
	}

	public void Through(Action<DramaBase> p1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			DramaParallel dramaParallel = drama as DramaParallel;
			DramaChain dramaChain = drama as DramaChain;
			if (dramaParallel != null)
			{
				dramaParallel.Through(p1);
			}
			else if (drama is DramaChain)
			{
				dramaChain.Through(p1);
			}
			else
			{
				p1(drama);
			}
		}
	}
}
