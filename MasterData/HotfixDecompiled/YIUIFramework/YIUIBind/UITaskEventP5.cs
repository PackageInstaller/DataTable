namespace YIUIBind
{
	public class UITaskEventP5<P1, P2, P3, P4, P5> : UIEventBase, IUITaskEventInvoke<P1, P2, P3, P4, P5>
	{
		private LinkedList<UITaskEventHandleP5<P1, P2, P3, P4, P5>> m_UITaskEventDelegates;

		public LinkedList<UITaskEventHandleP5<P1, P2, P3, P4, P5>> UITaskEventDelegates => m_UITaskEventDelegates;

		public override bool IsTaskEvent => true;

		public UITaskEventP5()
		{
		}

		public UITaskEventP5(string name)
			: base(name)
		{
		}

		public async ETTask Invoke(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
		{
			if (m_UITaskEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			List<ETTask> list = UITaskEventListPool.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP5<P1, P2, P3, P4, P5>> linkedListNode = m_UITaskEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UITaskEventHandleP5<P1, P2, P3, P4, P5>> next = linkedListNode.Next;
				UITaskEventHandleP5<P1, P2, P3, P4, P5> value = linkedListNode.Value;
				if (value.UITaskEventParamDelegate != null)
				{
					list.Add(value.UITaskEventParamDelegate(p1, p2, p3, p4, p5));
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
			for (LinkedListNode<UITaskEventHandleP5<P1, P2, P3, P4, P5>> first = m_UITaskEventDelegates.First; first != null; first = m_UITaskEventDelegates.First)
			{
				PublicUITaskEventP5<P1, P2, P3, P4, P5>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UITaskEventHandleP5<P1, P2, P3, P4, P5>>.Release(m_UITaskEventDelegates);
			m_UITaskEventDelegates = null;
			return true;
		}

		public UITaskEventHandleP5<P1, P2, P3, P4, P5> Add(UITaskEventDelegate<P1, P2, P3, P4, P5> callback)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP5<P1, P2, P3, P4, P5>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UITaskEventHandleP5<P1, P2, P3, P4, P5> uITaskEventHandleP = PublicUITaskEventP5<P1, P2, P3, P4, P5>.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP5<P1, P2, P3, P4, P5>> uiTaskEventNode = m_UITaskEventDelegates.AddLast(uITaskEventHandleP);
			return uITaskEventHandleP.Init(m_UITaskEventDelegates, uiTaskEventNode, callback);
		}

		public bool Remove(UITaskEventHandleP5<P1, P2, P3, P4, P5> handle)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP5<P1, P2, P3, P4, P5>>.Get();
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
