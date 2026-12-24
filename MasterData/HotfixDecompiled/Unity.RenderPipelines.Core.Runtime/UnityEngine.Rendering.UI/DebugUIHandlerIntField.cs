namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerIntField : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Text valueLabel;

		private DebugUI.IntField m_Field;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1945))
			{
				WrappersManagerImpl.GetPatch(1945).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.IntField>();
			nameLabel.text = m_Field.displayName;
			UpdateValueLabel();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1947))
			{
				return WrappersManagerImpl.GetPatch(1947).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1948))
			{
				WrappersManagerImpl.GetPatch(1948).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1949))
			{
				WrappersManagerImpl.GetPatch(1949).__Gen_Wrap_101(this, fast);
			}
			else
			{
				ChangeValue(fast, 1);
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1951))
			{
				WrappersManagerImpl.GetPatch(1951).__Gen_Wrap_101(this, fast);
			}
			else
			{
				ChangeValue(fast, -1);
			}
		}

		private void ChangeValue(bool fast, int multiplier)
		{
			if (WrappersManagerImpl.IsPatched(1950))
			{
				WrappersManagerImpl.GetPatch(1950).__Gen_Wrap_100(this, fast, multiplier);
				return;
			}
			int value = m_Field.GetValue();
			value += m_Field.incStep * ((!fast) ? 1 : m_Field.intStepMult) * multiplier;
			m_Field.SetValue(value);
			UpdateValueLabel();
		}

		private void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1946))
			{
				WrappersManagerImpl.GetPatch(1946).__Gen_Wrap_12(this);
			}
			else if (valueLabel != null)
			{
				valueLabel.text = m_Field.GetValue().ToString("N0");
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

		public void <>iFixBaseProxy_OnIncrement(bool P0)
		{
			base.OnIncrement(P0);
		}

		public void <>iFixBaseProxy_OnDecrement(bool P0)
		{
			base.OnDecrement(P0);
		}
	}
}
