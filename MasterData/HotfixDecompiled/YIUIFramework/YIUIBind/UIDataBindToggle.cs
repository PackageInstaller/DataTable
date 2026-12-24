namespace YIUIBind
{
	[RequireComponent(typeof(Toggle))]
	[AddComponentMenu("YIUIBind/Data/开关 【Toggle】 UIDataBindSelectable")]
	public sealed class UIDataBindToggle : UIDataBindBool
	{
		[SerializeField]
		private Toggle m_Toggle;

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1250))
			{
				WrappersManagerImpl.GetPatch(1250).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Toggle == null)
			{
				m_Toggle = GetComponent<Toggle>();
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1251))
			{
				WrappersManagerImpl.GetPatch(1251).__Gen_Wrap_11(this);
			}
			else if (!(m_Toggle == null))
			{
				bool result = GetResult();
				if (m_Toggle.isOn != result)
				{
					m_Toggle.isOn = result;
				}
			}
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
