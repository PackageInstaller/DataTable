namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI大小 【RectSize】 UIDataBindRectSize")]
	public class UIDataBindRectSize : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1276))
			{
				return WrappersManagerImpl.GetPatch(1276).__Gen_Wrap_88(this);
			}
			return 4096;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1277))
			{
				return WrappersManagerImpl.GetPatch(1277).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1278))
			{
				WrappersManagerImpl.GetPatch(1278).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_RectTransform == null)
			{
				m_RectTransform = GetComponent<RectTransform>();
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1279))
			{
				WrappersManagerImpl.GetPatch(1279).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				Vector2 firstValue = GetFirstValue<Vector2>();
				m_RectTransform.sizeDelta = firstValue;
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
