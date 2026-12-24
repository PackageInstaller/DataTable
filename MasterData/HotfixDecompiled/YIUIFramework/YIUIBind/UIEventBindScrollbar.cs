namespace YIUIBind
{
	[RequireComponent(typeof(Scrollbar))]
	[AddComponentMenu("YIUIBind/Event/滚动条 【Scrollbar】 UIEventBindScrollbar")]
	public class UIEventBindScrollbar : UIEventBind
	{
		[SerializeField]
		private Scrollbar m_Scrollbar;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Float };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1380))
				{
					return WrappersManagerImpl.GetPatch(1380).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1381))
			{
				return WrappersManagerImpl.GetPatch(1381).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1382))
			{
				WrappersManagerImpl.GetPatch(1382).__Gen_Wrap_11(this);
			}
			else if ((object)m_Scrollbar == null)
			{
				m_Scrollbar = GetComponent<Scrollbar>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1383))
			{
				WrappersManagerImpl.GetPatch(1383).__Gen_Wrap_11(this);
			}
			else
			{
				m_Scrollbar.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1385))
			{
				WrappersManagerImpl.GetPatch(1385).__Gen_Wrap_11(this);
			}
			else
			{
				m_Scrollbar.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(float value)
		{
			if (WrappersManagerImpl.IsPatched(1384))
			{
				WrappersManagerImpl.GetPatch(1384).__Gen_Wrap_16(this, value);
				return;
			}
			try
			{
				m_UIEvent?.Invoke(value);
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
