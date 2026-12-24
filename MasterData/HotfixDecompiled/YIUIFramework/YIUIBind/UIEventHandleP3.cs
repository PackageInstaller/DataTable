namespace YIUIBind
{
	public sealed class UIEventHandleP3<P1, P2, P3>
	{
		private LinkedList<UIEventHandleP3<P1, P2, P3>> m_UIEventList;

		private LinkedListNode<UIEventHandleP3<P1, P2, P3>> m_UIEventNode;

		private UIEventDelegate<P1, P2, P3> m_UIEventParamDelegate;

		public UIEventDelegate<P1, P2, P3> UIEventParamDelegate => m_UIEventParamDelegate;

		internal UIEventHandleP3<P1, P2, P3> Init(LinkedList<UIEventHandleP3<P1, P2, P3>> uiEventList, LinkedListNode<UIEventHandleP3<P1, P2, P3>> uiEventNode, UIEventDelegate<P1, P2, P3> uiEventDelegate)
		{
			m_UIEventList = uiEventList;
			m_UIEventNode = uiEventNode;
			m_UIEventParamDelegate = uiEventDelegate;
			return this;
		}

		public void Dispose()
		{
			if (m_UIEventList != null && m_UIEventNode != null)
			{
				m_UIEventList.Remove(m_UIEventNode);
				m_UIEventNode = null;
				m_UIEventList = null;
			}
		}
	}
}
