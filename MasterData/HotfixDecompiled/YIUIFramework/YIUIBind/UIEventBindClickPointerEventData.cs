namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/Event/点击 【ClickPointerEventData】 UIEventBindClickPointerEventData")]
	public class UIEventBindClickPointerEventData : UIEventBindClick
	{
		[NonSerialized]
		private List<EUIEventParamType> m_FilterParamType = new List<EUIEventParamType> { EUIEventParamType.Object };

		protected override List<EUIEventParamType> GetFilterParamType()
		{
			if (WrappersManagerImpl.IsPatched(1340))
			{
				return WrappersManagerImpl.GetPatch(1340).__Gen_Wrap_274(this);
			}
			return m_FilterParamType;
		}

		protected override void OnUIEvent(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1341))
			{
				WrappersManagerImpl.GetPatch(1341).__Gen_Wrap_12(this, eventData);
				return;
			}
			UIEventBase uIEvent = m_UIEvent;
			if (uIEvent != null)
			{
				uIEvent.Invoke((object)eventData);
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
