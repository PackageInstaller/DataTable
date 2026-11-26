using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.ActWait;

public class ActWaitExecuteHandle : ActWaitHandleBase
{
	private List<IWaitQueue> m_ListIWaitQueue;

	private IWaitQueue m_ExeQueue;

	private EActWaitState _mEActState;

	public override void OnCreate()
	{
		base.OnCreate();
		m_ListIWaitQueue = new List<IWaitQueue>();
		_mEActState = EActWaitState.Ready;
	}

	public EActWaitState GetActWaitState(EActWaitCreateOrigin origin = EActWaitCreateOrigin.Invalid)
	{
		if (m_ExeQueue == null)
		{
			return EActWaitState.Ready;
		}
		if (origin != EActWaitCreateOrigin.Invalid)
		{
			if ((m_ExeQueue as ActWaitQueueBase).GetOriginType() == origin)
			{
				return EActWaitState.Running;
			}
			return EActWaitState.Ready;
		}
		return _mEActState;
	}

	public override void OnInit()
	{
		base.OnInit();
	}

	public void InsetQueue(IWaitQueue queue)
	{
		AddWaitQueue(queue);
		ChangeExeQueue();
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_ExeQueue != null)
		{
			m_ExeQueue.OnUpdate(deltaTime);
			if (m_ExeQueue.IsComplete())
			{
				ChangeExeQueue();
			}
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		m_ExeQueue = null;
		m_ListIWaitQueue = null;
	}

	private void AddWaitQueue(IWaitQueue queue)
	{
		if (m_ExeQueue != queue && m_ListIWaitQueue != null)
		{
			m_ListIWaitQueue.Add(queue);
		}
	}

	private void ChangeExeQueue()
	{
		if (m_ExeQueue != null && !m_ExeQueue.IsComplete())
		{
			return;
		}
		GetActWaitHandle<ActWaitQueueHandle>().RecycleQueue(m_ExeQueue);
		if (m_ListIWaitQueue.Count > 0)
		{
			m_ExeQueue = m_ListIWaitQueue.SafeGetData(0);
			m_ListIWaitQueue.RemoveAt(0);
			m_ExeQueue.OnStart();
			if (_mEActState == EActWaitState.Ready)
			{
				_mEActState = EActWaitState.Running;
				AzurWorld.actWaitMgr.Dispatch(EActWait.OnQueueModuleStart);
			}
			_mEActState = EActWaitState.Running;
		}
		else
		{
			_mEActState = EActWaitState.Ready;
			m_ExeQueue = null;
			AzurWorld.actWaitMgr.Dispatch(EActWait.OnAllQueueOver);
		}
	}
}
