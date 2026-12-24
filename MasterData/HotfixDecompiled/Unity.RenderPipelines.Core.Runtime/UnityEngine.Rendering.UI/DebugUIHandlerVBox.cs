namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerVBox : DebugUIHandlerWidget
	{
		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(2019))
			{
				WrappersManagerImpl.GetPatch(2019).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Container = GetComponent<DebugUIHandlerContainer>();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(2020))
			{
				return WrappersManagerImpl.GetPatch(2020).__Gen_Wrap_257(this, fromNext, previous);
			}
			if (!fromNext && !m_Container.IsDirectChild(previous))
			{
				DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
				DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
				return true;
			}
			return false;
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(2021))
			{
				return WrappersManagerImpl.GetPatch(2021).__Gen_Wrap_258(this);
			}
			if (m_Container == null)
			{
				return base.Next();
			}
			DebugUIHandlerWidget firstItem = m_Container.GetFirstItem();
			if (firstItem == null)
			{
				return base.Next();
			}
			return firstItem;
		}

		public void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			base.SetWidget(P0);
		}

		public bool <>iFixBaseProxy_OnSelection(bool P0, DebugUIHandlerWidget P1)
		{
			return base.OnSelection(P0, P1);
		}

		public DebugUIHandlerWidget <>iFixBaseProxy_Next()
		{
			return base.Next();
		}
	}
}
