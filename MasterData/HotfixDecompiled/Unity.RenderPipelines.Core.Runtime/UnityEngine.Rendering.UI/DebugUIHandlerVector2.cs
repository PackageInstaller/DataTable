namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerVector2 : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public UIFoldout valueToggle;

		public DebugUIHandlerIndirectFloatField fieldX;

		public DebugUIHandlerIndirectFloatField fieldY;

		private DebugUI.Vector2Field m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(2022))
			{
				WrappersManagerImpl.GetPatch(2022).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Vector2Field>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			nameLabel.text = m_Field.displayName;
			fieldX.getter = () => m_Field.GetValue().x;
			fieldX.setter = (float x) =>
			{
				SetValue(x, x: true);
			};
			fieldX.nextUIHandler = fieldY;
			SetupSettings(fieldX);
			fieldY.getter = () => m_Field.GetValue().y;
			fieldY.setter = (float x) =>
			{
				SetValue(x, x: false, y: true);
			};
			fieldY.previousUIHandler = fieldX;
			SetupSettings(fieldY);
		}

		private void SetValue(float v, bool x = false, bool y = false)
		{
			if (WrappersManagerImpl.IsPatched(2025))
			{
				WrappersManagerImpl.GetPatch(2025).__Gen_Wrap_706(this, v, x, y);
				return;
			}
			Vector2 value = m_Field.GetValue();
			if (x)
			{
				value.x = v;
			}
			if (y)
			{
				value.y = v;
			}
			m_Field.SetValue(value);
		}

		private void SetupSettings(DebugUIHandlerIndirectFloatField field)
		{
			if (WrappersManagerImpl.IsPatched(2026))
			{
				WrappersManagerImpl.GetPatch(2026).__Gen_Wrap_7(this, field);
				return;
			}
			field.parentUIHandler = this;
			field.incStepGetter = () => m_Field.incStep;
			field.incStepMultGetter = () => m_Field.incStepMult;
			field.decimalsGetter = () => m_Field.decimals;
			field.Init();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(2032))
			{
				return WrappersManagerImpl.GetPatch(2032).__Gen_Wrap_257(this, fromNext, previous);
			}
			if (fromNext || !valueToggle.isOn)
			{
				nameLabel.color = colorSelected;
			}
			else if (valueToggle.isOn)
			{
				if (m_Container.IsDirectChild(previous))
				{
					nameLabel.color = colorSelected;
				}
				else
				{
					DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
					DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
				}
			}
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(2033))
			{
				WrappersManagerImpl.GetPatch(2033).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(2034))
			{
				WrappersManagerImpl.GetPatch(2034).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = true;
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(2035))
			{
				WrappersManagerImpl.GetPatch(2035).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = false;
			}
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(2036))
			{
				WrappersManagerImpl.GetPatch(2036).__Gen_Wrap_12(this);
			}
			else
			{
				valueToggle.isOn = !valueToggle.isOn;
			}
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(2037))
			{
				return WrappersManagerImpl.GetPatch(2037).__Gen_Wrap_258(this);
			}
			if (!valueToggle.isOn || m_Container == null)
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

		public void <>iFixBaseProxy_OnAction()
		{
			base.OnAction();
		}

		public DebugUIHandlerWidget <>iFixBaseProxy_Next()
		{
			return base.Next();
		}
	}
}
