namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(UIDataBindChange))]
	[AddComponentMenu("YIUIBind/Data/★改变数据条件 【Change Condition】 UIDataBindChangeCondition")]
	public class UIDataBindChangeCondition : UIDataBindBool
	{
		[SerializeField]
		private UIDataBindChange m_UIDataBindChange;

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1200))
			{
				WrappersManagerImpl.GetPatch(1200).__Gen_Wrap_11(this);
			}
			else if (GetResult())
			{
				m_UIDataBindChange.ChangeDataValue();
			}
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1201))
			{
				WrappersManagerImpl.GetPatch(1201).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_UIDataBindChange == null)
			{
				m_UIDataBindChange = GetComponent<UIDataBindChange>();
			}
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
