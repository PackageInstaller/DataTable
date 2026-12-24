namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Event/点击 【Click String】 UIEventBindClickString")]
	public class UIEventBindClickString : UIEventBindClick
	{
		[SerializeField]
		private string m_ExtraParam;

		[NonSerialized]
		private List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.String };

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1342))
			{
				return WrappersManagerImpl.GetPatch(1342).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		protected override void OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1343))
			{
				WrappersManagerImpl.GetPatch(1343).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				m_UIEvent?.Invoke(m_ExtraParam);
			}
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
