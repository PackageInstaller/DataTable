namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(Graphic))]
	[AddComponentMenu("YIUIBind/Data/颜色 【Color】 UIDataBindColor")]
	public class UIDataBindColor : UIDataBindSelectBase
	{
		[SerializeField]
		private Graphic m_Graphic;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1202))
			{
				return WrappersManagerImpl.GetPatch(1202).__Gen_Wrap_88(this);
			}
			return 8192;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1203))
			{
				return WrappersManagerImpl.GetPatch(1203).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1204))
			{
				WrappersManagerImpl.GetPatch(1204).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Graphic == null)
			{
				m_Graphic = GetComponent<Graphic>();
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1205))
			{
				WrappersManagerImpl.GetPatch(1205).__Gen_Wrap_11(this);
				return;
			}
			Color firstValue = GetFirstValue<Color>();
			if (m_Graphic != null)
			{
				m_Graphic.color = firstValue;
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
