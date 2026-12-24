namespace YIUIBind
{
	[RequireComponent(typeof(Slider))]
	[AddComponentMenu("YIUIBind/Event/滑动条 【Slider】 UIEventBindSlider")]
	public class UIEventBindSlider : UIEventBind
	{
		[SerializeField]
		private Slider m_Slider;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Float };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1386))
				{
					return WrappersManagerImpl.GetPatch(1386).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1387))
			{
				return WrappersManagerImpl.GetPatch(1387).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1388))
			{
				WrappersManagerImpl.GetPatch(1388).__Gen_Wrap_11(this);
			}
			else if ((object)m_Slider == null)
			{
				m_Slider = GetComponent<Slider>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1389))
			{
				WrappersManagerImpl.GetPatch(1389).__Gen_Wrap_11(this);
			}
			else
			{
				m_Slider.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1391))
			{
				WrappersManagerImpl.GetPatch(1391).__Gen_Wrap_11(this);
			}
			else
			{
				m_Slider.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(float value)
		{
			if (WrappersManagerImpl.IsPatched(1390))
			{
				WrappersManagerImpl.GetPatch(1390).__Gen_Wrap_16(this, value);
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
