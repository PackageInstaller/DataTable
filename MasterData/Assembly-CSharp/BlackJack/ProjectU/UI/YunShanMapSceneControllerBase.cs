using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class YunShanMapSceneControllerBase : UIControllerBase
{
	public readonly List<YunShanMapEventControllerBase> m_eventControllers = new List<YunShanMapEventControllerBase>(64);

	public readonly HashSet<string> m_pauseKeySet = new HashSet<string>();

	protected bool m_isRunning = true;

	protected float m_lastResumeTime;

	protected int m_lastHandleEventId;

	public bool IsRunning => m_isRunning;

	public void PauseAll(string p1)
	{
		if (m_pauseKeySet.Contains(p1))
		{
			return;
		}
		m_pauseKeySet.Add(p1);
		Debug.Log("YunShanMapSceneControllerBase.PauseAll " + p1);
		if (!m_isRunning)
		{
			return;
		}
		m_isRunning = false;
		foreach (YunShanMapEventControllerBase eventController in m_eventControllers)
		{
			if (!(eventController == null) && eventController.IsActive)
			{
				eventController.Pause();
			}
		}
		OnPause();
	}

	public void ResumeAll(string p1, bool p2 = false)
	{
		if (m_pauseKeySet.Contains(p1))
		{
			m_pauseKeySet.Remove(p1);
		}
		Debug.Log("YunShanMapSceneControllerBase.ResumeAll " + p1);
		if (m_isRunning || m_pauseKeySet.Count > 0)
		{
			return;
		}
		m_isRunning = true;
		m_lastResumeTime = Time.realtimeSinceStartup;
		foreach (YunShanMapEventControllerBase eventController in m_eventControllers)
		{
			if (!(eventController == null) && eventController.IsActive)
			{
				eventController.Resume();
			}
		}
		OnResume();
	}

	protected abstract void OnPause();

	protected abstract void OnResume();
}
