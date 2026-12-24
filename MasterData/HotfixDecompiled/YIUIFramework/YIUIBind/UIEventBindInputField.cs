namespace YIUIBind
{
	[RequireComponent(typeof(InputField))]
	[AddComponentMenu("YIUIBind/Event/输入栏 【InputField】 UIEventBindInputField")]
	public class UIEventBindInputField : UIEventBind
	{
		[SerializeField]
		private InputField m_InputField;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.String };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1356))
				{
					return WrappersManagerImpl.GetPatch(1356).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1357))
			{
				return WrappersManagerImpl.GetPatch(1357).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1358))
			{
				WrappersManagerImpl.GetPatch(1358).__Gen_Wrap_11(this);
			}
			else if ((object)m_InputField == null)
			{
				m_InputField = GetComponent<InputField>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1359))
			{
				WrappersManagerImpl.GetPatch(1359).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onValueChanged.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1361))
			{
				WrappersManagerImpl.GetPatch(1361).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onValueChanged.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(string value)
		{
			if (WrappersManagerImpl.IsPatched(1360))
			{
				WrappersManagerImpl.GetPatch(1360).__Gen_Wrap_12(this, value);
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
