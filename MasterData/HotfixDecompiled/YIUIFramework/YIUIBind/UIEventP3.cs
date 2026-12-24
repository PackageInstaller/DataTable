namespace YIUIBind
{
	public class UIEventP3<P1, P2, P3> : UIEventBase, IUIEventInvoke<P1, P2, P3>
	{
		private LinkedList<UIEventHandleP3<P1, P2, P3>> m_UIEventDelegates;

		public override bool IsTaskEvent => false;

		public LinkedList<UIEventHandleP3<P1, P2, P3>> UIEventDelegates => m_UIEventDelegates;

		public UIEventP3()
		{
		}

		public UIEventP3(string name)
			: base(name)
		{
		}

		public void Invoke(P1 p1, P2 p2, P3 p3)
		{
			if (m_UIEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			LinkedListNode<UIEventHandleP3<P1, P2, P3>> linkedListNode = m_UIEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UIEventHandleP3<P1, P2, P3>> next = linkedListNode.Next;
				UIEventHandleP3<P1, P2, P3> value = linkedListNode.Value;
				try
				{
					value.UIEventParamDelegate?.Invoke(p1, p2, p3);
				}
				catch (Exception message)
				{
					YIUIFramework.Logger.LogError(message);
				}
				linkedListNode = next;
			}
		}

		public override bool Clear()
		{
			if (m_UIEventDelegates == null)
			{
				return false;
			}
			for (LinkedListNode<UIEventHandleP3<P1, P2, P3>> first = m_UIEventDelegates.First; first != null; first = m_UIEventDelegates.First)
			{
				PublicUIEventP3<P1, P2, P3>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UIEventHandleP3<P1, P2, P3>>.Release(m_UIEventDelegates);
			m_UIEventDelegates = null;
			return true;
		}

		public UIEventHandleP3<P1, P2, P3> Add(UIEventDelegate<P1, P2, P3> callback)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP3<P1, P2, P3>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UIEventHandleP3<P1, P2, P3> uIEventHandleP = PublicUIEventP3<P1, P2, P3>.HandlerPool.Get();
			LinkedListNode<UIEventHandleP3<P1, P2, P3>> uiEventNode = m_UIEventDelegates.AddLast(uIEventHandleP);
			return uIEventHandleP.Init(m_UIEventDelegates, uiEventNode, callback);
		}

		public bool Remove(UIEventHandleP3<P1, P2, P3> handle)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP3<P1, P2, P3>>.Get();
			}
			if (handle == null)
			{
				YIUIFramework.Logger.LogError(EventName + " UIEventParamHandle == null");
				return false;
			}
			return m_UIEventDelegates.Remove(handle);
		}
	}
}
