namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Event/数据改变 【ChangeDataValue】 UIEventBindChangeDataValue")]
	[RequireComponent(typeof(UIDataBindChange))]
	public class UIEventBindChangeDataValue : UIEventBind
	{
		[SerializeField]
		private UIDataBindChange m_UIDataBindChange;

		internal List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType>();

		protected override bool IsTaskEvent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1297))
				{
					return WrappersManagerImpl.GetPatch(1297).__Gen_Wrap_21(this);
				}
				return false;
			}
		}

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1298))
			{
				return WrappersManagerImpl.GetPatch(1298).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(1299))
			{
				WrappersManagerImpl.GetPatch(1299).__Gen_Wrap_11(this);
			}
			else
			{
				InitBindChange();
			}
		}

		private void InitBindChange()
		{
			if (WrappersManagerImpl.IsPatched(1300))
			{
				WrappersManagerImpl.GetPatch(1300).__Gen_Wrap_11(this);
				return;
			}
			if ((object)m_UIDataBindChange == null)
			{
				m_UIDataBindChange = GetComponent<UIDataBindChange>();
			}
			if (m_UIDataBindChange != null)
			{
				m_UIDataBindChange.AddChangeAction(OnChangeDataValue);
			}
		}

		private void OnChangeDataValue()
		{
			if (WrappersManagerImpl.IsPatched(1301))
			{
				WrappersManagerImpl.GetPatch(1301).__Gen_Wrap_11(this);
				return;
			}
			try
			{
				m_UIEvent?.Invoke();
			}
			catch (Exception)
			{
				throw;
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1302))
			{
				WrappersManagerImpl.GetPatch(1302).__Gen_Wrap_11(this);
			}
			else if (m_UIDataBindChange != null)
			{
				m_UIDataBindChange.RemoveChangeAction(OnChangeDataValue);
			}
		}
	}
}
