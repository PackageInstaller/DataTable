namespace YIUIBind
{
	public class UITaskEventP4<P1, P2, P3, P4> : UIEventBase, IUITaskEventInvoke<P1, P2, P3, P4>
	{
		private LinkedList<UITaskEventHandleP4<P1, P2, P3, P4>> m_UITaskEventDelegates;

		public LinkedList<UITaskEventHandleP4<P1, P2, P3, P4>> UITaskEventDelegates => m_UITaskEventDelegates;

		public override bool IsTaskEvent => true;

		public UITaskEventP4()
		{
		}

		public UITaskEventP4(string name)
			: base(name)
		{
		}

		public async ETTask Invoke(P1 p1, P2 p2, P3 p3, P4 p4)
		{
			if (m_UITaskEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			List<ETTask> list = UITaskEventListPool.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP4<P1, P2, P3, P4>> linkedListNode = m_UITaskEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UITaskEventHandleP4<P1, P2, P3, P4>> next = linkedListNode.Next;
				UITaskEventHandleP4<P1, P2, P3, P4> value = linkedListNode.Value;
				if (value.UITaskEventParamDelegate != null)
				{
					list.Add(value.UITaskEventParamDelegate(p1, p2, p3, p4));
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
			for (LinkedListNode<UITaskEventHandleP4<P1, P2, P3, P4>> first = m_UITaskEventDelegates.First; first != null; first = m_UITaskEventDelegates.First)
			{
				PublicUITaskEventP4<P1, P2, P3, P4>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UITaskEventHandleP4<P1, P2, P3, P4>>.Release(m_UITaskEventDelegates);
			m_UITaskEventDelegates = null;
			return true;
		}

		public UITaskEventHandleP4<P1, P2, P3, P4> Add(UITaskEventDelegate<P1, P2, P3, P4> callback)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP4<P1, P2, P3, P4>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UITaskEventHandleP4<P1, P2, P3, P4> uITaskEventHandleP = PublicUITaskEventP4<P1, P2, P3, P4>.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP4<P1, P2, P3, P4>> uiTaskEventNode = m_UITaskEventDelegates.AddLast(uITaskEventHandleP);
			return uITaskEventHandleP.Init(m_UITaskEventDelegates, uiTaskEventNode, callback);
		}

		public bool Remove(UITaskEventHandleP4<P1, P2, P3, P4> handle)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP4<P1, P2, P3, P4>>.Get();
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
