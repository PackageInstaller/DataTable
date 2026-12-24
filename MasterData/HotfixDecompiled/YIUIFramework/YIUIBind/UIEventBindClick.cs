namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Event/点击 【Click】 UIEventBindClick")]
	public class UIEventBindClick : UIEventBind, IPointerClickHandler, IEventSystemHandler
	{
		[SerializeField]
		private bool m_SkipWhenDrag;

		[SerializeField]
		private Selectable m_Selectable;

		internal List<EUIEventParamType> m_BaseFilterParamType = new List<EUIEventParamType>();

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1333))
				{
					return WrappersManagerImpl.GetPatch(1333).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1334))
			{
				WrappersManagerImpl.GetPatch(1334).__Gen_Wrap_12(this, eventData);
			}
			else if ((!(m_Selectable != null) || m_Selectable.interactable) && (!m_SkipWhenDrag || !eventData.dragging))
			{
				try
				{
					OnUIEvent(eventData);
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1336))
			{
				return WrappersManagerImpl.GetPatch(1336).__Gen_Wrap_274(this);
			}
			return m_BaseFilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1337))
			{
				WrappersManagerImpl.GetPatch(1337).__Gen_Wrap_11(this);
			}
			else if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		protected virtual void OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1335))
			{
				WrappersManagerImpl.GetPatch(1335).__Gen_Wrap_12(this, eventData);
				return;
			}
			m_UIEvent?.Invoke();
			FireGuideCallback();
		}
	}
}
