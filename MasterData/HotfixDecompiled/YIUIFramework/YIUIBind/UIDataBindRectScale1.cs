namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI缩放 【RectScale1】 UIDataBindRectScale1")]
	public class UIDataBindRectScale1 : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		[SerializeField]
		private Vector3 m_Target = Vector3.right;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1268))
			{
				return WrappersManagerImpl.GetPatch(1268).__Gen_Wrap_88(this);
			}
			return 8;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1269))
			{
				return WrappersManagerImpl.GetPatch(1269).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1270))
			{
				WrappersManagerImpl.GetPatch(1270).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1271))
			{
				WrappersManagerImpl.GetPatch(1271).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				float firstValue = GetFirstValue(0f);
				m_RectTransform.localScale = m_Target * firstValue;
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
