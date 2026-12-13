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

	public void Tick(float _1)
	{
		if (m_curDramaIndex >= m_dramaList.Count)
		{
			return;
		}
		DramaBase dramaBase = m_dramaList.get_Item(m_curDramaIndex);
		dramaBase.Tick(_1);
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

	public DramaBase CreateDrama(DramaBase.E_DramaType _1)
	{
		DramaBase dramaBase = DramaBase.CreateDrama(_1);
		if (dramaBase != null)
		{
			AppendDrama(dramaBase);
		}
		return dramaBase;
	}

	public DramaBase GetOrAddDelayDrama(float _1)
	{
		DramaBase dramaBase = CreateDrama(DramaBase.E_DramaType.E_TimeDelay);
		dramaBase.Tag = "empty";
		dramaBase.Set("duration", _1);
		dramaBase.ParseData();
		return dramaBase;
	}

	public void AppendDrama(DramaBase _1)
	{
		_1.Seq = this;
		m_dramaList.Add(_1);
	}

	public DramaBase CreateDramaFromParamContext(DramaParamContext _1)
	{
		DramaBase dramaBase = CreateDrama(_1.meDramaType);
		if (dramaBase != null)
		{
			dramaBase.Tag = _1.msTag;
			_1.SetCtx(dramaBase);
			dramaBase.ParseData();
		}
		return dramaBase;
	}

	public DramaBase CreateDramaFromParamContext(DramaSequenceAnimationWrap.DramaParam _1, GameObject _1)
	{
		DramaBase dramaBase = DramaBase.CreateDrama(_1.m_dramaType);
		if (dramaBase != null)
		{
			dramaBase.Seq = this;
			dramaBase.Tag = _1.m_tag;
			_1.GetCtx(dramaBase);
			if (_1 != null)
			{
				dramaBase.Set("actorRoot", _1);
			}
			dramaBase.ParseData();
		}
		return dramaBase;
	}

	public DramaBase FindDramaBase(string _1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				return ((DramaParallel)drama).FindDramaBase(_1);
			}
			if (drama is DramaChain)
			{
				return ((DramaChain)drama).FindDramaBase(_1);
			}
			if (drama.Tag != null && drama.Tag.Equals(_1))
			{
				return drama;
			}
		}
		return null;
	}

	public DramaParallel FindParallelContains(DramaBase _1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel && ((DramaParallel)drama).Contains(_1))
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

	public void FindDramas<T>(ref List<T> _1) where T : DramaBase
	{
		if (_1 == null)
		{
			Debug.LogError("dramas==null");
			return;
		}
		_1.Clear();
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				_1.AddRange(((DramaParallel)drama).FindDramas<T>());
			}
			else if (drama is DramaChain)
			{
				_1.AddRange(((DramaChain)drama).FindDramas<T>());
			}
			else if (drama is T item)
			{
				_1.Add(item);
			}
		}
	}

	public List<T> FindDramas<T>() where T : DramaBase
	{
		List<T>  = new List<T>();
		FindDramas(ref );
		return ;
	}

	public void GetAllDramas(ref List<DramaBase> _1)
	{
		if (_1 == null)
		{
			Debug.LogError("dramaList==null");
			return;
		}
		_1.Clear();
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama is DramaParallel)
			{
				_1.AddRange(((DramaParallel)drama).GetAllDramas());
			}
			else if (drama is DramaChain)
			{
				_1.AddRange(((DramaChain)drama).GetAllDramas());
			}
			else if (!(drama is DramaDelayTime))
			{
				_1.Add(drama);
			}
		}
	}

	public List<DramaBase> GetAllDramas()
	{
		List<DramaBase>  = new List<DramaBase>();
		GetAllDramas(ref );
		return ;
	}

	public void Through(Action<DramaBase> _1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			DramaParallel dramaParallel = drama as DramaParallel;
			DramaChain dramaChain = drama as DramaChain;
			if (dramaParallel != null)
			{
				dramaParallel.Through(_1);
			}
			else if (drama is DramaChain)
			{
				dramaChain.Through(_1);
			}
			else
			{
				_1(drama);
			}
		}
	}
}
