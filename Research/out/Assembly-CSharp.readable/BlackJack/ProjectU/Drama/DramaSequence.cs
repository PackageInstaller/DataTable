using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSequence
{
	private readonly List<DramaBase> m_dramaList = new List<DramaBase>();

	private int m_curDramaIndex;

	public SequenceState State { get; private set; }

	public ulong TimelineId { get; set; }

	public DramaTimeline Timeline { get; set; }

	public DramaSequence()
	{
		State = SequenceState.Init;
	}

	public void Start()
	{
		State = SequenceState.Running;
		if (m_dramaList.Count > 0)
		{
			m_curDramaIndex = 0;
			m_dramaList.get_Item(m_curDramaIndex).Play();
		}
	}

	public void ReStart()
	{
		State = SequenceState.Init;
		if (m_dramaList.Count <= 0)
		{
			return;
		}
		foreach (DramaBase drama in m_dramaList)
		{
			drama.ReStart();
		}
		m_curDramaIndex = 0;
	}

	public void Stop()
	{
		State = SequenceState.Stopped;
		foreach (DramaBase drama in m_dramaList)
		{
			drama.Stop();
		}
	}

	public void Tick(float p1)
	{
		if (m_curDramaIndex >= m_dramaList.Count)
		{
			return;
		}
		DramaBase dramaBase = m_dramaList.get_Item(m_curDramaIndex);
		dramaBase.Tick(p1);
		if (dramaBase.IsDramaEnd())
		{
			m_curDramaIndex++;
			if (m_curDramaIndex == m_dramaList.Count)
			{
				Stop();
			}
			else
			{
				m_dramaList.get_Item(m_curDramaIndex).Play();
			}
		}
	}

	public void Release()
	{
		foreach (DramaBase drama in m_dramaList)
		{
			drama?.Release();
		}
	}

	public DramaBase CreateDrama(DramaBase.E_DramaType p1)
	{
		DramaBase dramaBase = DramaBase.CreateDrama(p1);
		if (dramaBase != null)
		{
			AppendDrama(dramaBase);
		}
		return dramaBase;
	}

	public DramaBase GetOrAddDelayDrama(float p1)
	{
		DramaBase dramaBase = CreateDrama(DramaBase.E_DramaType.E_TimeDelay);
		dramaBase.Tag = "empty";
		dramaBase.Set("duration", p1);
		dramaBase.ParseData();
		return dramaBase;
	}

	public void AppendDrama(DramaBase p1)
	{
		p1.Seq = this;
		m_dramaList.Add(p1);
	}

	public DramaBase CreateDramaFromParamContext(DramaParamContext p1)
	{
		DramaBase dramaBase = CreateDrama(p1.meDramaType);
		if (dramaBase != null)
		{
			dramaBase.Tag = p1.msTag;
			p1.SetCtx(dramaBase);
			dramaBase.ParseData();
		}
		return dramaBase;
	}

	public DramaBase CreateDramaFromParamContext(DramaSequenceAnimationWrap.DramaParam p1, GameObject p2)
	{
		DramaBase dramaBase = DramaBase.CreateDrama(p1.m_dramaType);
		if (dramaBase != null)
		{
			dramaBase.Seq = this;
			dramaBase.Tag = p1.m_tag;
			p1.GetCtx(dramaBase);
			if (p2 != null)
			{
				dramaBase.Set("actorRoot", p2);
			}
			dramaBase.ParseData();
		}
		return dramaBase;
	}

	public DramaBase FindDramaBase(string p1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				return ((DramaParallel)drama).FindDramaBase(p1);
			}
			if (drama is DramaChain)
			{
				return ((DramaChain)drama).FindDramaBase(p1);
			}
			if (drama.Tag != null && drama.Tag.Equals(p1))
			{
				return drama;
			}
		}
		return null;
	}

	public DramaParallel FindParallelContains(DramaBase p1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel && ((DramaParallel)drama).Contains(p1))
			{
				return (DramaParallel)drama;
			}
		}
		return null;
	}

	public T FindDrama<T>() where T : DramaBase
	{
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				return ((DramaParallel)drama).FindDrama<T>();
			}
			if (drama is DramaChain)
			{
				return ((DramaChain)drama).FindDrama<T>();
			}
			if (drama is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void FindDramas<T>(ref List<T> p1) where T : DramaBase
	{
		if (p1 == null)
		{
			Debug.LogError("dramas==null");
			return;
		}
		p1.Clear();
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				p1.AddRange(((DramaParallel)drama).FindDramas<T>());
			}
			else if (drama is DramaChain)
			{
				p1.AddRange(((DramaChain)drama).FindDramas<T>());
			}
			else if (drama is T item)
			{
				p1.Add(item);
			}
		}
	}

	public List<T> FindDramas<T>() where T : DramaBase
	{
		List<T> p = new List<T>();
		FindDramas(ref p);
		return p;
	}

	public void GetAllDramas(ref List<DramaBase> p1)
	{
		if (p1 == null)
		{
			Debug.LogError("dramaList==null");
			return;
		}
		p1.Clear();
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				p1.AddRange(((DramaParallel)drama).GetAllDramas());
			}
			else if (drama is DramaChain)
			{
				p1.AddRange(((DramaChain)drama).GetAllDramas());
			}
			else if (!(drama is DramaDelayTime))
			{
				p1.Add(drama);
			}
		}
	}

	public List<DramaBase> GetAllDramas()
	{
		List<DramaBase> p = new List<DramaBase>();
		GetAllDramas(ref p);
		return p;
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
