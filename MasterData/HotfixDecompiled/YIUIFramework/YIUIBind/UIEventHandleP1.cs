namespace YIUIBind
{
	public sealed class UIEventHandleP1<P1>
	{
		private LinkedList<UIEventHandleP1<P1>> m_UIEventList;

		private LinkedListNode<UIEventHandleP1<P1>> m_UIEventNode;

		private UIEventDelegate<P1> m_UIEventParamDelegate;

		public UIEventDelegate<P1> UIEventParamDelegate => m_UIEventParamDelegate;

		internal UIEventHandleP1<P1> Init(LinkedList<UIEventHandleP1<P1>> uiEventList, LinkedListNode<UIEventHandleP1<P1>> uiEventNode, UIEventDelegate<P1> uiEventDelegate)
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
