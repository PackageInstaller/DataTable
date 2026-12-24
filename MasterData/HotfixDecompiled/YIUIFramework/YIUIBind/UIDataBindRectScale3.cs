namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI缩放 【RectScale3】 UIDataBindRectScale3")]
	public class UIDataBindRectScale3 : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1272))
			{
				return WrappersManagerImpl.GetPatch(1272).__Gen_Wrap_88(this);
			}
			return 16;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1273))
			{
				return WrappersManagerImpl.GetPatch(1273).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1274))
			{
				WrappersManagerImpl.GetPatch(1274).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1275))
			{
				WrappersManagerImpl.GetPatch(1275).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				Vector3 firstValue = GetFirstValue<Vector3>();
				m_RectTransform.localScale = firstValue;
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
