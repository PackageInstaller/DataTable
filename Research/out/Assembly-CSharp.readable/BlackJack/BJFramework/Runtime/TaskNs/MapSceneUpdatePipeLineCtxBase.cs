using System;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public class MapSceneUpdatePipeLineCtxBase
{
	protected bool m_runing;

	public bool m_lockResCache;

	public int m_loadingStaticResCorutineCount;

	public int m_loadingDynamicResCorutineCount;

	public Action m_updateViewAction;

	public virtual bool Start()
	{
		if (m_runing)
		{
			return false;
		}
		m_runing = true;
		return true;
	}

	public virtual void Clear()
	{
		m_runing = false;
		m_loadingStaticResCorutineCount = 0;
		m_loadingDynamicResCorutineCount = 0;
		m_updateViewAction = null;
	}

	public bool IsRunning()
	{
		return m_runing;
	}
}
