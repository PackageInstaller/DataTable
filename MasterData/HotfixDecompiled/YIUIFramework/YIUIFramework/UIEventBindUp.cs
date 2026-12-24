namespace YIUIFramework
{
	[AddComponentMenu("YIUIBind/Event/抬起或离开 【Press】 UIEventBindUp")]
	public class UIEventBindUp : UIEventBind, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		[SerializeField]
		private Selectable m_Selectable;

		[NonSerialized]
		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>();

		private bool m_PointerExit;

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2594))
				{
					return WrappersManagerImpl.GetPatch(2594).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(2595))
			{
				return WrappersManagerImpl.GetPatch(2595).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2596))
			{
				WrappersManagerImpl.GetPatch(2596).__Gen_Wrap_11(this);
			}
			else if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		protected virtual void OnUIEvent()
		{
			if (WrappersManagerImpl.IsPatched(2597))
			{
				WrappersManagerImpl.GetPatch(2597).__Gen_Wrap_11(this);
			}
			else
			{
				m_UIEvent?.Invoke();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2598))
			{
				WrappersManagerImpl.GetPatch(2598).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				m_PointerExit = false;
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2599))
			{
				WrappersManagerImpl.GetPatch(2599).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				OnUpOrExit();
			}
		}

		public void OnUpOrExit()
		{
			if (WrappersManagerImpl.IsPatched(2600))
			{
				WrappersManagerImpl.GetPatch(2600).__Gen_Wrap_11(this);
			}
			else if (!m_PointerExit)
			{
				m_PointerExit = true;
				try
				{
					OnUIEvent();
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2601))
			{
				WrappersManagerImpl.GetPatch(2601).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				OnUpOrExit();
			}
		}
	}
}
