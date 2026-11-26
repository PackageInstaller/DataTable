using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.ActWait;

public class ActFractalQueueHandle : ActWaitHandleBase
{
	private long m_QueueSId;

	private ActFractalQueue m_ExecuteQueue;

	private List<ActFractalQueue> m_DelayExecute;

	private QueueMatrix<ActFractalQueue> m_FractalQueue;

	public ActFractalQueue CreateQueue()
	{
		ActFractalQueue actFractalQueue = ((m_FractalQueue.Count > 0) ? m_FractalQueue.Dequeue() : new ActFractalQueue());
		actFractalQueue.Create(m_QueueSId++);
		return actFractalQueue;
	}

	public bool RemoveQueue(long queueSId, bool forceStop = false)
	{
		if (m_ExecuteQueue != null && m_ExecuteQueue.sId == queueSId)
		{
			if (forceStop)
			{
				ForceStopQueue();
				return true;
			}
			return false;
		}
		for (int i = 0; i < m_DelayExecute.Count; i++)
		{
			if (m_DelayExecute.get_Item(i).sId == queueSId)
			{
				FreeQueue(m_DelayExecute.get_Item(i));
				m_DelayExecute.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public override void OnCreate()
	{
		base.OnCreate();
		m_DelayExecute = new List<ActFractalQueue>(64);
		m_FractalQueue = new QueueMatrix<ActFractalQueue>(64);
	}

	public override void OnInit()
	{
		base.OnInit();
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_ExecuteQueue == null)
		{
			CheckNextQueue();
			return;
		}
		m_ExecuteQueue.Update(deltaTime);
		if (m_ExecuteQueue.IsComplete())
		{
			FreeQueue(m_ExecuteQueue);
			m_ExecuteQueue = null;
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		FreeQueue(m_ExecuteQueue);
		for (int i = 0; i < m_DelayExecute.Count; i++)
		{
			m_DelayExecute.get_Item(i).Destroy();
			m_FractalQueue.Enqueue(m_DelayExecute.get_Item(i));
		}
	}

	public void ForceStopQueue()
	{
		if (m_ExecuteQueue != null)
		{
			m_ExecuteQueue.StopQueue();
			FreeQueue(m_ExecuteQueue);
			m_ExecuteQueue = null;
		}
		if (m_DelayExecute.Count > 0)
		{
			m_ExecuteQueue = m_DelayExecute.SafeGetDataSlient(0);
			m_DelayExecute.RemoveAt(0);
		}
	}

	public void ExecuteQueue(ActFractalQueue queue, bool forceStop = false)
	{
		if (queue != null)
		{
			if (forceStop && m_ExecuteQueue != null)
			{
				m_ExecuteQueue.StopQueue();
				FreeQueue(m_ExecuteQueue);
				m_ExecuteQueue = null;
			}
			if (m_ExecuteQueue == null)
			{
				m_ExecuteQueue = queue;
				m_ExecuteQueue.Start();
			}
			else
			{
				m_DelayExecute.Add(queue);
			}
		}
	}

	private void CheckNextQueue()
	{
		if (m_DelayExecute != null && m_DelayExecute.Count != 0 && m_DelayExecute.Count > 0)
		{
			m_ExecuteQueue = m_DelayExecute.SafeGetDataSlient(0);
			m_DelayExecute.RemoveAt(0);
		}
	}

	private void FreeQueue(ActFractalQueue queue)
	{
		if (queue != null)
		{
			if (m_FractalQueue == null)
			{
				m_FractalQueue = new QueueMatrix<ActFractalQueue>(64);
			}
			queue.Destroy();
			m_FractalQueue.Enqueue(queue);
		}
	}
}
