namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("YIUIBind/Data/UI旋转 【RectRot1】 UIDataBindRectRot1 l")]
	public class UIDataBindRectRot1 : UIDataBindSelectBase
	{
		[SerializeField]
		private RectTransform m_RectTransform;

		[SerializeField]
		private Vector3 m_TargetRot = Vector3.forward;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1260))
			{
				return WrappersManagerImpl.GetPatch(1260).__Gen_Wrap_88(this);
			}
			return 8;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1261))
			{
				return WrappersManagerImpl.GetPatch(1261).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1262))
			{
				WrappersManagerImpl.GetPatch(1262).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1263))
			{
				WrappersManagerImpl.GetPatch(1263).__Gen_Wrap_11(this);
			}
			else if (!(m_RectTransform == null))
			{
				float firstValue = GetFirstValue(0f);
				m_RectTransform.rotation = Quaternion.Euler(m_TargetRot * firstValue);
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
