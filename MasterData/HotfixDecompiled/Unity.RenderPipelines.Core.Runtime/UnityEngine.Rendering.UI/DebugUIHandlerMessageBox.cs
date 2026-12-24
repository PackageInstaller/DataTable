namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerMessageBox : DebugUIHandlerWidget
	{
		public Text nameLabel;

		private DebugUI.MessageBox m_Field;

		private static Color32 k_WarningBackgroundColor = new Color32(231, 180, 3, 30);

		private static Color32 k_WarningTextColor = new Color32(231, 180, 3, byte.MaxValue);

		private static Color32 k_ErrorBackgroundColor = new Color32(231, 75, 3, 30);

		private static Color32 k_ErrorTextColor = new Color32(231, 75, 3, byte.MaxValue);

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1952))
			{
				WrappersManagerImpl.GetPatch(1952).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.MessageBox>();
			nameLabel.text = m_Field.displayName;
			Image component = GetComponent<Image>();
			switch (m_Field.style)
			{
			case DebugUI.MessageBox.Style.Warning:
				component.color = k_WarningBackgroundColor;
				break;
			case DebugUI.MessageBox.Style.Error:
				component.color = k_ErrorBackgroundColor;
				break;
			}
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1953))
			{
				return WrappersManagerImpl.GetPatch(1953).__Gen_Wrap_257(this, fromNext, previous);
			}
			return false;
		}

		public void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			base.SetWidget(P0);
		}

		public bool <>iFixBaseProxy_OnSelection(bool P0, DebugUIHandlerWidget P1)
		{
			return base.OnSelection(P0, P1);
		}
	}
}
