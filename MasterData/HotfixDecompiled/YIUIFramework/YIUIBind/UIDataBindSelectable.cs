namespace YIUIBind
{
	[RequireComponent(typeof(Selectable))]
	[AddComponentMenu("YIUIBind/Data/交互 【Selectable】 UIDataBindSelectable")]
	public sealed class UIDataBindSelectable : UIDataBindBool
	{
		[SerializeField]
		private Selectable m_Selectable;

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1240))
			{
				WrappersManagerImpl.GetPatch(1240).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Selectable == null)
			{
				m_Selectable = GetComponent<Selectable>();
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1241))
			{
				WrappersManagerImpl.GetPatch(1241).__Gen_Wrap_11(this);
			}
			else if (!(m_Selectable == null))
			{
				m_Selectable.interactable = GetResult();
			}
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
