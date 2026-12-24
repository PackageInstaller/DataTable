namespace YIUIBind
{
	[RequireComponent(typeof(InputField))]
	[AddComponentMenu("YIUIBind/Event/输入栏 【InputFieldEnd】 UIEventBindInputFieldEnd")]
	public class UIEventBindInputFieldEnd : UIEventBind
	{
		[SerializeField]
		private InputField m_InputField;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.String };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1362))
				{
					return WrappersManagerImpl.GetPatch(1362).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1363))
			{
				return WrappersManagerImpl.GetPatch(1363).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1364))
			{
				WrappersManagerImpl.GetPatch(1364).__Gen_Wrap_11(this);
			}
			else if ((object)m_InputField == null)
			{
				m_InputField = GetComponent<InputField>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1365))
			{
				WrappersManagerImpl.GetPatch(1365).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onEndEdit.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1367))
			{
				WrappersManagerImpl.GetPatch(1367).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onEndEdit.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(string value)
		{
			if (WrappersManagerImpl.IsPatched(1366))
			{
				WrappersManagerImpl.GetPatch(1366).__Gen_Wrap_12(this, value);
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
