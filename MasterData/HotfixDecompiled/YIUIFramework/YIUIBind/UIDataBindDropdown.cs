namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(Dropdown))]
	[AddComponentMenu("YIUIBind/Data/下拉菜单 【Dropdown】 UIDataBindDropdown")]
	public class UIDataBindDropdown : UIDataBindSelectBase
	{
		[SerializeField]
		private Dropdown m_Dropdown;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1227))
			{
				return WrappersManagerImpl.GetPatch(1227).__Gen_Wrap_88(this);
			}
			return 4;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1228))
			{
				return WrappersManagerImpl.GetPatch(1228).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1229))
			{
				WrappersManagerImpl.GetPatch(1229).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Dropdown == null)
			{
				m_Dropdown = GetComponent<Dropdown>();
			}
			if (m_Dropdown != null)
			{
				m_Dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
				m_Dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
			}
		}

		private void OnDropdownValueChanged(int index)
		{
			if (WrappersManagerImpl.IsPatched(1230))
			{
				WrappersManagerImpl.GetPatch(1230).__Gen_Wrap_18(this, index);
			}
			else
			{
				SetFirstValue(index);
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1231))
			{
				WrappersManagerImpl.GetPatch(1231).__Gen_Wrap_11(this);
			}
			else if (!(m_Dropdown == null))
			{
				int firstValue = GetFirstValue(0);
				if (m_Dropdown.value != firstValue)
				{
					m_Dropdown.value = firstValue;
				}
			}
		}

		public int <>iFixBaseProxy_SelectMax()
		{
			return base.SelectMax();
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
