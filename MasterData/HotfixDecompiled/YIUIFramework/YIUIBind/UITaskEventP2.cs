namespace YIUIBind
{
	public class UITaskEventP2<P1, P2> : UIEventBase, IUITaskEventInvoke<P1, P2>
	{
		private LinkedList<UITaskEventHandleP2<P1, P2>> m_UITaskEventDelegates;

		public LinkedList<UITaskEventHandleP2<P1, P2>> UITaskEventDelegates => m_UITaskEventDelegates;

		public override bool IsTaskEvent => true;

		public UITaskEventP2()
		{
		}

		public UITaskEventP2(string name)
			: base(name)
		{
		}

		public async ETTask Invoke(P1 p1, P2 p2)
		{
			if (m_UITaskEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			List<ETTask> list = UITaskEventListPool.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP2<P1, P2>> linkedListNode = m_UITaskEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UITaskEventHandleP2<P1, P2>> next = linkedListNode.Next;
				UITaskEventHandleP2<P1, P2> value = linkedListNode.Value;
				if (value.UITaskEventParamDelegate != null)
				{
					list.Add(value.UITaskEventParamDelegate(p1, p2));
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
			for (LinkedListNode<UITaskEventHandleP2<P1, P2>> first = m_UITaskEventDelegates.First; first != null; first = m_UITaskEventDelegates.First)
			{
				PublicUITaskEventP2<P1, P2>.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UITaskEventHandleP2<P1, P2>>.Release(m_UITaskEventDelegates);
			m_UITaskEventDelegates = null;
			return true;
		}

		public UITaskEventHandleP2<P1, P2> Add(UITaskEventDelegate<P1, P2> callback)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP2<P1, P2>>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UITaskEventHandleP2<P1, P2> uITaskEventHandleP = PublicUITaskEventP2<P1, P2>.HandlerPool.Get();
			LinkedListNode<UITaskEventHandleP2<P1, P2>> uiTaskEventNode = m_UITaskEventDelegates.AddLast(uITaskEventHandleP);
			return uITaskEventHandleP.Init(m_UITaskEventDelegates, uiTaskEventNode, callback);
		}

		public bool Remove(UITaskEventHandleP2<P1, P2> handle)
		{
			if (m_UITaskEventDelegates == null)
			{
				m_UITaskEventDelegates = LinkedListPool<UITaskEventHandleP2<P1, P2>>.Get();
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
