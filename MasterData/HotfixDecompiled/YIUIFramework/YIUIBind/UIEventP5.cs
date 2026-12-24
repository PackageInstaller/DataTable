namespace YIUIBind
{
	public class UIEventP5<P1, P2, P3, P4, P5> : UIEventBase, IUIEventInvoke<P1, P2, P3, P4, P5>
	{
		private LinkedList<UIEventHandleP5<P1, P2, P3, P4, P5>> m_UIEventDelegates;

		public override bool IsTaskEvent => false;

		public LinkedList<UIEventHandleP5<P1, P2, P3, P4, P5>> UIEventDelegates => m_UIEventDelegates;

		public UIEventP5()
		{
		}

		public UIEventP5(string name)
			: base(name)
		{
		}

		public void Invoke(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			if (m_UIEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			LinkedListNode<UIEventHandleP5<P1, P2, P3, P4, P5>> linkedListNode = m_UIEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UIEventHandleP5<P1, P2, P3, P4, P5>> next = linkedListNode.Next;
				UIEventHandleP5<P1, P2, P3, P4, P5> value = linkedListNode.Value;
				try
				{
					value.UIEventParamDelegate?.Invoke(p1, p2, p3, p4, p5);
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
			for (LinkedListNode<UIEventHandleP5<P1, P2, P3, P4, P5>> first = m_UIEventDelegates.First; first != null; first = m_UIEventDelegates.First)
			{
				PublicUIEventP5<P1, P2, P3, P4, P5>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UIEventHandleP5<P1, P2, P3, P4, P5>>.Release(m_UIEventDelegates);
			m_UIEventDelegates = null;
			return true;
		}

		public UIEventHandleP5<P1, P2, P3, P4, P5> Add(UIEventDelegate<P1, P2, P3, P4, P5> callback)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP5<P1, P2, P3, P4, P5>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UIEventHandleP5<P1, P2, P3, P4, P5> uIEventHandleP = PublicUIEventP5<P1, P2, P3, P4, P5>.HandlerPool.Get();
			LinkedListNode<UIEventHandleP5<P1, P2, P3, P4, P5>> uiEventNode = m_UIEventDelegates.AddLast(uIEventHandleP);
			return uIEventHandleP.Init(m_UIEventDelegates, uiEventNode, callback);
		}

		public bool Remove(UIEventHandleP5<P1, P2, P3, P4, P5> handle)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP5<P1, P2, P3, P4, P5>>.Get();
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
