namespace YIUIBind
{
	public class UITaskEventP3<P1, P2, P3> : UIEventBase, IUITaskEventInvoke<P1, P2, P3>
	{
		private LinkedList<UITaskEventHandleP3<P1, P2, P3>> m_UITaskEventDelegates;

		public LinkedList<UITaskEventHandleP3<P1, P2, P3>> UITaskEventDelegates => m_UITaskEventDelegates;

		public override bool IsTaskEvent => true;

		public UITaskEventP3()
		{
		}

		public UITaskEventP3(string name)
			: base(name)
		{
		}

		public async ETTask Invoke(P1 p1, P2 p2, P3 p3)
		{
			if (m_UITaskEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			List<ETTask> list = UITaskEventListPool.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP3<P1, P2, P3>> linkedListNode = m_UITaskEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UITaskEventHandleP3<P1, P2, P3>> next = linkedListNode.Next;
				UITaskEventHandleP3<P1, P2, P3> value = linkedListNode.Value;
				if (value.UITaskEventParamDelegate != null)
				{
					list.Add(value.UITaskEventParamDelegate(p1, p2, p3));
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
			for (LinkedListNode<UITaskEventHandleP3<P1, P2, P3>> first = m_UITaskEventDelegates.First; first != null; first = m_UITaskEventDelegates.First)
			{
				PublicUITaskEventP3<P1, P2, P3>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UITaskEventHandleP3<P1, P2, P3>>.Release(m_UITaskEventDelegates);
			m_UITaskEventDelegates = null;
			return true;
		}

		public UITaskEventHandleP3<P1, P2, P3> Add(UITaskEventDelegate<P1, P2, P3> callback)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP3<P1, P2, P3>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UITaskEventHandleP3<P1, P2, P3> uITaskEventHandleP = PublicUITaskEventP3<P1, P2, P3>.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP3<P1, P2, P3>> uiTaskEventNode = m_UITaskEventDelegates.AddLast(uITaskEventHandleP);
			return uITaskEventHandleP.Init(m_UITaskEventDelegates, uiTaskEventNode, callback);
		}

		public bool Remove(UITaskEventHandleP3<P1, P2, P3> handle)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP3<P1, P2, P3>>.Get();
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
