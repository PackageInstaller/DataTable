namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerToggle : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Toggle valueToggle;

		public Image checkmarkImage;

		protected internal DebugUI.BoolField m_Field;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1987))
			{
				WrappersManagerImpl.GetPatch(1987).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.BoolField>();
			nameLabel.text = m_Field.displayName;
			UpdateValueLabel();
			valueToggle.onValueChanged.AddListener(OnToggleValueChanged);
		}

		private void OnToggleValueChanged(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1988))
			{
				WrappersManagerImpl.GetPatch(1988).__Gen_Wrap_101(this, value);
			}
			else
			{
				m_Field.SetValue(value);
			}
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1989))
			{
				return WrappersManagerImpl.GetPatch(1989).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			checkmarkImage.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1990))
			{
				WrappersManagerImpl.GetPatch(1990).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			checkmarkImage.color = colorDefault;
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1991))
			{
				WrappersManagerImpl.GetPatch(1991).__Gen_Wrap_12(this);
				return;
			}
			bool value = !m_Field.GetValue();
			m_Field.SetValue(value);
			UpdateValueLabel();
		}

		protected internal virtual void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1986))
			{
				WrappersManagerImpl.GetPatch(1986).__Gen_Wrap_12(this);
			}
			else if (valueToggle != null)
			{
				valueToggle.isOn = m_Field.GetValue();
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
