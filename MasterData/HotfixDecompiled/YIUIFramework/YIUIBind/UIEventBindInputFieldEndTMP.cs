namespace YIUIBind
{
	[RequireComponent(typeof(TMP_InputField))]
	[AddComponentMenu("YIUIBind/Event/输入栏 【InputFieldEnd TMP】 UIEventBindInputFieldEndTMP")]
	public class UIEventBindInputFieldEndTMP : UIEventBind
	{
		[SerializeField]
		private TMP_InputField m_InputField;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.String };

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1368))
				{
					return WrappersManagerImpl.GetPatch(1368).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1369))
			{
				return WrappersManagerImpl.GetPatch(1369).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1370))
			{
				WrappersManagerImpl.GetPatch(1370).__Gen_Wrap_11(this);
			}
			else if ((object)m_InputField == null)
			{
				m_InputField = GetComponent<TMP_InputField>();
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1371))
			{
				WrappersManagerImpl.GetPatch(1371).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onEndEdit.AddListener(OnValueChanged);
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1373))
			{
				WrappersManagerImpl.GetPatch(1373).__Gen_Wrap_11(this);
			}
			else
			{
				m_InputField.onEndEdit.RemoveListener(OnValueChanged);
			}
		}

		private void OnValueChanged(string value)
		{
			if (WrappersManagerImpl.IsPatched(1372))
			{
				WrappersManagerImpl.GetPatch(1372).__Gen_Wrap_12(this, value);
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
