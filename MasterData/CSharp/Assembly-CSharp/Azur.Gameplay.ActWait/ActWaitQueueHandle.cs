using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.ActWait;

public class ActWaitQueueHandle : ActWaitHandleBase
{
	private struct QueueBox
	{
		public EActWaitCreateOrigin origin;

		public IWaitQueue queue;
	}

	private List<QueueBox> m_CreateList;

	private List<QueueBox> m_PurgeList;

	private List<QueueBox> m_DeleteList;

	private QueueMatrix<IWaitQueue> m_SaveQueueMatrix = new QueueMatrix<IWaitQueue>(64);

	private const int DELETE_LENGTH = 10;

	private int m_DeleteCount;

	private int m_PurgeCount;

	public IWaitQueue CreateQueue(EActWaitCreateOrigin origin)
	{
		for (int i = 0; i < m_CreateList.Count; i++)
		{
			if (m_CreateList.get_Item(i).origin == origin)
			{
				return m_CreateList.get_Item(i).queue;
			}
		}
		for (int j = 0; j < m_PurgeList.Count; j++)
		{
			if (m_PurgeList.get_Item(j).origin == origin)
			{
				QueueBox item = m_PurgeList.get_Item(j);
				m_CreateList.Add(item);
				m_PurgeList.RemoveAt(j);
				item.queue.OnCreate(origin);
				return item.queue;
			}
		}
		ActWaitQueueBase actWaitQueueBase = ((m_SaveQueueMatrix.Count > 0) ? (m_SaveQueueMatrix.Dequeue() as ActWaitQueueBase) : new ActWaitQueueBase());
		actWaitQueueBase.OnCreate(origin);
		return actWaitQueueBase;
	}

	public override void OnCreate()
	{
		base.OnCreate();
		m_CreateList = new List<QueueBox>(64);
		m_PurgeList = new List<QueueBox>(64);
		m_DeleteList = new List<QueueBox>(64);
		m_SaveQueueMatrix = new QueueMatrix<IWaitQueue>(64);
	}

	public override void OnInit()
	{
		base.OnInit();
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		CheckPurgeList();
		FreeDestroyList();
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		m_CreateList = null;
		m_PurgeList = null;
		m_DeleteList = null;
	}

	public void RecycleQueue(IWaitQueue queue)
	{
		if (queue == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_CreateList.Count; i++)
		{
			QueueBox item = m_CreateList.get_Item(i);
			if (item.queue == queue)
			{
				flag = true;
				queue.OnClear();
				m_PurgeList.Add(item);
				m_CreateList.RemoveAt(i);
				break;
			}
		}
		if (!flag)
		{
			ActWaitQueueBase obj = queue as ActWaitQueueBase;
			EActWaitCreateOrigin originType = obj.GetOriginType();
			obj.OnClear();
			m_PurgeList.Add(new QueueBox
			{
				origin = originType,
				queue = queue
			});
		}
	}

	private void CheckPurgeList()
	{
		if (m_PurgeList.Count <= 0)
		{
			return;
		}
		if (m_PurgeCount > 10)
		{
			m_PurgeCount = 0;
			for (int i = 0; i < m_PurgeList.Count; i++)
			{
				QueueBox item = m_PurgeList.get_Item(i);
				IWaitQueue queue = item.queue;
				queue.OnDelete();
				if (queue.GetQueueHot() <= 0)
				{
					m_PurgeList.RemoveAt(i);
					m_DeleteList.Add(item);
					i--;
				}
			}
		}
		else
		{
			m_PurgeCount++;
		}
	}

	private void FreeDestroyList()
	{
		if (m_DeleteList.Count > 0)
		{
			if (m_DeleteCount > 10)
			{
				m_DeleteCount = 0;
				QueueBox queueBox = m_DeleteList.SafeGetData(0);
				m_DeleteList.RemoveAt(0);
				queueBox.queue.OnDestroy();
				m_SaveQueueMatrix.Enqueue(queueBox.queue);
			}
			else
			{
				m_DeleteCount++;
			}
		}
	}
}
