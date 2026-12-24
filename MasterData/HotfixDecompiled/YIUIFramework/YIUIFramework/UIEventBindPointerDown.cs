namespace YIUIFramework
{
	[AddComponentMenu("YIUIBind/Event/按下 【Press】 UIEventBindPointerDown")]
	public class UIEventBindPointerDown : UIEventBind, IPointerDownHandler, IEventSystemHandler
	{
		[SerializeField]
		private Selectable m_Selectable;

		[NonSerialized]
		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>();

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2571))
				{
					return WrappersManagerImpl.GetPatch(2571).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(2572))
			{
				return WrappersManagerImpl.GetPatch(2572).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2573))
			{
				WrappersManagerImpl.GetPatch(2573).__Gen_Wrap_11(this);
			}
			else if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		protected virtual void OnUIEvent()
		{
			if (WrappersManagerImpl.IsPatched(2574))
			{
				WrappersManagerImpl.GetPatch(2574).__Gen_Wrap_11(this);
			}
			else if (!(m_Selectable != null) || m_Selectable.interactable)
			{
				m_UIEvent?.Invoke();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2575))
			{
				WrappersManagerImpl.GetPatch(2575).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				OnUIEvent();
			}
		}
	}
}
