namespace YIUIBind
{
	[RequireComponent(typeof(TMP_Dropdown))]
	[AddComponentMenu("YIUIBind/Event/下拉菜单 【Dropdown TMP】 UIEventBindDropdownTMP")]
	public class UIEventBindDropdownTMP : UIEventBind
	{
		[SerializeField]
		private TMP_Dropdown m_Dropdown;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Int };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1350))
				{
					return WrappersManagerImpl.GetPatch(1350).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1351))
			{
				return WrappersManagerImpl.GetPatch(1351).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1352))
			{
				WrappersManagerImpl.GetPatch(1352).__Gen_Wrap_11(this);
			}
			else if ((object)m_Dropdown == null)
			{
				m_Dropdown = GetComponent<TMP_Dropdown>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1353))
			{
				WrappersManagerImpl.GetPatch(1353).__Gen_Wrap_11(this);
			}
			else
			{
				m_Dropdown.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1355))
			{
				WrappersManagerImpl.GetPatch(1355).__Gen_Wrap_11(this);
			}
			else
			{
				m_Dropdown.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(int value)
		{
			if (WrappersManagerImpl.IsPatched(1354))
			{
				WrappersManagerImpl.GetPatch(1354).__Gen_Wrap_18(this, value);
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
