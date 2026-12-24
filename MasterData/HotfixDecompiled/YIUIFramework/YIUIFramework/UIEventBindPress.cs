namespace YIUIFramework
{
	[AddComponentMenu("YIUIBind/Event/长按 【Press】 UIEventBindPress")]
	public class UIEventBindPress : UIEventBind, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		[SerializeField]
		private float m_PressTime;

		[SerializeField]
		private bool m_SkipExit;

		[SerializeField]
		private Vector2 m_EffectiveRange = new Vector2(50f, 50f);

		[SerializeField]
		private Selectable m_Selectable;

		[NonSerialized]
		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>();

		private bool m_PointerExit;

		private Vector2 m_LastPos;

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2581))
				{
					return WrappersManagerImpl.GetPatch(2581).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(2582))
			{
				return WrappersManagerImpl.GetPatch(2582).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2583))
			{
				WrappersManagerImpl.GetPatch(2583).__Gen_Wrap_11(this);
			}
			else if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		protected virtual void OnUIEvent()
		{
			if (WrappersManagerImpl.IsPatched(2584))
			{
				WrappersManagerImpl.GetPatch(2584).__Gen_Wrap_11(this);
			}
			else
			{
				m_UIEvent?.Invoke();
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2585))
			{
				WrappersManagerImpl.GetPatch(2585).__Gen_Wrap_12(this, eventData);
				return;
			}
			m_PointerExit = false;
			m_LastPos = Input.mousePosition;
			if (m_PressTime <= 0f)
			{
				PressEnd(0.0, 0.0, 0.0);
				return;
			}
			Singleton<CountDownMgr>.Inst?.Remove(PressEnd);
			Singleton<CountDownMgr>.Inst?.Add(PressEnd, m_PressTime);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2590))
			{
				WrappersManagerImpl.GetPatch(2590).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				Singleton<CountDownMgr>.Inst?.Remove(PressEnd);
			}
		}

		private void PressEnd(double _, double __, double ___)
		{
			if (WrappersManagerImpl.IsPatched(2586))
			{
				WrappersManagerImpl.GetPatch(2586).__Gen_Wrap_372(this, _, __, ___);
			}
			else
			{
				if ((m_Selectable != null && !m_Selectable.interactable) || (m_SkipExit && m_PointerExit))
				{
					return;
				}
				float x = Input.mousePosition.x;
				float y = Input.mousePosition.y;
				if (!(Mathf.Abs(m_LastPos.x - x) > m_EffectiveRange.x) && !(Mathf.Abs(m_LastPos.y - y) > m_EffectiveRange.y))
				{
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
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2591))
			{
				WrappersManagerImpl.GetPatch(2591).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				m_PointerExit = true;
			}
		}

		public void SetClickRange(Vector2 range)
		{
			if (WrappersManagerImpl.IsPatched(2592))
			{
				WrappersManagerImpl.GetPatch(2592).__Gen_Wrap_23(this, range);
			}
			else
			{
				m_EffectiveRange = range;
			}
		}

		public void SetPressTime(float time)
		{
			if (WrappersManagerImpl.IsPatched(2593))
			{
				WrappersManagerImpl.GetPatch(2593).__Gen_Wrap_16(this, time);
			}
			else if (time >= 0f)
			{
				m_PressTime = time;
			}
		}
	}
}
