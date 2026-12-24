namespace YIUIBind
{
	public sealed class UIEventHandleP2<P1, P2>
	{
		private LinkedList<UIEventHandleP2<P1, P2>> m_UIEventList;

		private LinkedListNode<UIEventHandleP2<P1, P2>> m_UIEventNode;

		private UIEventDelegate<P1, P2> m_UIEventParamDelegate;

		public UIEventDelegate<P1, P2> UIEventParamDelegate => m_UIEventParamDelegate;

		internal UIEventHandleP2<P1, P2> Init(LinkedList<UIEventHandleP2<P1, P2>> uiEventList, LinkedListNode<UIEventHandleP2<P1, P2>> uiEventNode, UIEventDelegate<P1, P2> uiEventDelegate)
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
