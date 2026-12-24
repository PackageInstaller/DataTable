namespace YIUIBind
{
	[ExecuteInEditMode]
	public abstract class UIEventBind : MonoBehaviour
	{
		[SerializeField]
		private UIBindEventTable m_EventTable;

		[SerializeField]
		protected string m_EventName;

		[NonSerialized]
		internal UIEventBase m_UIEvent;

		[NonSerialized]
		private string m_BoundEventName;

		[SerializeField]
		private bool m_GuideCallbackEnabled;

		[SerializeField]
		private string m_GuideCompleteEventKey;

		[SerializeField]
		private bool m_GuideCallbackPreInvoke;

		private bool m_Binded;

		public UIBindEventTable EventTable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1066))
				{
					return WrappersManagerImpl.GetPatch(1066).__Gen_Wrap_250(this);
				}
				return m_EventTable;
			}
		}

		protected bool GuideCallbackPreInvoke
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1067))
				{
					return WrappersManagerImpl.GetPatch(1067).__Gen_Wrap_21(this);
				}
				return m_GuideCallbackPreInvoke;
			}
		}

		protected abstract bool IsTaskEvent { get; }

		public static event Action<string> OnGuideCallbackFired;

		protected void FireGuideCallback()
		{
			if (WrappersManagerImpl.IsPatched(1068))
			{
				WrappersManagerImpl.GetPatch(1068).__Gen_Wrap_11(this);
			}
			else if (m_GuideCallbackEnabled && !string.IsNullOrEmpty(m_GuideCompleteEventKey))
			{
				OnGuideCallbackFired?.Invoke(m_GuideCompleteEventKey);
			}
		}

		private UIEventBase GetEvent(string eventName)
		{
			if (WrappersManagerImpl.IsPatched(1069))
			{
				return WrappersManagerImpl.GetPatch(1069).__Gen_Wrap_251(this, eventName);
			}
			if (string.IsNullOrEmpty(eventName))
			{
				return null;
			}
			if (m_EventTable == null)
			{
				return null;
			}
			return m_EventTable.FindEvent(eventName);
		}

		protected abstract List<EUIEventParamType> GetFilterParamType();

		internal void Initialize(bool refresh = false)
		{
			if (WrappersManagerImpl.IsPatched(1071))
			{
				WrappersManagerImpl.GetPatch(1071).__Gen_Wrap_22(this, refresh);
			}
			else if (refresh || !m_Binded)
			{
				m_Binded = true;
				OnRefreshEvent();
			}
		}

		private void RefreshEventName()
		{
			if (WrappersManagerImpl.IsPatched(1074))
			{
				WrappersManagerImpl.GetPatch(1074).__Gen_Wrap_11(this);
			}
			else if (m_UIEvent != null && m_EventName == m_BoundEventName)
			{
				m_EventName = m_UIEvent.EventName;
			}
		}

		protected virtual void RefreshBind()
		{
			if (WrappersManagerImpl.IsPatched(1076))
			{
				WrappersManagerImpl.GetPatch(1076).__Gen_Wrap_11(this);
			}
		}

		private void OnRefreshEvent()
		{
			if (WrappersManagerImpl.IsPatched(1072))
			{
				WrappersManagerImpl.GetPatch(1072).__Gen_Wrap_11(this);
				return;
			}
			RefreshEventTable();
			RefreshEventName();
			m_UIEvent = GetEvent(m_EventName);
			if (m_UIEvent != null)
			{
				m_EventName = m_UIEvent.EventName;
			}
			m_BoundEventName = m_EventName;
			RefreshBind();
		}

		private void RefreshEventTable()
		{
			if (WrappersManagerImpl.IsPatched(1073))
			{
				WrappersManagerImpl.GetPatch(1073).__Gen_Wrap_11(this);
			}
			else if (m_EventTable == null)
			{
				m_EventTable = this.GetComponentInParentHard<UIBindEventTable>();
			}
		}
	}
}
