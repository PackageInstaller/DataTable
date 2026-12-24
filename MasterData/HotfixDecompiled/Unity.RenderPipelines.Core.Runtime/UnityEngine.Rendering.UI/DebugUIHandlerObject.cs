namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerObject : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Text valueLabel;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1954))
			{
				WrappersManagerImpl.GetPatch(1954).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			DebugUI.ObjectField objectField = CastWidget<DebugUI.ObjectField>();
			nameLabel.text = objectField.displayName;
			valueLabel.text = objectField.GetValue().name;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1955))
			{
				return WrappersManagerImpl.GetPatch(1955).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1956))
			{
				WrappersManagerImpl.GetPatch(1956).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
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
	}
}
