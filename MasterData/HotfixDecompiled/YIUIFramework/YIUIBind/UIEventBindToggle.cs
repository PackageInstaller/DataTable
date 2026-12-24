namespace YIUIBind
{
	[RequireComponent(typeof(Toggle))]
	[AddComponentMenu("YIUIBind/Event/开关 【Toggle】 UIEventBindToggle")]
	public class UIEventBindToggle : UIEventBind
	{
		[SerializeField]
		private Toggle m_Toggle;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Bool };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1392))
				{
					return WrappersManagerImpl.GetPatch(1392).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1393))
			{
				return WrappersManagerImpl.GetPatch(1393).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1394))
			{
				WrappersManagerImpl.GetPatch(1394).__Gen_Wrap_11(this);
			}
			else if ((object)m_Toggle == null)
			{
				m_Toggle = GetComponent<Toggle>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1395))
			{
				WrappersManagerImpl.GetPatch(1395).__Gen_Wrap_11(this);
			}
			else
			{
				m_Toggle.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1397))
			{
				WrappersManagerImpl.GetPatch(1397).__Gen_Wrap_11(this);
			}
			else
			{
				m_Toggle.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1396))
			{
				WrappersManagerImpl.GetPatch(1396).__Gen_Wrap_22(this, value);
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
