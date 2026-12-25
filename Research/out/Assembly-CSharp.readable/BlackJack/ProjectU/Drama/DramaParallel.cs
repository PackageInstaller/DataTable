using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Drama;

public class DramaParallel : DramaBase
{
	private int m_dramaParamListId;

	private List<DramaBase> m_dramaList = new List<DramaBase>();

	public int DramaParamListId => m_dramaParamListId;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "ParallelId")
		{
			p2 = m_dramaParamListId;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "ParallelId")
		{
			m_dramaParamListId = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	public void AddDramas(List<DramaBase> p1)
	{
		m_dramaList.AddRange(p1);
	}

	protected override void OnStart()
	{
		foreach (DramaBase drama in m_dramaList)
		{
			drama.Play();
		}
		base.OnStart();
	}

	public override void ReStart()
	{
		foreach (DramaBase drama in m_dramaList)
		{
			drama.ReStart();
		}
		base.ReStart();
	}

	protected override void OnTick(float p1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			drama.Tick(p1);
		}
		bool flag = true;
		foreach (DramaBase drama2 in m_dramaList)
		{
			if (!drama2.IsDramaEnd())
			{
				flag = false;
				break;
			}
		}
		if (flag)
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

	public bool Contains(DramaBase p1)
	{
		foreach (DramaBase drama in m_dramaList)
		{
			if (drama == p1)
			{
				return true;
			}
		}
		return false;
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

	public new DramaBase CreateDrama(E_DramaType p1)
	{
		DramaBase dramaBase = DramaBase.CreateDrama(p1);
		if (dramaBase != null)
		{
			AppendDrama(dramaBase);
		}
		return dramaBase;
	}

	public void AppendDrama(DramaBase p1)
	{
		p1.Seq = Seq;
		m_dramaList.Add(p1);
	}
}
