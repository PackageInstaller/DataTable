namespace YIUIBind
{
	[RequireComponent(typeof(UIGrayscale))]
	[AddComponentMenu("YIUIBind/Data/置灰 【Gray】 UIDataBindGray")]
	public sealed class UIDataBindGray : UIDataBindBool
	{
		[SerializeField]
		[Range(0f, 255f)]
		private int m_EnabledGray;

		[SerializeField]
		[Range(0f, 255f)]
		private int m_DisabledGray = 255;

		[SerializeField]
		private UIGrayscale m_Grayscale;

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1206))
			{
				WrappersManagerImpl.GetPatch(1206).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Grayscale == null)
			{
				m_Grayscale = GetComponent<UIGrayscale>();
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1207))
			{
				WrappersManagerImpl.GetPatch(1207).__Gen_Wrap_11(this);
			}
			else if (!(m_Grayscale == null))
			{
				m_Grayscale.GrayScale = (GetResult() ? m_EnabledGray : m_DisabledGray);
			}
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}
