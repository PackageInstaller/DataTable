namespace YIUIBind
{
	[RequireComponent(typeof(Dropdown))]
	[AddComponentMenu("YIUIBind/Event/下拉菜单 【Dropdown】 UIEventBindDropdown")]
	public class UIEventBindDropdown : UIEventBind
	{
		[SerializeField]
		private Dropdown m_Dropdown;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Int };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1344))
				{
					return WrappersManagerImpl.GetPatch(1344).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1345))
			{
				return WrappersManagerImpl.GetPatch(1345).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1346))
			{
				WrappersManagerImpl.GetPatch(1346).__Gen_Wrap_11(this);
			}
			else if ((object)m_Dropdown == null)
			{
				m_Dropdown = GetComponent<Dropdown>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1347))
			{
				WrappersManagerImpl.GetPatch(1347).__Gen_Wrap_11(this);
			}
			else
			{
				m_Dropdown.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1349))
			{
				WrappersManagerImpl.GetPatch(1349).__Gen_Wrap_11(this);
			}
			else
			{
				m_Dropdown.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(int value)
		{
			if (WrappersManagerImpl.IsPatched(1348))
			{
				WrappersManagerImpl.GetPatch(1348).__Gen_Wrap_18(this, value);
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
