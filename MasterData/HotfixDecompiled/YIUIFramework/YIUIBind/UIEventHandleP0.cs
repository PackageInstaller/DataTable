namespace YIUIBind
{
	public sealed class UIEventHandleP0
	{
		private LinkedList<UIEventHandleP0> m_UIEventList;

		private LinkedListNode<UIEventHandleP0> m_UIEventNode;

		private UIEventDelegate m_UIEventParamDelegate;

		public UIEventDelegate UIEventParamDelegate
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1080))
				{
					return WrappersManagerImpl.GetPatch(1080).__Gen_Wrap_253(this);
				}
				return m_UIEventParamDelegate;
			}
		}

		internal UIEventHandleP0 Init(LinkedList<UIEventHandleP0> uiEventList, LinkedListNode<UIEventHandleP0> uiEventNode, UIEventDelegate uiEventDelegate)
		{
			if (WrappersManagerImpl.IsPatched(1084))
			{
				return WrappersManagerImpl.GetPatch(1084).__Gen_Wrap_254(this, uiEventList, uiEventNode, uiEventDelegate);
			}
			m_UIEventList = uiEventList;
			m_UIEventNode = uiEventNode;
			m_UIEventParamDelegate = uiEventDelegate;
			return this;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1086))
			{
				WrappersManagerImpl.GetPatch(1086).__Gen_Wrap_11(this);
			}
			else if (m_UIEventList != null && m_UIEventNode != null)
			{
				m_UIEventList.Remove(m_UIEventNode);
				m_UIEventNode = null;
				m_UIEventList = null;
			}
		}
	}
}
