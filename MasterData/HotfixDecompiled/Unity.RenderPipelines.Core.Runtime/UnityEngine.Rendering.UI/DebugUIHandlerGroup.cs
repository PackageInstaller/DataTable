namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerGroup : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Transform header;

		private DebugUI.Container m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1931))
			{
				WrappersManagerImpl.GetPatch(1931).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Container>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			if (m_Field.hideDisplayName)
			{
				header.gameObject.SetActive(value: false);
			}
			else
			{
				nameLabel.text = m_Field.displayName;
			}
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1932))
			{
				return WrappersManagerImpl.GetPatch(1932).__Gen_Wrap_257(this, fromNext, previous);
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
			if (WrappersManagerImpl.IsPatched(1933))
			{
				return WrappersManagerImpl.GetPatch(1933).__Gen_Wrap_258(this);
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
