using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.TAT.Common;

public class CTimerManager : Singleton<CTimerManager>
{
	private List<CTimer> m_actives;

	private ArrayList m_activesTemp;

	public CTimerManager()
	{
		m_actives = new List<CTimer>();
		m_activesTemp = new ArrayList();
	}

	public CTimer Allocate(CTimer.CCallback p1, float p2 = 0f, float p3 = 0f)
	{
		CTimer cTimer = ObjectPool<CTimer>.Get();
		m_actives.Add(cTimer);
		cTimer.Initialize(p1, p2, p3);
		return cTimer;
	}

	public void Free(CTimer p1)
	{
		m_actives.Remove(p1);
		ObjectPool<CTimer>.Release(p1);
	}

	public void Update()
	{
		m_activesTemp.Clear();
		m_activesTemp.AddRange(m_actives);
		foreach (CTimer item in m_activesTemp)
		{
			item.Update(Time.deltaTime);
		}
	}
}
