namespace YIUIBind
{
	public sealed class UITaskEventHandleP0
	{
		private LinkedList<UITaskEventHandleP0> m_UITaskEventList;

		private LinkedListNode<UITaskEventHandleP0> m_UITaskEventNode;

		private UITaskEventDelegate m_UITaskEventParamDelegate;

		public UITaskEventDelegate UITaskEventParamDelegate
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1122))
				{
					return WrappersManagerImpl.GetPatch(1122).__Gen_Wrap_264(this);
				}
				return m_UITaskEventParamDelegate;
			}
		}

		internal UITaskEventHandleP0 Init(LinkedList<UITaskEventHandleP0> uiTaskList, LinkedListNode<UITaskEventHandleP0> uiTaskNode, UITaskEventDelegate uiTaskDelegate)
		{
			if (WrappersManagerImpl.IsPatched(1127))
			{
				return WrappersManagerImpl.GetPatch(1127).__Gen_Wrap_266(this, uiTaskList, uiTaskNode, uiTaskDelegate);
			}
			m_UITaskEventList = uiTaskList;
			m_UITaskEventNode = uiTaskNode;
			m_UITaskEventParamDelegate = uiTaskDelegate;
			return this;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1129))
			{
				WrappersManagerImpl.GetPatch(1129).__Gen_Wrap_11(this);
			}
			else if (m_UITaskEventList != null && m_UITaskEventNode != null)
			{
				m_UITaskEventList.Remove(m_UITaskEventNode);
				m_UITaskEventNode = null;
				m_UITaskEventList = null;
			}
		}
	}
}
