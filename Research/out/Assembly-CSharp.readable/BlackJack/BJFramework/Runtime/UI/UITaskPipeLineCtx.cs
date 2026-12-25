using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class UITaskPipeLineCtx
{
	public bool m_isInitPipeLine = true;

	public bool m_isTaskResume;

	public bool m_isRuning;

	public bool m_layerLoadedInPipe;

	public bool m_blockGlobalUIInput = true;

	public Action m_redirectPipLineOnAllResReady;

	public string m_taskNotifyDesc;

	protected ulong m_updateMask;

	public Action<bool> m_onPipelineEnd;

	public virtual void Clear()
	{
		m_isInitPipeLine = false;
		m_layerLoadedInPipe = false;
		m_isTaskResume = false;
		m_redirectPipLineOnAllResReady = null;
		m_updateMask = 0uL;
		m_isRuning = false;
		m_taskNotifyDesc = "";
		m_onPipelineEnd = null;
	}

	public void SetUpdateMask(ulong p1)
	{
		m_updateMask = p1;
	}

	public void SetUpdateMask(params int[] p1)
	{
		m_updateMask = 0uL;
		foreach (int num in p1)
		{
			if (num < 64)
			{
				m_updateMask |= (ulong)(1L << num);
			}
		}
	}

	public void AddUpdateMask(int p1)
	{
		if (p1 < 64)
		{
			m_updateMask |= (ulong)(1L << p1);
		}
	}

	public void ClearUpdateMask(int p1)
	{
		if (p1 < 64)
		{
			m_updateMask &= (ulong)(~(1 << p1));
		}
	}

	public bool IsNeedUpdate(int p1)
	{
		if (p1 < 64)
		{
			return (m_updateMask & (ulong)(1L << p1)) != 0;
		}
		return false;
	}

	public bool IsUpdateMaskClear()
	{
		return m_updateMask == 0;
	}
}
