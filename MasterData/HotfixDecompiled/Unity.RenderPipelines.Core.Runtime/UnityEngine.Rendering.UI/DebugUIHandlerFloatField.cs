namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerFloatField : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Text valueLabel;

		private DebugUI.FloatField m_Field;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1916))
			{
				WrappersManagerImpl.GetPatch(1916).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.FloatField>();
			nameLabel.text = m_Field.displayName;
			UpdateValueLabel();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1918))
			{
				return WrappersManagerImpl.GetPatch(1918).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1919))
			{
				WrappersManagerImpl.GetPatch(1919).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1920))
			{
				WrappersManagerImpl.GetPatch(1920).__Gen_Wrap_101(this, fast);
			}
			else
			{
				ChangeValue(fast, 1f);
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1922))
			{
				WrappersManagerImpl.GetPatch(1922).__Gen_Wrap_101(this, fast);
			}
			else
			{
				ChangeValue(fast, -1f);
			}
		}

		private void ChangeValue(bool fast, float multiplier)
		{
			if (WrappersManagerImpl.IsPatched(1921))
			{
				WrappersManagerImpl.GetPatch(1921).__Gen_Wrap_702(this, fast, multiplier);
				return;
			}
			float value = m_Field.GetValue();
			value += m_Field.incStep * (fast ? m_Field.incStepMult : 1f) * multiplier;
			m_Field.SetValue(value);
			UpdateValueLabel();
		}

		private void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1917))
			{
				WrappersManagerImpl.GetPatch(1917).__Gen_Wrap_12(this);
			}
			else
			{
				valueLabel.text = m_Field.GetValue().ToString("N" + m_Field.decimals);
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
