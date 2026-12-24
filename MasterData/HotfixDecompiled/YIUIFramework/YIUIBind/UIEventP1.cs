namespace YIUIBind
{
	public class UIEventP1<P1> : UIEventBase, IUIEventInvoke<P1>
	{
		private LinkedList<UIEventHandleP1<P1>> m_UIEventDelegates;

		public override bool IsTaskEvent => false;

		public LinkedList<UIEventHandleP1<P1>> UIEventDelegates => m_UIEventDelegates;

		public UIEventP1()
		{
		}

		public UIEventP1(string name)
			: base(name)
		{
		}

		public void Invoke(P1 p1)
		{
			if (m_UIEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			LinkedListNode<UIEventHandleP1<P1>> linkedListNode = m_UIEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UIEventHandleP1<P1>> next = linkedListNode.Next;
				UIEventHandleP1<P1> value = linkedListNode.Value;
				try
				{
					value.UIEventParamDelegate?.Invoke(p1);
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
			for (LinkedListNode<UIEventHandleP1<P1>> first = m_UIEventDelegates.First; first != null; first = m_UIEventDelegates.First)
			{
				PublicUIEventP1<P1>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UIEventHandleP1<P1>>.Release(m_UIEventDelegates);
			m_UIEventDelegates = null;
			return true;
		}

		public UIEventHandleP1<P1> Add(UIEventDelegate<P1> callback)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP1<P1>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UIEventHandleP1<P1> uIEventHandleP = PublicUIEventP1<P1>.HandlerPool.Get();
			LinkedListNode<UIEventHandleP1<P1>> uiEventNode = m_UIEventDelegates.AddLast(uIEventHandleP);
			return uIEventHandleP.Init(m_UIEventDelegates, uiEventNode, callback);
		}

		public bool Remove(UIEventHandleP1<P1> handle)
		{
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP1<P1>>.Get();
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
