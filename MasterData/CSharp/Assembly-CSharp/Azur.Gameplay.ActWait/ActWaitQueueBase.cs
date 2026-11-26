using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.ActWait;

public class ActWaitQueueBase : IWaitQueue
{
	private int m_QueueHot = 10;

	protected int m_Index;

	protected List<IWait> m_IWaitList = new List<IWait>();

	protected EActWaitCreateOrigin m_Origin;

	protected EActWaitQueueState m_State;

	protected IWait m_Wait;

	protected ActWaitQueEnd m_QueEnd;

	public EActWaitCreateOrigin GetOriginType()
	{
		return m_Origin;
	}

	public IReadOnlyList<IWait> GetIWaitList()
	{
		return m_IWaitList;
	}

	public virtual void OnCreate(EActWaitCreateOrigin origin = EActWaitCreateOrigin.Common)
	{
		if (m_State != EActWaitQueueState.None)
		{
			if (m_State == EActWaitQueueState.WaitRecycling)
			{
				m_QueueHot = 10;
				m_Index = 0;
				m_State = EActWaitQueueState.Create;
			}
			return;
		}
		if (m_IWaitList == null)
		{
			m_IWaitList = new List<IWait>();
		}
		m_QueueHot = 10;
		m_Index = 0;
		m_Origin = origin;
		m_State = EActWaitQueueState.Create;
	}

	public virtual void OnInit()
	{
		m_State = EActWaitQueueState.Ready;
	}

	public virtual void OnStart()
	{
		if (m_State != EActWaitQueueState.Playing && m_IWaitList != null && m_IWaitList.Count != 0)
		{
			m_State = EActWaitQueueState.Playing;
			if (m_Wait == null)
			{
				m_Wait = m_IWaitList.SafeGetData(m_Index);
			}
			AzurWorld.actWaitMgr.Dispatch(EActWait.OnQueueStart, VarList.Get() < (int)m_Origin);
		}
	}

	public virtual void OnUpdate(float deltaTime)
	{
		if (m_State == EActWaitQueueState.Playing && m_Wait != null)
		{
			m_Wait.OnUpdate(deltaTime);
			if (m_Wait.IsComplete())
			{
				m_Wait = null;
				GetNextWait();
			}
		}
	}

	public virtual void OnInsetWait(IWait wait)
	{
		m_IWaitList.Add(wait);
	}

	public virtual void OnStopQueue()
	{
		if (m_IWaitList.Count > 0)
		{
			for (int i = 0; i < m_IWaitList.Count; i++)
			{
				m_IWaitList.get_Item(i).OnPause();
				m_IWaitList.get_Item(i).Clear();
			}
			m_State = EActWaitQueueState.WaitRecycling;
		}
	}

	public virtual bool IsComplete()
	{
		if (m_IWaitList == null || m_IWaitList.Count == 0)
		{
			m_State = EActWaitQueueState.WaitRecycling;
			return true;
		}
		if (m_Index > m_IWaitList.Count - 1)
		{
			m_State = EActWaitQueueState.WaitRecycling;
			return true;
		}
		return false;
	}

	public virtual void OnComplete(bool needShow)
	{
		if (needShow)
		{
			m_QueEnd.Execute();
		}
		AzurWorld.actWaitMgr.Dispatch(EActWait.OnQueueOver, VarList.Get() < (int)m_Origin);
	}

	public virtual int GetQueueHot()
	{
		return m_QueueHot;
	}

	public virtual bool OnDelete(bool force = false)
	{
		if (force)
		{
			m_QueueHot = 0;
			return true;
		}
		m_QueueHot--;
		return m_QueueHot == 0;
	}

	public virtual void OnClear()
	{
		m_Index = 0;
		for (int i = 0; i < m_IWaitList.Count; i++)
		{
			m_IWaitList.get_Item(i).Clear();
		}
	}

	public virtual void OnDestroy()
	{
		m_Index = 0;
		for (int i = 0; i < m_IWaitList.Count; i++)
		{
			m_IWaitList.get_Item(i).Clear();
			m_IWaitList.get_Item(i).Destroy();
			AzurWorld.actWaitMgr.GetActWaitHandle<ActWaitCreateHandle>(this).DeleteIWaitObject(m_IWaitList.get_Item(i));
		}
		m_IWaitList.Clear();
	}

	public void SetEndData(ActWaitQueEnd queEnd)
	{
		m_QueEnd = queEnd;
	}

	protected void GetNextWait()
	{
		IWait wait = m_IWaitList.SafeGetData(m_Index);
		m_Index++;
		if (m_Index >= m_IWaitList.Count)
		{
			if (wait != null)
			{
				OnComplete(wait.NeedShowEnd());
			}
			else
			{
				OnComplete(needShow: false);
			}
		}
		else
		{
			m_Wait = m_IWaitList.get_Item(m_Index);
			AzurWorld.actWaitMgr.Dispatch(EActWait.OnQueueStepChange, VarList.Get() < (int)m_Origin);
		}
	}
}
