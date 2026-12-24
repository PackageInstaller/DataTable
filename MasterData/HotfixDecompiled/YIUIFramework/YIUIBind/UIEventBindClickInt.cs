namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Event/点击 【Click Int】 UIEventBindClickInt")]
	public class UIEventBindClickInt : UIEventBindClick
	{
		[SerializeField]
		private int m_ExtraParam;

		[NonSerialized]
		private List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Int };

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1338))
			{
				return WrappersManagerImpl.GetPatch(1338).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		protected override void OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1339))
			{
				WrappersManagerImpl.GetPatch(1339).__Gen_Wrap_12(this, eventData);
				return;
			}
			m_UIEvent?.Invoke(m_ExtraParam);
			FireGuideCallback();
		}

		public List<EUIEventParamType> <>iFixBaseProxy_GetFilterParamType()
		{
			return base.GetFilterParamType();
		}

		public void <>iFixBaseProxy_OnUIEvent(PointerEventData P0)
		{
			base.OnUIEvent(P0);
		}
	}
}
