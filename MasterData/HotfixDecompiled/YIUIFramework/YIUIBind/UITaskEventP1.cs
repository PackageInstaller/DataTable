namespace YIUIBind
{
	public class UITaskEventP1<P1> : UIEventBase, IUITaskEventInvoke<P1>
	{
		private LinkedList<UITaskEventHandleP1<P1>> m_UITaskEventDelegates;

		public LinkedList<UITaskEventHandleP1<P1>> UITaskEventDelegates => m_UITaskEventDelegates;

		public override bool IsTaskEvent => true;

		public UITaskEventP1()
		{
		}

		public UITaskEventP1(string name)
			: base(name)
		{
		}

		public async ETTask Invoke(P1 p1)
		{
			if (m_UITaskEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			List<ETTask> list = UITaskEventListPool.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP1<P1>> linkedListNode = m_UITaskEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UITaskEventHandleP1<P1>> next = linkedListNode.Next;
				UITaskEventHandleP1<P1> value = linkedListNode.Value;
				if (value.UITaskEventParamDelegate != null)
				{
					list.Add(value.UITaskEventParamDelegate(p1));
				}
				linkedListNode = next;
			}
			try
			{
				await ETTaskHelper.WaitAll(list);
			}
			catch (Exception message)
			{
				YIUIFramework.Logger.LogError(message);
			}
			finally
			{
				UITaskEventListPool.HandlerPool.Release(list);
			}
		}

		public override bool Clear()
		{
			if (m_UITaskEventDelegates == null)
			{
				return false;
			}
			for (LinkedListNode<UITaskEventHandleP1<P1>> first = m_UITaskEventDelegates.First; first != null; first = m_UITaskEventDelegates.First)
			{
				PublicUITaskEventP1<P1>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UITaskEventHandleP1<P1>>.Release(m_UITaskEventDelegates);
			m_UITaskEventDelegates = null;
			return true;
		}

		public UITaskEventHandleP1<P1> Add(UITaskEventDelegate<P1> callback)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP1<P1>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UITaskEventHandleP1<P1> uITaskEventHandleP = PublicUITaskEventP1<P1>.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP1<P1>> uiTaskEventNode = m_UITaskEventDelegates.AddLast(uITaskEventHandleP);
			return uITaskEventHandleP.Init(m_UITaskEventDelegates, uiTaskEventNode, callback);
		}

		public bool Remove(UITaskEventHandleP1<P1> handle)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP1<P1>>.Get();
			}
			if (handle == null)
			{
				YIUIFramework.Logger.LogError(EventName + " UITaskEventParamHandle == null");
				return false;
			}
			return m_UITaskEventDelegates.Remove(handle);
		}
	}
}
