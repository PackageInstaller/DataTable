namespace YIUIBind
{
	public class UIEventP2<P1, P2> : UIEventBase, IUIEventInvoke<P1, P2>
	{
		private LinkedList<UIEventHandleP2<P1, P2>> m_UIEventDelegates;

		public override bool IsTaskEvent => false;

		public LinkedList<UIEventHandleP2<P1, P2>> UIEventDelegates => m_UIEventDelegates;

		public UIEventP2()
		{
		}

		public UIEventP2(string name)
			: base(name)
		{
		}

		public void Invoke(P1 p1, P2 p2)
		{
			if (m_UIEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			LinkedListNode<UIEventHandleP2<P1, P2>> linkedListNode = m_UIEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UIEventHandleP2<P1, P2>> next = linkedListNode.Next;
				UIEventHandleP2<P1, P2> value = linkedListNode.Value;
				try
				{
					value.UIEventParamDelegate?.Invoke(p1, p2);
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
			for (LinkedListNode<UIEventHandleP2<P1, P2>> first = m_UIEventDelegates.First; first != null; first = m_UIEventDelegates.First)
			{
				PublicUIEventP2<P1, P2>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UIEventHandleP2<P1, P2>>.Release(m_UIEventDelegates);
			m_UIEventDelegates = null;
			return true;
		}

		public UIEventHandleP2<P1, P2> Add(UIEventDelegate<P1, P2> callback)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP2<P1, P2>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UIEventHandleP2<P1, P2> uIEventHandleP = PublicUIEventP2<P1, P2>.HandlerPool.Get();
			LinkedListNode<UIEventHandleP2<P1, P2>> uiEventNode = m_UIEventDelegates.AddLast(uIEventHandleP);
			return uIEventHandleP.Init(m_UIEventDelegates, uiEventNode, callback);
		}

		public bool Remove(UIEventHandleP2<P1, P2> handle)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP2<P1, P2>>.Get();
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
