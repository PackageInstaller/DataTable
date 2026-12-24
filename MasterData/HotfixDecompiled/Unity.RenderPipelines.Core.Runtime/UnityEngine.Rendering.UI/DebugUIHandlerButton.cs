namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerButton : DebugUIHandlerWidget
	{
		public Text nameLabel;

		private DebugUI.Button m_Field;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1851))
			{
				WrappersManagerImpl.GetPatch(1851).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Button>();
			nameLabel.text = m_Field.displayName;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1852))
			{
				return WrappersManagerImpl.GetPatch(1852).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1853))
			{
				WrappersManagerImpl.GetPatch(1853).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1854))
			{
				WrappersManagerImpl.GetPatch(1854).__Gen_Wrap_12(this);
			}
			else if (m_Field.action != null)
			{
				m_Field.action();
			}
		}

		public void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			base.SetWidget(P0);
		}

		public bool <>iFixBaseProxy_OnSelection(bool P0, DebugUIHandlerWidget P1)
		{
			return base.OnSelection(P0, P1);
		}

		public void <>iFixBaseProxy_OnDeselection()
		{
			base.OnDeselection();
		}

		public void <>iFixBaseProxy_OnAction()
		{
			base.OnAction();
		}
	}
}
