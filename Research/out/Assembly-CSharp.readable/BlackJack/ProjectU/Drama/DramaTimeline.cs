using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaTimeline : DramaTimelineTaskBase
{
	protected List<DramaSequence> m_dramaSequenceList = new List<DramaSequence>();

	private Action m_onTimelineEnd;

	public Action actionOnPlayAnimChanged;

	protected DramaManager m_dramaManager;

	public DramaTimeline()
		: base(0uL)
	{
	}

	protected DramaTimeline(ulong p1)
		: base(p1)
	{
		m_dramaManager = MonoSingleton<DramaManager>.Instance;
	}

	public static DramaTimeline Create()
	{
		return new DramaTimeline(MonoSingleton<DramaManager>.Instance.GetValidID());
	}

	protected override bool OnStart(Action p1)
	{
		m_onTimelineEnd = p1;
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			dramaSequence.Start();
		}
		return true;
	}

	protected override bool OnReStart()
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			dramaSequence.ReStart();
		}
		return true;
	}

	protected override void OnTick(float p1)
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			dramaSequence.Tick(p1);
		}
		bool flag = true;
		foreach (DramaSequence dramaSequence2 in m_dramaSequenceList)
		{
			if (dramaSequence2.State != SequenceState.Stopped)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			Stop();
		}
	}

	protected override void OnStop()
	{
		m_dramaManager.UnRegister(this);
		CallActionOnTimeLineEnd();
	}

	public void CallActionOnTimeLineEnd()
	{
		if (m_onTimelineEnd != null)
		{
			Action onTimelineEnd = m_onTimelineEnd;
			m_onTimelineEnd = null;
			onTimelineEnd();
		}
	}

	protected override bool Register()
	{
		if (!m_dramaManager.Register(this))
		{
			Debug.LogError("Please Check DramaManager GetValidID Method!");
			return false;
		}
		return true;
	}

	public void AddDramaSequence(DramaSequence p1)
	{
		m_dramaSequenceList.Add(p1);
		p1.TimelineId = Id;
		p1.Timeline = this;
	}

	public void Release()
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			dramaSequence?.Release();
		}
	}

	public DramaBase FindDramaBase(string p1)
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			if (dramaSequence != null)
			{
				DramaBase dramaBase = dramaSequence.FindDramaBase(p1);
				if (dramaBase != null)
				{
					return dramaBase;
				}
			}
		}
		return null;
	}

	public List<T> FindDramaBaseList<T>(string p1) where T : DramaBase
	{
		return FindDramas<T>().FindAll((T val) => val.Tag == p1);
	}

	public T FindDrama<T>() where T : DramaBase
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			if (dramaSequence != null)
			{
				T val = dramaSequence.FindDrama<T>();
				if (val != null)
				{
					return val;
				}
			}
		}
		return null;
	}

	public DramaParallel FindParallelContains(DramaBase p1)
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			if (dramaSequence != null)
			{
				DramaParallel dramaParallel = dramaSequence.FindParallelContains(p1);
				if (dramaParallel != null)
				{
					return dramaParallel;
				}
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
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			if (dramaSequence == null)
			{
				continue;
			}
			BattleObjectPool.BattleObjectPoolHandle battleObjectPoolHandle = Singleton<BattleObjectPool>.Instance.FetchWithHandle<List<T>>();
			try
			{
				List<T> p2 = battleObjectPoolHandle.m_data as List<T>;
				dramaSequence.FindDramas(ref p2);
				if (p2.Count > 0)
				{
					p1.AddRange(p2);
				}
			}
			finally
			{
				((IDisposable)battleObjectPoolHandle/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	public List<T> FindDramas<T>() where T : DramaBase
	{
		List<T> list = new List<T>();
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			if (dramaSequence != null)
			{
				List<T> list2 = dramaSequence.FindDramas<T>();
				if (list2.Count > 0)
				{
					list.AddRange(list2);
				}
			}
		}
		return list;
	}

	public List<DramaBase> FindAllDramas()
	{
		List<DramaBase> list = new List<DramaBase>();
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			if (dramaSequence != null)
			{
				List<DramaBase> allDramas = dramaSequence.GetAllDramas();
				if (allDramas.Count > 0)
				{
					list.AddRange(allDramas);
				}
			}
		}
		return list;
	}

	public void Through(Action<DramaBase> p1)
	{
		foreach (DramaSequence dramaSequence in m_dramaSequenceList)
		{
			dramaSequence?.Through(p1);
		}
	}

	public void NotifyAnimEnd()
	{
		if (actionOnPlayAnimChanged != null)
		{
			actionOnPlayAnimChanged();
		}
	}
}
