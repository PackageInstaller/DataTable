using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.ActWait;

public sealed class ActFractalQueue : IFractalQueue
{
	private Action<bool> m_Callback;

	private Queue<IWait> m_Queue = new Queue<IWait>();

	private IWait m_Fractal;

	public long sId { get; private set; }

	public void Create(long sid)
	{
		sId = sid;
	}

	public void Init()
	{
	}

	public void Start()
	{
		if (m_Queue.Count <= 0)
		{
			FractalComplete();
		}
		else
		{
			m_Fractal = m_Queue.Dequeue();
		}
	}

	public void Update(float deltaTime)
	{
		if (m_Fractal != null)
		{
			m_Fractal.OnUpdate(deltaTime);
			CheckFractalIsComplete();
		}
	}

	public void InsetWait(IWait wait)
	{
		if (wait != null)
		{
			m_Queue.Enqueue(wait);
		}
	}

	public void StopQueue()
	{
		m_Callback?.Invoke(obj: false);
		FreeIWait();
	}

	public void OnComplete(Action<bool> callback)
	{
		m_Callback = callback;
	}

	public bool IsComplete()
	{
		if (m_Fractal != null && !m_Fractal.IsComplete())
		{
			return false;
		}
		return m_Queue.Count <= 0;
	}

	public void Destroy()
	{
		m_Callback = null;
		FreeIWait();
	}

	private void CheckFractalIsComplete()
	{
		if (m_Fractal.IsComplete())
		{
			AzurWorld.actWaitMgr.GetActWaitHandle<ActWaitCreateHandle>(this).DeleteIWaitObject(m_Fractal);
			m_Fractal = null;
			if (m_Queue.Count > 0)
			{
				m_Fractal = m_Queue.Dequeue();
				m_Fractal.Start();
			}
			else
			{
				FractalComplete();
			}
		}
	}

	private void FreeIWait()
	{
		ActWaitCreateHandle actWaitHandle = AzurWorld.actWaitMgr.GetActWaitHandle<ActWaitCreateHandle>(this);
		if (m_Fractal != null)
		{
			actWaitHandle.DeleteIWaitObject(m_Fractal);
			m_Fractal = null;
		}
		while (m_Queue.Count > 0)
		{
			actWaitHandle.DeleteIWaitObject(m_Queue.Dequeue());
		}
	}

	private void FractalComplete()
	{
		m_Callback?.Invoke(obj: false);
	}
}
