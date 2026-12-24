namespace YIUIBind
{
	public class UIEventP0 : UIEventBase, IUIEventInvoke
	{
		private LinkedList<UIEventHandleP0> m_UIEventDelegates;

		public override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1077))
				{
					return WrappersManagerImpl.GetPatch(1077).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		public LinkedList<UIEventHandleP0> UIEventDelegates
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1078))
				{
					return WrappersManagerImpl.GetPatch(1078).__Gen_Wrap_252(this);
				}
				return m_UIEventDelegates;
			}
		}

		public UIEventP0()
		{
		}

		public UIEventP0(string name)
			: base(name)
		{
		}

		public void Invoke()
		{
			if (WrappersManagerImpl.IsPatched(1079))
			{
				WrappersManagerImpl.GetPatch(1079).__Gen_Wrap_11(this);
				return;
			}
			if (m_UIEventDelegates == null)
			{
				YIUIFramework.Logger.LogWarning(EventName + " 未绑定任何事件");
				return;
			}
			LinkedListNode<UIEventHandleP0> linkedListNode = m_UIEventDelegates.First;
			while (linkedListNode != null)
			{
				LinkedListNode<UIEventHandleP0> next = linkedListNode.Next;
				UIEventHandleP0 value = linkedListNode.Value;
				try
				{
					value.UIEventParamDelegate?.Invoke();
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
			if (WrappersManagerImpl.IsPatched(1082))
			{
				return WrappersManagerImpl.GetPatch(1082).__Gen_Wrap_21(this);
			}
			if (m_UIEventDelegates == null)
			{
				return false;
			}
			for (LinkedListNode<UIEventHandleP0> first = m_UIEventDelegates.First; first != null; first = m_UIEventDelegates.First)
			{
				PublicUIEventP0.HandlerPool.Release(first.Value);
			}
			LinkedListPool<UIEventHandleP0>.Release(m_UIEventDelegates);
			m_UIEventDelegates = null;
			return true;
		}

		public UIEventHandleP0 Add(UIEventDelegate callback)
		{
			if (WrappersManagerImpl.IsPatched(1083))
			{
				return WrappersManagerImpl.GetPatch(1083).__Gen_Wrap_255(this, callback);
			}
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP0>.Get();
			}
			if (callback == null)
			{
				YIUIFramework.Logger.LogError(EventName + " 添加了一个空回调");
			}
			UIEventHandleP0 uIEventHandleP = PublicUIEventP0.HandlerPool.Get();
			LinkedListNode<UIEventHandleP0> uiEventNode = m_UIEventDelegates.AddLast(uIEventHandleP);
			return uIEventHandleP.Init(m_UIEventDelegates, uiEventNode, callback);
		}

		public bool Remove(UIEventHandleP0 handle)
		{
			if (WrappersManagerImpl.IsPatched(1085))
			{
				return WrappersManagerImpl.GetPatch(1085).__Gen_Wrap_226(this, handle);
			}
			if (m_UIEventDelegates == null)
			{
				m_UIEventDelegates = LinkedListPool<UIEventHandleP0>.Get();
			}
			if (handle == null)
			{
				YIUIFramework.Logger.LogError(EventName + " UIEventParamHandle == null");
				return false;
			}
			return m_UIEventDelegates.Remove(handle);
		}

		public bool <>iFixBaseProxy_get_IsTaskEvent()
		{
			return base.IsTaskEvent;
		}

		public bool <>iFixBaseProxy_Clear()
		{
			return base.Clear();
		}
	}
}
