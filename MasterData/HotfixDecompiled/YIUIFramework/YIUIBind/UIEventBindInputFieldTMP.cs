namespace YIUIBind
{
	[RequireComponent(typeof(TMP_InputField))]
	[AddComponentMenu("YIUIBind/Event/输入栏 【InputField TMP】 UIEventBindInputFieldTMP")]
	public class UIEventBindInputFieldTMP : UIEventBind
	{
		[SerializeField]
		private TMP_InputField m_InputField;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.String };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1374))
				{
					return WrappersManagerImpl.GetPatch(1374).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1375))
			{
				return WrappersManagerImpl.GetPatch(1375).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1376))
			{
				WrappersManagerImpl.GetPatch(1376).__Gen_Wrap_11(this);
			}
			else if ((object)m_InputField == null)
			{
				m_InputField = GetComponent<TMP_InputField>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1377))
			{
				WrappersManagerImpl.GetPatch(1377).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1379))
			{
				WrappersManagerImpl.GetPatch(1379).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(string value)
		{
			if (WrappersManagerImpl.IsPatched(1378))
			{
				WrappersManagerImpl.GetPatch(1378).__Gen_Wrap_12(this, value);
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
