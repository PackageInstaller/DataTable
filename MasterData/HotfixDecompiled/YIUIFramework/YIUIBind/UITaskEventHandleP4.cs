namespace YIUIBind
{
	public sealed class UITaskEventHandleP4<P1, P2, P3, P4>
	{
		private LinkedList<UITaskEventHandleP4<P1, P2, P3, P4>> m_UITaskEventList;

		private LinkedListNode<UITaskEventHandleP4<P1, P2, P3, P4>> m_UITaskEventNode;

		private UITaskEventDelegate<P1, P2, P3, P4> m_UITaskEventParamDelegate;

		public UITaskEventDelegate<P1, P2, P3, P4> UITaskEventParamDelegate => m_UITaskEventParamDelegate;

		internal UITaskEventHandleP4<P1, P2, P3, P4> Init(LinkedList<UITaskEventHandleP4<P1, P2, P3, P4>> uiTaskEventList, LinkedListNode<UITaskEventHandleP4<P1, P2, P3, P4>> uiTaskEventNode, UITaskEventDelegate<P1, P2, P3, P4> uiTaskEventDelegate)
		{
			m_UITaskEventList = uiTaskEventList;
			m_UITaskEventNode = uiTaskEventNode;
			m_UITaskEventParamDelegate = uiTaskEventDelegate;
			return this;
		}

		public void Dispose()
		{
			if (m_UITaskEventList != null && m_UITaskEventNode != null)
			{
				m_UITaskEventList.Remove(m_UITaskEventNode);
				m_UITaskEventNode = null;
				m_UITaskEventList = null;
			}
		}
	}
}
