namespace YIUIFramework
{
	[AddComponentMenu("YIUIBind/Event/按下 【Press】 UIEventBindPointerDownPointerEventData")]
	public class UIEventBindPointerDownPointerEventData : UIEventBind, IPointerDownHandler, IEventSystemHandler
	{
		[SerializeField]
		private Selectable m_Selectable;

		[NonSerialized]
		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Object };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2576))
				{
					return WrappersManagerImpl.GetPatch(2576).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(2577))
			{
				return WrappersManagerImpl.GetPatch(2577).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2578))
			{
				WrappersManagerImpl.GetPatch(2578).__Gen_Wrap_11(this);
			}
			else if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		protected virtual void OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2579))
			{
				WrappersManagerImpl.GetPatch(2579).__Gen_Wrap_12(this, eventData);
			}
			else if (!(m_Selectable != null) || m_Selectable.interactable)
			{
				UIEventBase uIEvent = m_UIEvent;
				if (uIEvent != null)
				{
					uIEvent.Invoke((object)eventData);
				}
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2580))
			{
				WrappersManagerImpl.GetPatch(2580).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				OnUIEvent(eventData);
			}
		}
	}
}
