namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI位置 【RectPos2】 UIDataBindRectPos2 s")]
	public class UIDataBindRectPos2 : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		[SerializeField]
		private bool m_LocalPosition = true;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1252))
			{
				return WrappersManagerImpl.GetPatch(1252).__Gen_Wrap_88(this);
			}
			return 4096;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1253))
			{
				return WrappersManagerImpl.GetPatch(1253).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1254))
			{
				WrappersManagerImpl.GetPatch(1254).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1255))
			{
				WrappersManagerImpl.GetPatch(1255).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				Vector2 firstValue = GetFirstValue<Vector2>();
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
