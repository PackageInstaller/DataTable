namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI旋转 【RectRot3】 UIDataBindRectRot3")]
	public class UIDataBindRectRot3 : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1264))
			{
				return WrappersManagerImpl.GetPatch(1264).__Gen_Wrap_88(this);
			}
			return 16;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1265))
			{
				return WrappersManagerImpl.GetPatch(1265).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1266))
			{
				WrappersManagerImpl.GetPatch(1266).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1267))
			{
				WrappersManagerImpl.GetPatch(1267).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				Vector3 firstValue = GetFirstValue<Vector3>();
				m_RectTransform.rotation = Quaternion.Euler(firstValue);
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
