namespace YIUIBind
{
	public class UIEventP4<P1, P2, P3, P4> : UIEventBase, IUIEventInvoke<P1, P2, P3, P4>
	{
		private LinkedList<UIEventHandleP4<P1, P2, P3, P4>> m_UIEventDelegates;

		public override bool IsTaskEvent => false;

		public LinkedList<UIEventHandleP4<P1, P2, P3, P4>> UIEventDelegates => m_UIEventDelegates;

		public UIEventP4()
		{
		}

		public UIEventP4(string name)
			: base(name)
		{
		}

		public void Invoke(P1 p1, P2 p2, P3 p3, P4 p4)
		{
			if (m_UIEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			LinkedListNode<UIEventHandleP4<P1, P2, P3, P4>> linkedListNode = m_UIEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UIEventHandleP4<P1, P2, P3, P4>> next = linkedListNode.Next;
				UIEventHandleP4<P1, P2, P3, P4> value = linkedListNode.Value;
				try
				{
					value.UIEventParamDelegate?.Invoke(p1, p2, p3, p4);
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
			for (LinkedListNode<UIEventHandleP4<P1, P2, P3, P4>> first = m_UIEventDelegates.First; first != null; first = m_UIEventDelegates.First)
			{
				PublicUIEventP4<P1, P2, P3, P4>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UIEventHandleP4<P1, P2, P3, P4>>.Release(m_UIEventDelegates);
			m_UIEventDelegates = null;
			return true;
		}

		public UIEventHandleP4<P1, P2, P3, P4> Add(UIEventDelegate<P1, P2, P3, P4> callback)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP4<P1, P2, P3, P4>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UIEventHandleP4<P1, P2, P3, P4> uIEventHandleP = PublicUIEventP4<P1, P2, P3, P4>.HandlerPool.Get();
			LinkedListNode<UIEventHandleP4<P1, P2, P3, P4>> uiEventNode = m_UIEventDelegates.AddLast(uIEventHandleP);
			return uIEventHandleP.Init(m_UIEventDelegates, uiEventNode, callback);
		}

		public bool Remove(UIEventHandleP4<P1, P2, P3, P4> handle)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP4<P1, P2, P3, P4>>.Get();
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
