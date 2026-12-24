namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI位置 【RectPos3】 UIDataBindRectPos3 y")]
	public class UIDataBindRectPos3 : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		[SerializeField]
		private bool m_LocalPosition = true;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1256))
			{
				return WrappersManagerImpl.GetPatch(1256).__Gen_Wrap_88(this);
			}
			return 16;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1257))
			{
				return WrappersManagerImpl.GetPatch(1257).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1258))
			{
				WrappersManagerImpl.GetPatch(1258).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1259))
			{
				WrappersManagerImpl.GetPatch(1259).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				Vector3 firstValue = GetFirstValue<Vector3>();
				if (m_LocalPosition)
				{
					m_RectTransform.localPosition = firstValue;
				}
				else
				{
					m_RectTransform.position = firstValue;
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
